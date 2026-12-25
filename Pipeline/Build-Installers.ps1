<#
.SYNOPSIS
  Build server pipeline: pull AppServer, WebClient and MachineConfiguration, build the binaries,
  then build the merge modules (AS, NVR, SNMP, Analytics, WEB) and the VisionPro VMS setup exe.

.DESCRIPTION
  Runs in its own build folder (-BuildRoot), never in a developer's working copy: the clones there are
  reset to the remote branch on every run.

  The installers are built with WiX Toolset v5 (MachineConfiguration-main\Installer, restored from NuGet by
  `dotnet build`). The .aip files are no longer used by this pipeline.

  Layout under BuildRoot (the WiX projects use these relative paths):
    VisionProAppServer\          git clone (main)
    WebClientRepo\               git clone (master)
    MachineConfiguration-main\   git clone (main), the WiX installer projects in Installer\
    Binaries\Release\WebClient\  published web client (Module_WEB source)
    drop\<stamp>\                MSMs + VisionPro_VMS_<version>.msi/.exe + build-info.json of each run
    logs\<stamp>\                one log per step

  Files that no build produces (ExportMedia, Help, CustomActions.Common.CA.dll, ...) persist between runs.
  On a new build server pass -SeedFrom <folder with the same layout> once to copy them in.

  Exit code 0 = built (or nothing changed), 1 = failed. Writes built/drop/tag to $env:GITHUB_OUTPUT when set.
#>
param(
    [string]$BuildRoot = $(if ($env:ABS_BUILD_ROOT) { $env:ABS_BUILD_ROOT } else { 'F:\ABSBuild' }),
    [switch]$Force,
    [string]$SeedFrom,
    [switch]$SkipExe,
    [switch]$SkipSync,
    [switch]$SkipServerBuild   # reuse the AppServer/NVR/SNMP binaries already in the build root
)

$ErrorActionPreference = 'Stop'
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$started = Get-Date

$repos = @(
    @{ Dir = 'VisionProAppServer';        Url = $(if ($env:ABS_REPO_APPSERVER) { $env:ABS_REPO_APPSERVER } else { 'git@github-absappserver:ABSappserver/VisionProAppServer.git' }); Branch = 'main' },
    @{ Dir = 'WebClientRepo';             Url = $(if ($env:ABS_REPO_WEBCLIENT) { $env:ABS_REPO_WEBCLIENT } else { 'git@github-webclient:ABSWebClient/WebClientRepo.git' });         Branch = 'master' },
    @{ Dir = 'MachineConfiguration-main'; Url = $(if ($env:ABS_REPO_SETUP)     { $env:ABS_REPO_SETUP }     else { 'git@github.com:AbsoluteBuildServer/MachineConfiguration.git' });  Branch = 'main' }
)
$modules = 'Module_AS', 'Module_NVR', 'Module_SNMP', 'Module_Analytics', 'Module_WEB'

# Build outputs that the installers read and that a fresh clone does not have (ignored by git).
$seedFolders = @(
    'VisionProAppServer\AppServer\bin',
    'VisionProAppServer\NVR\Bin',
    'VisionProAppServer\SNMPServer\ABS.SNMPServer.Host\bin',
    'VisionProAppServer\Analytics\bin',
    'VisionProAppServer\Gateways\NVR\ABS.Provider.ONVIF\bin',
    'Binaries\Release\WebClient',
    'MachineConfiguration-main\CustomActions.Common\bin',
    'MachineConfiguration-main\VisionPro.VMS.ServerSetup\bin'
)

New-Item -ItemType Directory -Force -Path $BuildRoot | Out-Null
$logDir = Join-Path $BuildRoot "logs\$stamp"
New-Item -ItemType Directory -Force -Path $logDir | Out-Null
# Keep the console output (including errors from the source sync, which has no step log) next to the step logs:
# the runner uploads its own copy to GitHub and does not keep it on the build server.
try { Start-Transcript -Path (Join-Path $logDir 'console.log') -Force | Out-Null } catch { }

