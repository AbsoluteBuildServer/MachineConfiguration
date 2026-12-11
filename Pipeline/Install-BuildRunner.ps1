<#
.SYNOPSIS
  One-time setup of the build server: installs a GitHub Actions self-hosted runner for the
  MachineConfiguration repo (label abs-build) as a Windows service, and prepares the build folder.

.DESCRIPTION
  Run in an elevated PowerShell on the build server, signed in as the Windows account that has
  - Visual Studio (or Build Tools) with .NET desktop + ASP.NET workloads
  - a registered Advanced Installer
  - the GitHub SSH keys/aliases for the repos (github-absappserver, github-webclient, github.com)
  The service runs as that account, so the builds can use its SSH keys and Advanced Installer license.

  Get -Token from GitHub: AbsoluteBuildServer/MachineConfiguration > Settings > Actions > Runners >
  New self-hosted runner (Windows). The token is valid for one hour.

.EXAMPLE
  .\Install-BuildRunner.ps1 -Token AXXXXXXXX -BuildRoot F:\ABSBuild -SeedFrom F:\TestBinary
#>
param(
    [Parameter(Mandatory)] [string]$Token,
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

# 3. register as a service running under this account
$account = "$env:USERDOMAIN\$env:USERNAME"
$cred = Get-Credential -UserName $account -Message "Windows password for $account (the runner service runs as this account)"
Push-Location $RunnerDir
try {
    & .\config.cmd --unattended --url $RepoUrl --token $Token --name $env:COMPUTERNAME --labels abs-build `
        --work _work --replace --runasservice --windowslogonaccount $account `
        --windowslogonpassword $cred.GetNetworkCredential().Password
    if ($LASTEXITCODE -ne 0) { throw "Runner registration failed (exit $LASTEXITCODE)." }
} finally { Pop-Location }

# 4. first build, which also clones the repos and seeds files no build produces
$script = Join-Path $PSScriptRoot 'Build-Installers.ps1'
if ($SeedFrom) {
    Write-Host "`nFirst build (clones the repos and seeds from $SeedFrom). This takes a while..."
    & $script -BuildRoot $BuildRoot -SeedFrom $SeedFrom -Force
}

Write-Host "`nDone. The runner shows as Idle under Settings > Actions > Runners." -ForegroundColor Green
Write-Host "Exclude $BuildRoot and $RunnerDir from antivirus scanning, or the setup exe may be removed right after it is built."
