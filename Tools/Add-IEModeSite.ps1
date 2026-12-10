# Opens a camera's (or any device's) own web page in Edge IE mode, so its ActiveX plugin can load.
# Run in PowerShell as Administrator:
#   powershell -ExecutionPolicy Bypass -File "F:\TestBinary\MachineConfiguration-main\Tools\Add-IEModeSite.ps1" -Site 192.168.0.104
#   ... -Site 192.168.0.104,192.168.0.109           (several devices)
#   ... -Site 192.168.0.104 -IntranetZone           (also put them in the Local intranet zone, see below)
#
# 1. Adds each address to the Edge IE-mode site list C:\ProgramData\ABSln\ie-sitelist.xml and raises its version.
# 2. Turns on Edge's "Reload in Internet Explorer mode" button (policy), so any other device page can be
#    switched to IE mode by hand: ... menu > Reload in Internet Explorer mode.
# 3. -IntranetZone: IE treats a plain IP address as Internet zone, where unsigned camera plugins are blocked.
#    This puts the addresses in the Local intranet zone for the signed-in user (only use it for your own devices).
# Edge does not need to be closed: open edge://compat/enterprise and press "Force update", then reload the camera page.
param(
    [Parameter(Mandatory = $true)][string[]]$Site,
    [switch]$IntranetZone,
    [string]$SiteList = 'C:\ProgramData\ABSln\ie-sitelist.xml'
)
$ErrorActionPreference = 'Stop'

$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $admin) { throw 'Run this script in PowerShell as Administrator.' }
if (-not (Test-Path -LiteralPath $SiteList)) { throw "Site list not found: $SiteList (install the VMS first)" }

# Host names / IPs only: the site list matches on host[:port][/path], not on http://
$Site = $Site | ForEach-Object { ($_ -replace '^\s*https?://', '').TrimEnd('/').Trim() } | Where-Object { $_ }

Copy-Item -LiteralPath $SiteList -Destination "$SiteList.bak" -Force
[xml]$xml = Get-Content -LiteralPath $SiteList -Raw
$root = $xml.DocumentElement
$added = 0
foreach ($s in $Site) {
    if ($root.SelectSingleNode("site[@url='$s']")) { "already in IE mode list: $s"; continue }
    $node = $xml.CreateElement('site'); $node.SetAttribute('url', $s)
    $cm = $xml.CreateElement('compat-mode'); $cm.InnerText = 'Default'; [void]$node.AppendChild($cm)
    $oi = $xml.CreateElement('open-in'); $oi.InnerText = 'IE11'; [void]$node.AppendChild($oi)
    [void]$root.AppendChild($node)
    "added to IE mode list: $s"
    $added++
}
if ($added) {
    $root.SetAttribute('version', [string]([int]$root.GetAttribute('version') + 1))   # Edge only re-reads a higher version
    $xml.Save($SiteList)
    "site list version is now $($root.GetAttribute('version')) (previous copy: $SiteList.bak)"
}

# Allow "Reload in Internet Explorer mode" for pages that are not in the list.
$pol = 'HKLM:\SOFTWARE\Policies\Microsoft\Edge'
New-Item -Path $pol -Force | Out-Null
Set-ItemProperty -Path $pol -Name InternetExplorerIntegrationReloadInIEModeAllowed -Value 1 -Type DWord
'Edge "Reload in Internet Explorer mode" button: enabled'

if ($IntranetZone) {
    # Per-user zone map: Ranges\<name>\:Range = IP, http = 1 (Local intranet). HKCU of the account that ran the script.
    $ranges = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Internet Settings\ZoneMap\Ranges'
    foreach ($s in $Site) {
        $ip = ($s -split '[:/]')[0]
        if ($ip -notmatch '^\d{1,3}(\.\d{1,3}){3}$') { "skipped zone for $s (not an IP address)"; continue }
        $key = Join-Path $ranges ('ABSln_' + $ip.Replace('.', '_'))
        New-Item -Path $key -Force | Out-Null
        Set-ItemProperty -Path $key -Name ':Range' -Value $ip
        Set-ItemProperty -Path $key -Name 'http' -Value 1 -Type DWord
        "Local intranet zone: $ip"
    }
}

''
'Next: in Edge open edge://compat/enterprise and press "Force update" (Edge can stay open),'
'then reload the camera page. If it asks for a plugin, install it from the camera page and reload.'
