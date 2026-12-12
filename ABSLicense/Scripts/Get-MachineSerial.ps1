<#
.SYNOPSIS
    Reads the hardware serial numbers of this machine (Windows, WMI).

.DESCRIPTION
    Prints each serial number source so you can choose the one that should be the "server serial".
    Vendor placeholder values (e.g. "To Be Filled By O.E.M.", "Default string") are flagged as unusable.

.PARAMETER Json
    Output a single JSON object instead of a table (useful for piping into other tools).

.EXAMPLE
    .\Get-MachineSerial.ps1
.EXAMPLE
    .\Get-MachineSerial.ps1 -Json
#>
[CmdletBinding()]
param(
    [switch]$Json
)

$placeholders = @('To Be Filled By O.E.M.', 'Default string', 'System Serial Number', 'None', 'N/A', '0', '00000000', 'Not Specified')

function Get-Serial {
    param([string]$Class, [string]$Property = 'SerialNumber')
    try {
        $value = (Get-CimInstance -ClassName $Class -ErrorAction Stop | Select-Object -First 1).$Property
    } catch {
        return [pscustomobject]@{ Source = $Class; Value = $null; Usable = $false; Note = 'WMI query failed' }
    }
    $clean = if ($value) { $value.ToString().Trim() } else { '' }
    $usable = [bool]$clean -and -not ($placeholders | Where-Object { $_ -ieq $clean })
    [pscustomobject]@{
        Source = $Class
        Value  = if ($clean) { $clean } else { $null }
        Usable = $usable
        Note   = if (-not $clean) { 'empty' } elseif (-not $usable) { 'placeholder value from vendor' } else { '' }
    }
}

$results = @(
    Get-Serial -Class 'Win32_BIOS'
    Get-Serial -Class 'Win32_BaseBoard'
    Get-Serial -Class 'Win32_SystemEnclosure'
    Get-Serial -Class 'Win32_ComputerSystemProduct' -Property 'IdentifyingNumber'
)

$guid = (Get-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Cryptography' -Name MachineGuid -ErrorAction SilentlyContinue).MachineGuid

if ($Json) {
    [pscustomobject]@{
        ComputerName = $env:COMPUTERNAME
        MachineGuid  = $guid
        Serials      = $results
    } | ConvertTo-Json -Depth 4
    return
}

Write-Host "Computer name : $env:COMPUTERNAME"
Write-Host "MachineGuid   : $guid"
Write-Host ''
$results | Format-Table Source, Value, Usable, Note -AutoSize
Write-Host 'Pick the source with Usable = True that your licensing rules require.'
