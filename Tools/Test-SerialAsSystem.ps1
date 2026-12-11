<#
.SYNOPSIS
    Reads the motherboard serial (Win32_BaseBoard) the way the AppServer service does:
    as LocalSystem, from a 32-bit .NET process. Read-only. Run in PowerShell as Administrator.
#>
$ErrorActionPreference = 'Stop'
$out  = Join-Path $env:ProgramData 'ABSln\serial-as-system.txt'
$work = Join-Path $env:ProgramData 'ABSln\serial-test.ps1'
New-Item -ItemType Directory -Force (Split-Path $out) | Out-Null

@"
`$r = @()
`$r += 'user: ' + [Security.Principal.WindowsIdentity]::GetCurrent().Name + '  64-bit process: ' + [Environment]::Is64BitProcess
try {
    Add-Type -AssemblyName System.Management
    `$s = New-Object System.Management.ManagementObjectSearcher('SELECT SerialNumber FROM Win32_BaseBoard')
    `$n = 0
    foreach (`$b in `$s.Get()) { `$n++; `$r += 'SerialNumber: [' + `$b['SerialNumber'] + ']' }
    `$r += 'rows: ' + `$n
} catch { `$r += 'ERROR ' + `$_.Exception.GetType().FullName + ': ' + `$_.Exception.Message }
`$r | Set-Content '$out'
"@ | Set-Content $work -Encoding UTF8

$ps32 = "$env:SystemRoot\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"
$task = 'ABS-SerialTest'
$action = New-ScheduledTaskAction -Execute $ps32 -Argument "-NoProfile -ExecutionPolicy Bypass -File `"$work`""
Register-ScheduledTask -TaskName $task -Action $action -User 'SYSTEM' -RunLevel Highest -Force | Out-Null
Remove-Item $out -ErrorAction SilentlyContinue
Start-ScheduledTask -TaskName $task
for ($i = 0; $i -lt 30 -and -not (Test-Path $out); $i++) { Start-Sleep 1 }
Unregister-ScheduledTask -TaskName $task -Confirm:$false
Remove-Item $work -ErrorAction SilentlyContinue
if (Test-Path $out) { Get-Content $out } else { 'No result after 30 s.' }