function Write-Step($msg) { Write-Host "`n=== $msg" -ForegroundColor Cyan }
function Set-Output($name, $value) {
    # BOM-free append: Windows PowerShell's Out-File -Encoding utf8 would start an empty file with a BOM.
    if ($env:GITHUB_OUTPUT) { [IO.File]::AppendAllText($env:GITHUB_OUTPUT, "$name=$value`n", (New-Object Text.UTF8Encoding $false)) }
}

function Invoke-Logged {
    param([string]$Name, [string]$Exe, [string[]]$Arguments, [string]$WorkDir = $BuildRoot, [switch]$AllowFail)
    $log = Join-Path $logDir "$Name.log"
    Write-Host "> $Name"
    Push-Location $WorkDir
    try {
        $prev = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
        & $Exe @Arguments 2>&1 | ForEach-Object { "$_" } | Out-File -FilePath $log -Encoding utf8
        $code = $LASTEXITCODE
        $ErrorActionPreference = $prev
    } finally { Pop-Location }
    if ($code -ne 0) {
        $errors = @(Select-String -Path $log -Pattern ': error |^\s*error |\bERROR\b' | ForEach-Object Line | Select-Object -Unique -First 25)
        if ($errors.Count -eq 0) { $errors = @(Get-Content $log -Tail 30) }
        Write-Host "  failed (exit $code). Full log: $log" -ForegroundColor Yellow
        $errors | ForEach-Object { Write-Host "    $_" }
        if (-not $AllowFail) { throw "$Name failed (exit $code). Log: $log" }
        return $false
    }
    return $true
}

function Copy-Tree([string]$From, [string]$To, [string]$Name) {
    # Antivirus can briefly lock newly written DLLs; each pass copies only what is still missing.
    $log = Join-Path $logDir "copy-$Name.log"
    for ($pass = 1; $pass -le 4; $pass++) {
        robocopy $From $To /E /NFL /NDL /NP /R:3 /W:5 "/LOG+:$log" | Out-Null
        $rc = $LASTEXITCODE
        if ($rc -lt 8) { return }
        Write-Host "  copy pass $pass left files behind (robocopy $rc), retrying"
        Start-Sleep -Seconds (15 * $pass)
    }
    throw "Copying $From to $To failed (robocopy $rc). Log: $log"
}

function Invoke-Git([string]$WorkDir, [string[]]$GitArgs) {
    Push-Location $WorkDir
    try {
        $prev = $ErrorActionPreference; $ErrorActionPreference = 'Continue'
        $out = & git @GitArgs 2>&1
        $code = $LASTEXITCODE
        $ErrorActionPreference = $prev
    } finally { Pop-Location }
    if ($code -ne 0) { throw "git $($GitArgs -join ' ') failed in $WorkDir`n$($out -join "`n")" }
    return ($out | Where-Object { $_ -is [string] }) -join "`n"
}

# ---------------------------------------------------------------- tools
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$msbuild = & $vswhere -latest -prerelease -products * -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'MSBuild not found (install Visual Studio or Build Tools with the .NET desktop and web workloads).' }
$dotnet = (Get-Command dotnet.exe -ErrorAction SilentlyContinue).Source
if (-not $dotnet) { throw '.NET SDK (dotnet) not found: it builds the WiX installer projects.' }
# CustomActions.Common is a WiX v3 custom action project (it uses MakeSfxCA). The WiX 3.14 installer registers
# its MSBuild targets only for the Visual Studio versions it knows, so pass their location explicitly.
$wix3Targets = "${env:ProgramFiles(x86)}\MSBuild\Microsoft\WiX\v3.x\wix.ca.targets"
$wix3Sdk = Get-ChildItem "${env:ProgramFiles(x86)}\WiX Toolset v3.*\sdk" -Directory -ErrorAction SilentlyContinue |
           Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
