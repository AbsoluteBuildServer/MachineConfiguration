# Finds hard-to-read text and icons on the VisionPro screen that is open now (no admin needed).
#   powershell -ExecutionPolicy Bypass -File "F:\TestBinary\MachineConfiguration-main\Tools\Show-ContrastAudit.ps1"
#
# 1. Copies contrast-audit.js to the clipboard.
# 2. Opens the IE-mode developer tools (IEChooser) unless -Edge is given (then press F12 in Edge yourself).
# 3. In the tools: pick the VisionPro page, open Console, press Ctrl+V and Enter.
#    Hard-to-read items get a red dashed outline and are listed in a box at the bottom right.
#    Copy that list (Ctrl+A, Ctrl+C) and send it back for fixing. Paste and run again to remove the outlines.
# Repeat on every screen you want to check (Monitoring, Search, Setup pages, dialogs...).
param([switch]$Edge)

$js = Join-Path $PSScriptRoot 'contrast-audit.js'
if (-not (Test-Path -LiteralPath $js)) { throw "Not found: $js" }
Get-Content -LiteralPath $js -Raw | Set-Clipboard
'contrast-audit.js is on the clipboard.'

if ($Edge) {
    'In Edge: press F12, open Console, press Ctrl+V and Enter.'
} else {
    $chooser = Join-Path $env:WINDIR 'System32\F12\IEChooser.exe'
    if (Test-Path -LiteralPath $chooser) {
        Start-Process $chooser
        'IEChooser opened: pick the VisionPro page, open Console, press Ctrl+V and Enter.'
    } else {
        'IEChooser.exe not found. In Edge IE mode press F12 if available, open Console, press Ctrl+V and Enter.'
    }
}
