<#
.SYNOPSIS
    Sets an ONVIF camera's clock to this PC's time (manual mode), keeping the camera's time zone.

.DESCRIPTION
    Use it when the camera's own web page cannot sync the time. A camera whose clock is far off
    rejects the NVR's authenticated ONVIF requests (GetProfiles etc.), so it never streams.
    The password is asked for at run time and is never printed or saved.

.EXAMPLE
    .\Set-CameraTime.ps1 -Ip 192.168.0.104 -Port 8888
#>
param(
    [Parameter(Mandatory)] [string]$Ip,
    [int]$Port = 80,
    [string]$User = 'admin',
    [string]$TimeZone = 'GMT+05:30'   # camera's own format; '' keeps whatever the camera has
)
$ErrorActionPreference = 'Stop'
$uri = "http://$Ip`:$Port/onvif/device_service"
$ns  = 'xmlns:s="http://www.w3.org/2003/05/soap-envelope" xmlns:tds="http://www.onvif.org/ver10/device/wsdl" xmlns:tt="http://www.onvif.org/ver10/schema"'

function Get-CameraTime {
    $body = "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns><s:Body><tds:GetSystemDateAndTime/></s:Body></s:Envelope>"
    $x = [xml](Invoke-WebRequest -UseBasicParsing -Uri $uri -Method Post -Body $body -ContentType 'application/soap+xml' -TimeoutSec 8).Content
    $u = $x.SelectSingleNode("//*[local-name()='UTCDateTime']")
    $tz = $x.SelectSingleNode("//*[local-name()='TZ']")
    [pscustomobject]@{
        Utc = [datetime]::new([int]$u.Date.Year, [int]$u.Date.Month, [int]$u.Date.Day, [int]$u.Time.Hour, [int]$u.Time.Minute, [int]$u.Time.Second, [DateTimeKind]::Utc)
        TZ  = if ($tz) { $tz.InnerText } else { '' }
    }
}

$before = Get-CameraTime
$pcUtc  = (Get-Date).ToUniversalTime()
"Camera UTC before: {0:yyyy-MM-dd HH:mm:ss}   PC UTC: {1:yyyy-MM-dd HH:mm:ss}   (off by {2:N0} s)" -f $before.Utc, $pcUtc, ($pcUtc - $before.Utc).TotalSeconds

$cred = Get-Credential -UserName $User -Message "Camera $Ip login"
$pw   = $cred.GetNetworkCredential().Password

# WS-Security digest stamped with the camera's own clock, so the skew itself does not block the request
$nonce   = New-Object byte[] 16; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($nonce)
$created = $before.Utc.ToString('yyyy-MM-ddTHH:mm:ssZ')
$sha     = [Security.Cryptography.SHA1]::Create()
$digest  = [Convert]::ToBase64String($sha.ComputeHash($nonce + [Text.Encoding]::UTF8.GetBytes($created + $pw)))
$sec = @"
<s:Header><Security s:mustUnderstand="1" xmlns="http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"><UsernameToken><Username>$([Security.SecurityElement]::Escape($cred.UserName))</Username><Password Type="http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest">$digest</Password><Nonce EncodingType="http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary">$([Convert]::ToBase64String($nonce))</Nonce><Created xmlns="http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd">$created</Created></UsernameToken></Security></s:Header>
"@

$now = (Get-Date).ToUniversalTime()
$tzSet = if ($TimeZone) { $TimeZone } else { $before.TZ }
$tzXml = if ($tzSet) { "<tds:TimeZone><tt:TZ>$([Security.SecurityElement]::Escape($tzSet))</tt:TZ></tds:TimeZone>" } else { '' }
$set = "<s:Body><tds:SetSystemDateAndTime><tds:DateTimeType>Manual</tds:DateTimeType><tds:DaylightSavings>false</tds:DaylightSavings>$tzXml<tds:UTCDateTime><tt:Time><tt:Hour>$($now.Hour)</tt:Hour><tt:Minute>$($now.Minute)</tt:Minute><tt:Second>$($now.Second)</tt:Second></tt:Time><tt:Date><tt:Year>$($now.Year)</tt:Year><tt:Month>$($now.Month)</tt:Month><tt:Day>$($now.Day)</tt:Day></tt:Date></tds:UTCDateTime></tds:SetSystemDateAndTime></s:Body>"

$sent = $false
try {
    Invoke-WebRequest -UseBasicParsing -Uri $uri -Method Post -ContentType 'application/soap+xml' -TimeoutSec 8 `
        -Body "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns>$sec$set</s:Envelope>" | Out-Null
    $sent = $true; 'Time set (ONVIF WS-Security).'
} catch { "WS-Security login refused ($($_.Exception.Message)); trying HTTP digest..." }
if (-not $sent) {
    try {
        Invoke-WebRequest -UseBasicParsing -Uri $uri -Method Post -ContentType 'application/soap+xml' -TimeoutSec 8 -Credential $cred `
            -Body "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns>$set</s:Envelope>" | Out-Null
        'Time set (HTTP digest).'
    } catch { "Failed: $($_.Exception.Message)"; $pw = $null; exit 1 }
}
$pw = $null

Start-Sleep -Seconds 2
$after = Get-CameraTime
$pcUtc = (Get-Date).ToUniversalTime()
"Camera UTC after:  {0:yyyy-MM-dd HH:mm:ss}   PC UTC: {1:yyyy-MM-dd HH:mm:ss}   (off by {2:N0} s)   time zone: {3}" -f $after.Utc, $pcUtc, ($pcUtc - $after.Utc).TotalSeconds, $after.TZ
