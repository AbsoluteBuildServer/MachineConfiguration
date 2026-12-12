<#
.SYNOPSIS
  One-time setup of the build server: installs a GitHub Actions self-hosted runner for the
  MachineConfiguration repo (label abs-build), starts it at boot with a scheduled task, and prepares the build folder.

.DESCRIPTION
  Run in an elevated PowerShell on the build server, signed in as the Windows account that has
  - Visual Studio (or Build Tools) with .NET desktop + ASP.NET workloads
  - a registered Advanced Installer
  - the GitHub SSH keys/aliases for the repos (github-absappserver, github-webclient, github.com)
  The runner runs as that account, so the builds can use its SSH keys and Advanced Installer license.

  Get -Token from GitHub: AbsoluteBuildServer/MachineConfiguration > Settings > Actions > Runners >
  New self-hosted runner (Windows). The token is valid for one hour.

.EXAMPLE
  .\Install-BuildRunner.ps1 -Token AXXXXXXXX -BuildRoot F:\ABSBuild -SeedFrom F:\TestBinary
#>
param(
    [string]$Token,   # needed only if the runner is not registered yet
    [string]$RunnerDir = 'C:\actions-runner',
    [string]$BuildRoot = 'F:\ABSBuild',
    [string]$SeedFrom,
    [string]$RepoUrl = 'https://github.com/AbsoluteBuildServer/MachineConfiguration'
)
$ErrorActionPreference = 'Stop'

if (-not ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole('Administrators')) {
    throw 'Run this in an elevated (Run as administrator) PowerShell.'
}

# 1. runner binaries
New-Item -ItemType Directory -Force -Path $RunnerDir | Out-Null
if (-not (Test-Path "$RunnerDir\config.cmd")) {
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    $rel = Invoke-RestMethod 'https://api.github.com/repos/actions/runner/releases/latest' -Headers @{ 'User-Agent' = 'build-runner-setup' }
    $asset = $rel.assets | Where-Object name -like 'actions-runner-win-x64-*.zip' | Select-Object -First 1
    Write-Host "Downloading $($asset.name)"
    $zip = Join-Path $env:TEMP $asset.name
    Invoke-WebRequest $asset.browser_download_url -OutFile $zip -UseBasicParsing
    Expand-Archive $zip -DestinationPath $RunnerDir -Force
}

# 2. build folder, made known to the jobs through the runner's .env file
New-Item -ItemType Directory -Force -Path $BuildRoot | Out-Null
"ABS_BUILD_ROOT=$BuildRoot" | Out-File "$RunnerDir\.env" -Encoding ascii

# 3. register the runner (skipped when it is already registered)
$account = "$env:USERDOMAIN\$env:USERNAME"
if (-not (Test-Path "$RunnerDir\.runner")) {
    if (-not $Token) { throw 'Pass -Token (GitHub > Settings > Actions > Runners > New self-hosted runner).' }
    Push-Location $RunnerDir
    try {
        & .\config.cmd --unattended --url $RepoUrl --token $Token --name $env:COMPUTERNAME --labels abs-build --work _work --replace
        if ($LASTEXITCODE -ne 0) { throw "Runner registration failed (exit $LASTEXITCODE)." }
    } finally { Pop-Location }
} else {
    Write-Host "Runner already registered: $((Get-Content "$RunnerDir\.runner" -Raw | ConvertFrom-Json).agentName)"
}

# 4. start it at boot with a scheduled task under this account (the runner's own --runasservice
#    fails on some Windows builds with "ServiceController ... not applicable for other operating systems").
#    Running as this account gives the builds its SSH keys and Advanced Installer license.
$taskName = 'GitHub Actions Runner (abs-build)'
$cred = Get-Credential -UserName $account -Message "Windows password for $account (the runner task runs as this account)"
$action   = New-ScheduledTaskAction -Execute "$RunnerDir\run.cmd" -WorkingDirectory $RunnerDir
$trigger  = New-ScheduledTaskTrigger -AtStartup
$settings = New-ScheduledTaskSettingsSet -ExecutionTimeLimit ([TimeSpan]::Zero) -RestartCount 999 -RestartInterval (New-TimeSpan -Minutes 1) `
            -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -MultipleInstances IgnoreNew
Register-ScheduledTask -TaskName $taskName -Action $action -Trigger $trigger -Settings $settings -RunLevel Highest `
    -User $account -Password $cred.GetNetworkCredential().Password -Force | Out-Null
Start-ScheduledTask -TaskName $taskName
Start-Sleep -Seconds 5
$state = (Get-ScheduledTask -TaskName $taskName).State
Write-Host "Runner task '$taskName': $state"
if ($state -ne 'Running') { Write-Host "It is not running. Check $RunnerDir\_diag for Runner_*.log." -ForegroundColor Yellow }

# 5. first build, which also clones the repos and seeds files no build produces
$script = Join-Path $PSScriptRoot 'Build-Installers.ps1'
if ($SeedFrom) {
    Write-Host "`nFirst build (clones the repos and seeds from $SeedFrom). This takes a while..."
    & $script -BuildRoot $BuildRoot -SeedFrom $SeedFrom -Force
}

Write-Host "`nDone. The runner shows as Idle under Settings > Actions > Runners." -ForegroundColor Green
Write-Host "Exclude $BuildRoot and $RunnerDir from antivirus scanning, or the setup exe may be removed right after it is built."
