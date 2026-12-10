# Shows the latest web-client UI changes without reinstalling the VMS.
# Run in PowerShell as Administrator:
#   powershell -ExecutionPolicy Bypass -File "F:\TestBinary\MachineConfiguration-main\Tools\Show-UpdatedUI.ps1"
#
# 1. Copies every staged web file that differs from the installed site
#    (F:\TestBinary\Binaries\Release\WebClient -> C:\Program Files\ABSolutions\WebClient),
#    backing up each replaced file first.
# 2. -ClearCache: clears the IE-mode cache (temporary internet files) WITHOUT closing Edge.
#    IE mode caches AngularJS templates and XHR responses that Ctrl+F5 does not refresh.
#    -CloseBrowser: also closes Edge first (only if a file stays stale because Edge holds it open).
# 3. -Open: opens the page in a new tab of the Edge window that is already running (as you, not as admin).
#    Otherwise reload Monitoring in Edge with Ctrl+F5 (localhost opens in IE mode through the site list).
#
# Keep the browser open and see the change:
#   ...\Show-UpdatedUI.ps1 -ClearCache -Open
param(
    [string]$Stage = 'F:\TestBinary\Binaries\Release\WebClient',
    [string]$Site  = 'C:\Program Files\ABSolutions\WebClient',
    [string]$Url   = 'http://localhost/#/monitoring',
    [switch]$ClearCache,
    [switch]$CloseBrowser,
    [switch]$Open
)
$ErrorActionPreference = 'Stop'

$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $admin) { throw 'Run this script in PowerShell as Administrator.' }
if (-not (Test-Path $Site))  { throw "Web client is not installed at $Site" }
if (-not (Test-Path $Stage)) { throw "Staging folder not found: $Stage" }

$backup = Join-Path 'C:\ProgramData\ABSln\backup_ui' (Get-Date -Format 'yyyyMMdd_HHmmss')
$copied = 0
Get-ChildItem $Stage -Recurse -File | ForEach-Object {
    $rel  = $_.FullName.Substring($Stage.Length + 1)
    $live = Join-Path $Site $rel
    $same = (Test-Path $live) -and ((Get-FileHash $_.FullName -Algorithm MD5).Hash -eq (Get-FileHash $live -Algorithm MD5).Hash)
    if (-not $same) {
        if (Test-Path $live) {
            $b = Join-Path $backup $rel
            New-Item -ItemType Directory -Force (Split-Path $b) | Out-Null
            Copy-Item $live $b -Force
        }
        New-Item -ItemType Directory -Force (Split-Path $live) | Out-Null
        Copy-Item $_.FullName $live -Force
        "updated  $rel"
        $copied++
    }
}
if ($copied -eq 0) { 'The installed site already matches staging.' } else { "$copied file(s) updated. Previous versions: $backup" }

if ($CloseBrowser) {
    Get-Process msedge, iexplore -ErrorAction SilentlyContinue | Stop-Process -Force
    Start-Sleep -Seconds 2
}
if ($ClearCache -or $CloseBrowser) {
    # Temporary internet files only (8): cookies, sign-in and history are kept. Edge can stay open.
    Start-Process RunDll32.exe -ArgumentList 'InetCpl.cpl,ClearMyTracksByProcess 8' -Wait
    'IE-mode cache cleared.'
}

if ($Open) {
    # explorer.exe hands the URL to the signed-in user's shell, so Edge opens un-elevated,
    # as a new tab in the window that is already open (or a new window if Edge is closed).
    Start-Process explorer.exe -ArgumentList ('"microsoft-edge:' + $Url + '"')
    "Opened $Url in a new Edge tab. If an old tab still shows the old look, press Ctrl+F5 there."
} else {
    "Now reload $Url in Edge with Ctrl+F5 (it opens in IE mode)."
}
