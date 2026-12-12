<#
.SYNOPSIS
    Prints this computer's Machine ID: the one value a VisionPro license is issued for.

.DESCRIPTION
    Same order as the AppServer (ABS.License.Offline.MachineSerial / MachineFingerprint):
      1. motherboard serial     (Win32_BaseBoard.SerialNumber)
      2. machine UUID           (Win32_ComputerSystemProduct.UUID)
      3. Windows machine ID     (SHA-256 of the registry MachineGuid, 64 hex characters)
    Blank and factory-default values ("Default string", 03000200-0400-0500-0006-000700080009, ...) are skipped.
    Needs nothing installed. Send the printed Machine ID to the vendor.

.EXAMPLE
    .\Get-MachineId.ps1
#>
$placeholders = @('To Be Filled By O.E.M.', 'Default string', 'System Serial Number', 'None', 'N/A', '0', '00000000', 'Not Specified')
$placeholderUuids = @('00000000-0000-0000-0000-000000000000', 'FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF',
                      '03000200-0400-0500-0006-000700080009', '00020003-0004-0005-0006-000700080009')

function Test-Usable([string]$v) { $v -and $v.Trim() -and -not ($placeholders | Where-Object { $_ -ieq $v.Trim() }) }

$id = $null; $source = $null

$serial = "$((Get-CimInstance Win32_BaseBoard -ErrorAction SilentlyContinue | Select-Object -First 1).SerialNumber)".Trim()
if (Test-Usable $serial) { $id = $serial; $source = 'motherboard serial' }

if (-not $id) {
    $uuid = "$((Get-CimInstance Win32_ComputerSystemProduct -ErrorAction SilentlyContinue | Select-Object -First 1).UUID)".Trim()
    $g = [guid]::Empty
    if ((Test-Usable $uuid) -and [guid]::TryParse($uuid, [ref]$g) -and -not ($placeholderUuids | Where-Object { $_ -ieq $uuid })) {
        $id = $uuid.ToUpperInvariant(); $source = 'machine UUID'
    }
}

if (-not $id) {
    $guid = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Cryptography' -Name MachineGuid).MachineGuid.Trim().ToLowerInvariant()
    $hash = [Security.Cryptography.SHA256]::Create().ComputeHash([Text.Encoding]::UTF8.GetBytes("ABSL|$guid"))
    $id = ($hash | ForEach-Object { $_.ToString('x2') }) -join ''
    $source = 'Windows machine ID (no usable serial or UUID on this board)'
}

Write-Host "Computer   : $env:COMPUTERNAME"
Write-Host "Source     : $source"
Write-Host "Machine ID : $id"