if (-not (Test-Path $wix3Targets) -or -not $wix3Sdk) { throw 'WiX Toolset v3 (3.14) not found: it builds CustomActions.Common.' }
Write-Host "MSBuild:            $msbuild"
Write-Host "dotnet:             $dotnet"
Write-Host "WiX v3 SDK:         $wix3Sdk"
Write-Host "Build root:         $BuildRoot"
Write-Host "Running as:         $env:USERDOMAIN\$env:USERNAME (profile $env:USERPROFILE)"
Write-Host "git:                $((Get-Command git.exe -ErrorAction SilentlyContinue).Source)"

try {
    # ------------------------------------------------------------ 1. sources
    Write-Step 'Sync sources'
    $shas = [ordered]@{}
    foreach ($r in $repos) {
        $dir = Join-Path $BuildRoot $r.Dir
        $fresh = -not (Test-Path (Join-Path $dir '.git'))
        if ($fresh) {
            Write-Host "cloning $($r.Url)"
            Invoke-Git $BuildRoot @('clone', '--quiet', '--no-checkout', '--branch', $r.Branch, $r.Url, $r.Dir) | Out-Null
        } elseif (-not $SkipSync) {
            Invoke-Git $dir @('fetch', '--quiet', '--prune', 'origin', $r.Branch) | Out-Null
        }
        if ($fresh -or -not $SkipSync) {
            Invoke-Git $dir @('checkout', '--quiet', '--force', '-B', $r.Branch, "origin/$($r.Branch)") | Out-Null
            # Antivirus can hold a freshly written DLL for a moment ("Permission denied"): retry the reset.
            for ($try = 1; ; $try++) {
                try { Invoke-Git $dir @('reset', '--quiet', '--hard', "origin/$($r.Branch)") | Out-Null; break }
                catch { if ($try -ge 4) { throw }; Write-Host "  checkout incomplete, retrying ($try)"; Start-Sleep -Seconds (10 * $try) }
            }
            Invoke-Git $dir @('clean', '-fdq') | Out-Null   # keeps ignored build outputs
        }
        $shas[$r.Dir] = Invoke-Git $dir @('rev-parse', 'HEAD')
        Write-Host ("{0,-27} {1} {2}" -f $r.Dir, $r.Branch, $shas[$r.Dir].Substring(0, 7))
    }

    if ($SeedFrom) {
        Write-Step "Seed build outputs from $SeedFrom"
        foreach ($f in $seedFolders) {
            $src = Join-Path $SeedFrom $f
            if (Test-Path $src) {
                # A file the seed cannot copy is not fatal: the build produces it, or the installer build names it.
                try { Copy-Tree $src (Join-Path $BuildRoot $f) ($f -replace '[\\ ]', '_') }
                catch { Write-Host "::warning::Seeding $f was incomplete: $($_.Exception.Message)" }
                Write-Host "seeded $f"
            }
        }
    }

    $stateFile = Join-Path $BuildRoot 'last-build.json'
    $key = ($shas.Values -join '|')
    if (-not $Force -and (Test-Path $stateFile)) {
        $last = Get-Content $stateFile -Raw | ConvertFrom-Json
        if ($last.key -eq $key) {
            Write-Host "`nNo new commits since the last successful build ($($last.stamp)). Nothing to do." -ForegroundColor Green
            Set-Output 'built' 'false'
            exit 0
        }
    }

    # ------------------------------------------------------------ version
    # Every build gets the next version MAJOR.MINOR.BUILD.0:
    #   MAJOR.MINOR  from VisionPro.VMS.ServerSetup\Properties\AssemblyInfo.cs (change them there for a new release line)
    #   BUILD        a counter kept in the build root (build-number.txt), one higher on every build
    # Windows Installer compares only the first three parts when upgrading, so the counter must be the third part.
    # The version is written into the Server Setup AssemblyInfo of the build root clone (reset by the next sync);
    # the MSI, the bundle, the file names and the release tag all take it from there.
    # Set $env:ABS_VERSION (for example 1.1.0.0) to build a specific version instead.
    Write-Step 'Version'
    $asmInfo = Join-Path $BuildRoot 'MachineConfiguration-main\VisionPro.VMS.ServerSetup\Properties\AssemblyInfo.cs'
    $asmText = Get-Content $asmInfo -Raw
    if ($env:ABS_VERSION) {
        $version = $env:ABS_VERSION.Trim()
        if ($version -notmatch '^(\d+)\.(\d+)\.(\d+)\.(\d+)$') { throw "ABS_VERSION '$version' must have four numeric parts." }
        $buildNo = [int]$Matches[3]
    } else {
        if ($asmText -notmatch '(?m)^\[assembly: AssemblyFileVersion\("(\d+)\.(\d+)\.') { throw "No AssemblyFileVersion in $asmInfo" }
        $major = [int]$Matches[1]; $minor = [int]$Matches[2]
        $counterFile = Join-Path $BuildRoot 'build-number.txt'
        $last = 0
        if (Test-Path $counterFile) { $last = [int]((Get-Content $counterFile -Raw).Trim()) }
        if (Test-Path $stateFile) {   # never go below the last build, even if the counter file was lost or ABS_VERSION was used
            $prev = (Get-Content $stateFile -Raw | ConvertFrom-Json).version
            if ($prev -match '^(\d+)\.(\d+)\.(\d+)\.') {
                $pMajor = [int]$Matches[1]; $pMinor = [int]$Matches[2]; $pBuild = [int]$Matches[3]
                if ($pMajor -gt $major -or ($pMajor -eq $major -and $pMinor -gt $minor)) { $major = $pMajor; $minor = $pMinor }
                if ($pMajor -eq $major -and $pMinor -eq $minor) { $last = [Math]::Max($last, $pBuild) }
            }
        }
        $buildNo = $last + 1
        $version = "$major.$minor.$buildNo.0"
    }
    $vp = $version.Split('.') | ForEach-Object { [int]$_ }
    if ($vp[0] -gt 255 -or $vp[1] -gt 255 -or $vp[2] -gt 65535) { throw "Version $version is out of range for Windows Installer (255.255.65535)." }
    $asmText = $asmText -replace '(?m)^\[assembly: AssemblyVersion\("[^"]*"\)\]', "[assembly: AssemblyVersion(`"$version`")]"
    $asmText = $asmText -replace '(?m)^\[assembly: AssemblyFileVersion\("[^"]*"\)\]', "[assembly: AssemblyFileVersion(`"$version`")]"
    Set-Content $asmInfo $asmText -Encoding utf8 -NoNewline
    Write-Host "Version: $version" -ForegroundColor Green
    Set-Output 'version' $version

    # ------------------------------------------------------------ 2. server binaries
    $as = Join-Path $BuildRoot 'VisionProAppServer'
    $solutions = if ($SkipServerBuild) { @() } else { 'ABS.AppServer.sln', 'ABS.NVR.sln', 'ABS.SNMPServer.sln', 'ABS.Analytics.sln' }
    foreach ($sln in $solutions) {
        Write-Step "Build $sln"
        $n = [IO.Path]::GetFileNameWithoutExtension($sln)
        Invoke-Logged "$n-restore" $msbuild @($sln, '-t:restore', '-p:RestorePackagesConfig=true', '-p:Configuration=Release', '-v:m', '-nologo') $as | Out-Null
        $buildArgs = @($sln, '-p:Configuration=Release', '-p:Platform=Any CPU', '-v:m', '-nologo',
            '-p:CopyRetryCount=10', '-p:CopyRetryDelayMilliseconds=3000')
        if (-not (Invoke-Logged "$n-build" $msbuild ($buildArgs + @('-m', "-bl:$logDir\$n.binlog")) $as -AllowFail)) {
            # In a parallel build several projects copy the same dependency (e.g. Quartz.dll) into the shared
            # AppServer\bin\Release at once, and one copy can fail with "Access is denied" (MSBuild does not retry that).
            # Build once more, one project at a time; what already built is skipped.
            Write-Host "  retrying $sln without parallel build" -ForegroundColor Yellow
            Invoke-Logged "$n-build-retry" $msbuild ($buildArgs + @('-m:1', "-bl:$logDir\$n-retry.binlog")) $as | Out-Null
        }
    }

    # ------------------------------------------------------------ 3. web client
    Write-Step 'Build and publish the web client'
    $portalDir = Join-Path $BuildRoot 'WebClientRepo\ABSlnVMS.Web.Portal'
    $portal = Join-Path $portalDir 'ABSlnVMS.Web.Portal\ABSlnVMS.Web.Portal.UI.csproj'
    $publishTmp = Join-Path $BuildRoot "publish-web"
    if (Test-Path $publishTmp) { Remove-Item $publishTmp -Recurse -Force }
    # The TypeScript compile (into tsBundle_20200.js) needs the @types packages from package.json.
    # There is no package-lock.json, so install just those, and only when package.json changes.
    $webProj = Split-Path $portal -Parent
    $pkg = Get-Content (Join-Path $webProj 'package.json') -Raw | ConvertFrom-Json
    $types = @($pkg.devDependencies.PSObject.Properties | Where-Object Name -like '@types/*' | ForEach-Object { "$($_.Name)@$($_.Value)" })
    $pkgHash = (Get-FileHash (Join-Path $webProj 'package.json')).Hash
    $pkgMark = Join-Path $webProj 'node_modules\.types-hash'
    if ($types.Count -and (-not (Test-Path $pkgMark) -or (Get-Content $pkgMark -Raw).Trim() -ne $pkgHash)) {
        $npm = (Get-Command npm.cmd -ErrorAction SilentlyContinue).Source
        if (-not $npm) { throw 'Node.js/npm not found on the build server.' }
        Invoke-Logged 'web-npm-types' $npm (@('install', '--no-save', '--no-package-lock', '--ignore-scripts', '--no-audit', '--no-fund') + $types) $webProj | Out-Null
        $pkgHash | Out-File $pkgMark -Encoding ascii
    }
    # Known @types/jquery conflict with this TypeScript version (see the repo README).
    $legacy = Join-Path $webProj 'node_modules\@types\jquery\legacy.d.ts'
    if (Test-Path $legacy) {
        $t = Get-Content $legacy -Raw
        $t2 = $t -replace 'char: string;', 'char: any;' -replace 'key: string;', 'key: any;'
        if ($t2 -ne $t) { Set-Content $legacy $t2 -Encoding utf8 -NoNewline }
    }
    # The .sln lists projects that are not in the repo, so restore the web project (and its Common reference) only.
    Invoke-Logged 'web-restore' $msbuild @($portal, '-t:restore', '-p:RestorePackagesConfig=true', '-p:Configuration=Release', "-p:SolutionDir=$portalDir\", '-v:m', '-nologo') $portalDir -AllowFail | Out-Null
    # Make the js/css bundles (js1.min.js, ...) before publishing: the publish collects the site files up front.
    Invoke-Logged 'web-bundle' (Join-Path $portalDir '3rd party\BundlerMinifier\BundlerMinifierConsole.exe') @((Join-Path $webProj 'bundleconfig.json')) $webProj | Out-Null
    Invoke-Logged 'web-publish' $msbuild @($portal, '-p:Configuration=Release', '-p:DeployOnBuild=true', '-p:PublishProfile=ReleaseBuild',
        "-p:publishUrl=$publishTmp", '-p:BuildProjectReferences=true', "-p:SolutionDir=$portalDir\",
        '-p:TargetFrameworkVersion=v4.8',   # build machines rarely have the 4.5 targeting pack; the site runs on 4.8
        '-p:PostBuildEvent=',   # its 'BundlerMinifier clean' deletes committed bundle files; web-bundle above already made the bundles
        '-v:m', '-nologo', "-bl:$logDir\web.binlog") $portalDir | Out-Null
    if (-not (Test-Path (Join-Path $publishTmp 'Views\index.html'))) { throw "Web publish produced no Views\index.html in $publishTmp" }
    # Copy over the staging folder without purging, so files the publish does not produce stay in place.
    $webStage = Join-Path $BuildRoot 'Binaries\Release\WebClient'
    Copy-Tree $publishTmp $webStage 'web-stage'

    # ------------------------------------------------------------ 4. setup helpers
    Write-Step 'Build setup helpers'
    $mc = Join-Path $BuildRoot 'MachineConfiguration-main'
    # CustomActions.Common references ABS.Cryptography.dll from packages\ (ignored by git); it is built by the AppServer solution.
    $crypto = Join-Path $as 'AppServer\bin\Release\ABS.Cryptography.dll'
    if (Test-Path $crypto) {
        New-Item -ItemType Directory -Force (Join-Path $mc 'packages\ABS.Cryptography') | Out-Null
        Copy-Item $crypto (Join-Path $mc 'packages\ABS.Cryptography\') -Force
    }
    # The path has spaces, so PowerShell quotes the argument: end it with \\, or the \ escapes the closing quote.
    $wix3Props = @("-p:WixCATargetsPath=$wix3Targets", "-p:WixSdkPath=$wix3Sdk\\")
    foreach ($proj in 'CustomActions.Common\CustomActions.Common.csproj', 'VisionPro.VMS.ServerSetup\VisionPro.VMS.ServerSetup.csproj') {
        $n = Split-Path $proj -Parent
        Invoke-Logged "$n-restore" $msbuild @($proj, '-t:restore', '-p:RestorePackagesConfig=true', '-p:Configuration=Debug', "-p:SolutionDir=$mc\", '-v:m', '-nologo') $mc -AllowFail | Out-Null
        # Both must build: the installers call custom actions by name, so an older CustomActions.Common.CA.dll can miss entry points.
        Invoke-Logged "$n-build" $msbuild (@($proj, '-p:Configuration=Debug', "-p:SolutionDir=$mc\", '-p:TargetFrameworkVersion=v4.8', '-v:m', '-nologo') + $wix3Props) $mc | Out-Null
    }
    foreach ($needed in 'CustomActions.Common\bin\Debug\CustomActions.Common.CA.dll', 'VisionPro.VMS.ServerSetup\bin\Debug\VisionPro Server Setup.exe') {
        if (-not (Test-Path (Join-Path $mc $needed))) { throw "$needed is missing. Seed the build root once with -SeedFrom." }
    }

    # ------------------------------------------------------------ 5. merge modules (WiX)
    $inst = Join-Path $mc 'Installer'
    $built = @()
    foreach ($m in $modules) {
        Write-Step "Merge module $m"
        Invoke-Logged $m $dotnet @('build', (Join-Path $inst "$m\$m.wixproj"), '-c', 'Release', "-p:ModuleVersion=$version", '-nologo', '-v:m') $inst | Out-Null
        $msm = Get-Item (Join-Path $inst "$m\bin\x86\Release\$m.msm") -ErrorAction SilentlyContinue
        if (-not $msm -or $msm.LastWriteTime -lt $started) { throw "$m.msm was not produced by this run." }
        Write-Host ("  {0}  {1:N1} MB" -f $msm.Name, ($msm.Length / 1MB)) -ForegroundColor Green
        $built += $msm.FullName
    }

    # ------------------------------------------------------------ 6. VMS package and setup exe (WiX)
    # The bundle builds ABSlnVMS (VisionPro_VMS.msi, which merges the modules above) and the setup exe.
    # Both take their version from "VisionPro Server Setup.exe"; the drop names them VisionPro_VMS_<version>.
    $exeOk = $false
    if (-not $SkipExe) {
        Write-Step 'VMS setup exe'
        if (Invoke-Logged 'VisionProVMS.Bundle' $dotnet @('build', (Join-Path $inst 'VisionProVMS.Bundle\VisionProVMS.Bundle.wixproj'), '-c', 'Release', '-nologo', '-v:m') $inst -AllowFail) {
            # The MSI and bundle take their version from Server Setup: make sure it is this build's version.
            $launcher = Join-Path $mc 'VisionPro.VMS.ServerSetup\bin\Debug\VisionPro Server Setup.exe'
            $fv = (Get-Item $launcher).VersionInfo
            $exeVersion = '{0}.{1}.{2}.{3}' -f $fv.FileMajorPart, $fv.FileMinorPart, $fv.FileBuildPart, $fv.FilePrivatePart
            if ($exeVersion -ne $version) { throw "VisionPro Server Setup.exe has version $exeVersion, expected $version." }
            $stage = Join-Path $BuildRoot "stage-$stamp"
            New-Item -ItemType Directory -Force -Path $stage | Out-Null
            foreach ($o in @(@{ From = "ABSlnVMS\bin\x86\Release\en-US\VisionPro_VMS.msi"; To = "VisionPro_VMS_$version.msi" },
                             @{ From = "VisionProVMS.Bundle\bin\x86\Release\VisionPro_VMS.exe"; To = "VisionPro_VMS_$version.exe" })) {
                $f = Get-Item (Join-Path $inst $o.From) -ErrorAction SilentlyContinue
                if (-not $f -or $f.LastWriteTime -lt $started) { Write-Host "  $($o.From) was not produced by this run" -ForegroundColor Yellow; continue }
                $dest = Join-Path $stage $o.To
                Copy-Item $f.FullName $dest -Force
                $built += $dest
                Write-Host ("  {0}  {1:N1} MB" -f $o.To, ($f.Length / 1MB)) -ForegroundColor Green
            }
            $exeOk = Test-Path (Join-Path $stage "VisionPro_VMS_$version.exe")
        }
        if (-not $exeOk) {
            Write-Host '::warning::The VMS setup exe was not produced (the merge modules were). See the VisionProVMS.Bundle log. If the exe disappears right after the build, an antivirus is removing it: exclude the build folder.'
        }
    }

    # ------------------------------------------------------------ 7. drop
    Write-Step 'Collect the drop'
    $drop = Join-Path $BuildRoot "drop\$stamp"
    New-Item -ItemType Directory -Force -Path $drop | Out-Null
    $built | ForEach-Object { Copy-Item $_ $drop }
    $stageDir = Join-Path $BuildRoot "stage-$stamp"
    if (Test-Path $stageDir) { Remove-Item $stageDir -Recurse -Force }
    $info = [ordered]@{ version = $version; stamp = $stamp; key = $key; commits = $shas; exe = $exeOk; files = @($built | ForEach-Object { Split-Path $_ -Leaf }) }
    $info | ConvertTo-Json -Depth 4 | Out-File (Join-Path $drop 'build-info.json') -Encoding utf8
    $info | ConvertTo-Json -Depth 4 | Out-File $stateFile -Encoding utf8
    # Only a completed build uses up its number; a failed run is retried with the same version.
    $buildNo | Out-File (Join-Path $BuildRoot 'build-number.txt') -Encoding ascii

    # keep the last 10 drops and logs
    foreach ($d in 'drop', 'logs') {
        Get-ChildItem (Join-Path $BuildRoot $d) -Directory | Sort-Object Name -Descending | Select-Object -Skip 10 | Remove-Item -Recurse -Force
    }

    Set-Output 'built' 'true'
    Set-Output 'drop' $drop
    Set-Output 'tag' "v$version"
    Set-Output 'exe' $exeOk.ToString().ToLower()
    Write-Host "`nDone in $([int]((Get-Date) - $started).TotalMinutes) min. Drop: $drop" -ForegroundColor Green
    exit 0
}
catch {
    Write-Host "::error::$($_.Exception.Message)"
    Set-Output 'built' 'failed'
    exit 1
}
