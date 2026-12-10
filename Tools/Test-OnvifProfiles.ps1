<#
.SYNOPSIS
    Shows how an ONVIF camera answers GetProfiles / GetStreamUri, to find why an NVR cannot read its streams.

.DESCRIPTION
    Sends the same requests the NVR sends (WS-Security login) two ways:
      A  one request per connection (Connection: close)
      B  .NET keep-alive with Expect: 100-continue (how the NVR's WCF client talks)
    and prints the HTTP status, size, whether the answer is complete, profile names and stream URIs.
    The password is asked for at run time and is never printed or saved.

.EXAMPLE
    .\Test-OnvifProfiles.ps1 -Ip 192.168.0.104 -Port 8888
#>
param(
    [Parameter(Mandatory)] [string]$Ip,
    [int]$Port = 80,
    [string]$User = 'admin'
)
$ErrorActionPreference = 'Stop'
$base = "http://$Ip`:$Port"
$ns   = 'xmlns:s="http://www.w3.org/2003/05/soap-envelope" xmlns:tds="http://www.onvif.org/ver10/device/wsdl" xmlns:trt="http://www.onvif.org/ver10/media/wsdl" xmlns:tt="http://www.onvif.org/ver10/schema"'

function Send-Raw([string]$path, [string]$xml) {
    $c = New-Object Net.Sockets.TcpClient($Ip, $Port); $s = $c.GetStream(); $s.ReadTimeout = 8000
    $b = [Text.Encoding]::UTF8.GetBytes($xml)
    $h = [Text.Encoding]::ASCII.GetBytes("POST $path HTTP/1.1`r`nHost: $Ip`:$Port`r`nContent-Type: application/soap+xml; charset=utf-8`r`nContent-Length: $($b.Length)`r`nConnection: close`r`n`r`n")
    $s.Write($h, 0, $h.Length); $s.Write($b, 0, $b.Length)
    $ms = New-Object IO.MemoryStream; $buf = New-Object byte[] 16384; $err = ''
    try { while (($n = $s.Read($buf, 0, $buf.Length)) -gt 0) { $ms.Write($buf, 0, $n) } } catch { $err = $_.Exception.InnerException.Message }
    $c.Close()
    $t = [Text.Encoding]::UTF8.GetString($ms.ToArray())
    $parts = $t -split "`r`n`r`n", 2
    [pscustomobject]@{ Head = $parts[0]; Body = if ($parts.Count -gt 1) { $parts[1] } else { '' }; Error = $err }
}

function Show-Answer([string]$label, [string]$head, [string]$body, [string]$err) {
    "--- $label"
    if ($head) { ($head -split "`r`n") | Where-Object { $_ -match '^(HTTP/|Content-Length|Connection|Transfer-Encoding|Server)' } | ForEach-Object { "    $_" } }
    $declared = [regex]::Match($head, 'Content-Length:\s*(\d+)').Groups[1].Value
    $got = [Text.Encoding]::UTF8.GetByteCount($body)
    "    body bytes: $got" + $(if ($declared) { " (header says $declared)" + $(if ([int]$declared -ne $got) { '  <-- INCOMPLETE' } else { '' }) } else { '' })
    "    ends with </...Envelope>: $([bool]($body.TrimEnd() -match 'Envelope>$'))"
    if ($body -match 'Header>.*Security') { '    answer carries a WS-Security header (unusual for a camera reply)' }
    if ($body -match '<\w+:Fault>') { "    SOAP fault: $([regex]::Match($body, '<\w+:Text[^>]*>([^<]+)').Groups[1].Value)" }
    [regex]::Matches($body, '<trt:Profiles[^>]*token="([^"]+)"[^>]*>\s*<tt:Name>([^<]*)') | ForEach-Object { "    profile token=$($_.Groups[1].Value) name=$($_.Groups[2].Value)" }
    [regex]::Matches($body, '<tt:Uri>([^<]+)') | ForEach-Object { "    stream: $($_.Groups[1].Value -replace '//[^/@]+@', '//***@')" }
    if ($err) { "    connection error: $err" }
}

# Camera clock, so the login timestamp matches it
$t = Send-Raw '/onvif/device_service' "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns><s:Body><tds:GetSystemDateAndTime/></s:Body></s:Envelope>"
$x = [xml]$t.Body; $u = $x.SelectSingleNode("//*[local-name()='UTCDateTime']")
$camUtc = [datetime]::new([int]$u.Date.Year, [int]$u.Date.Month, [int]$u.Date.Day, [int]$u.Time.Hour, [int]$u.Time.Minute, [int]$u.Time.Second, [DateTimeKind]::Utc)
"Camera UTC {0:HH:mm:ss}  PC UTC {1:HH:mm:ss}" -f $camUtc, (Get-Date).ToUniversalTime()

$caps = Send-Raw '/onvif/device_service' "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns><s:Body><tds:GetCapabilities><tds:Category>Media</tds:Category></tds:GetCapabilities></s:Body></s:Envelope>"
$mediaPath = [regex]::Match($caps.Body, 'Media>\s*<tt:XAddr>https?://[^/]+(/[^<]+)').Groups[1].Value
if (-not $mediaPath) { $mediaPath = '/onvif/media' }
"Media service: $mediaPath"

$cred = Get-Credential -UserName $User -Message "Camera $Ip login"
$pw = $cred.GetNetworkCredential().Password
$offset = $camUtc - (Get-Date).ToUniversalTime()
function New-Sec {
    $nonce = New-Object byte[] 16; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($nonce)
    $created = ((Get-Date).ToUniversalTime() + $offset).ToString('yyyy-MM-ddTHH:mm:ssZ')
    $d = [Convert]::ToBase64String([Security.Cryptography.SHA1]::Create().ComputeHash($nonce + [Text.Encoding]::UTF8.GetBytes($created + $pw)))
    "<s:Header><Security s:mustUnderstand=""1"" xmlns=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd""><UsernameToken><Username>$([Security.SecurityElement]::Escape($cred.UserName))</Username><Password Type=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordDigest"">$d</Password><Nonce EncodingType=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"">$([Convert]::ToBase64String($nonce))</Nonce><Created xmlns=""http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"">$created</Created></UsernameToken></Security></s:Header>"
}
$getProfiles = { "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns>$(New-Sec)<s:Body><trt:GetProfiles/></s:Body></s:Envelope>" }

# A: one request per connection
$a = Send-Raw $mediaPath (& $getProfiles)
Show-Answer 'A  GetProfiles, Connection: close' $a.Head $a.Body $a.Error

# B: keep-alive + Expect: 100-continue, twice in a row on the same pooled connection (like WCF)
[Net.ServicePointManager]::Expect100Continue = $true
for ($i = 1; $i -le 2; $i++) {
    try {
        $req = [Net.HttpWebRequest]::Create("$base$mediaPath"); $req.Method = 'POST'; $req.KeepAlive = $true; $req.Timeout = 10000
        $req.ContentType = 'application/soap+xml; charset=utf-8'
        $b = [Text.Encoding]::UTF8.GetBytes((& $getProfiles)); $req.ContentLength = $b.Length
        $rs = $req.GetRequestStream(); $rs.Write($b, 0, $b.Length); $rs.Close()
        try { $resp = $req.GetResponse() } catch [Net.WebException] { $resp = $_.Exception.Response; if (-not $resp) { throw } }
        $hd = "HTTP/1.1 $([int]$resp.StatusCode) $($resp.StatusDescription)`r`n" + (($resp.Headers.AllKeys | ForEach-Object { "$_`: $($resp.Headers[$_])" }) -join "`r`n")
        $body = (New-Object IO.StreamReader($resp.GetResponseStream())).ReadToEnd(); $resp.Close()
        Show-Answer "B$i GetProfiles, keep-alive + Expect: 100-continue" $hd $body ''
    } catch { "--- B$i GetProfiles, keep-alive + Expect: 100-continue"; "    FAILED: $($_.Exception.Message)" }
}

# C: Media2 (ONVIF ver20), which NVRs prefer when the camera offers it
$svc = Send-Raw '/onvif/device_service' "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns><s:Body><tds:GetServices><tds:IncludeCapability>false</tds:IncludeCapability></tds:GetServices></s:Body></s:Envelope>"
$m2Path = [regex]::Match($svc.Body, 'ver20/media/wsdl</tds:Namespace>\s*<tds:XAddr>https?://[^/]+(/[^<]+)').Groups[1].Value
if ($m2Path) {
    "Media2 service: $m2Path"
    $tr2 = 'xmlns:tr2="http://www.onvif.org/ver20/media/wsdl"'
    foreach ($type in @('All', '')) {
        $typeXml = if ($type) { "<tr2:Type>$type</tr2:Type>" } else { '' }
        $c = Send-Raw $m2Path "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns $tr2>$(New-Sec)<s:Body><tr2:GetProfiles>$typeXml</tr2:GetProfiles></s:Body></s:Envelope>"
        Show-Answer "C  Media2 GetProfiles $(if ($type) { "Type=$type" } else { '(no Type)' })" $c.Head $c.Body $c.Error
        [regex]::Matches($c.Body, '<tr2:Profiles[^>]*token="([^"]+)"[^>]*>\s*<tt:Name>([^<]*)') | ForEach-Object { "    media2 profile token=$($_.Groups[1].Value) name=$($_.Groups[2].Value)" }
        if (-not $c.Head) { '    (no answer at all - the camera dropped the connection)' }
    }
    $m2tok = [regex]::Match($c.Body, '<tr2:Profiles[^>]*token="([^"]+)"').Groups[1].Value
    if ($m2tok) {
        $su2 = Send-Raw $m2Path "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns $tr2>$(New-Sec)<s:Body><tr2:GetStreamUri><tr2:Protocol>RTSP</tr2:Protocol><tr2:ProfileToken>$m2tok</tr2:ProfileToken></tr2:GetStreamUri></s:Body></s:Envelope>"
        Show-Answer "C  Media2 GetStreamUri ($m2tok)" $su2.Head $su2.Body $su2.Error
        [regex]::Matches($su2.Body, '<tr2:Uri>([^<]+)') | ForEach-Object { "    stream: $($_.Groups[1].Value -replace '//[^/@]+@', '//***@')" }
    }
}

# Stream URI for the first profile
$tok = [regex]::Match($a.Body, '<trt:Profiles[^>]*token="([^"]+)"').Groups[1].Value
if ($tok) {
    $su = Send-Raw $mediaPath "<?xml version=""1.0"" encoding=""UTF-8""?><s:Envelope $ns>$(New-Sec)<s:Body><trt:GetStreamUri><trt:StreamSetup><tt:Stream>RTP-Unicast</tt:Stream><tt:Transport><tt:Protocol>RTSP</tt:Protocol></tt:Transport></trt:StreamSetup><trt:ProfileToken>$tok</trt:ProfileToken></trt:GetStreamUri></s:Body></s:Envelope>"
    Show-Answer "GetStreamUri ($tok)" $su.Head $su.Body $su.Error
}
$pw = $null
