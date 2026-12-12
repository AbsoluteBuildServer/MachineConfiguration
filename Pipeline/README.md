# Build pipeline

```
VisionProAppServer (main) ─┐                     build server (self-hosted runner, label abs-build)
WebClientRepo (master) ────┼─ push / 15-min poll ─►  1. pull the 3 repos into the build root
MachineConfiguration (main)┘                        2. MSBuild ABS.AppServer.sln, ABS.NVR.sln, ABS.SNMPServer.sln
                                                    3. publish the web client → Binaries\Release\WebClient
                                                    4. build CustomActions.Common, VisionPro.VMS.ServerSetup
                                                    5. WiX v5 (Installer\): Module_AS, Module_NVR, Module_SNMP, Module_WEB (.msm)
                                                    6. WiX v5 (Installer\): ABSlnVMS + bundle → VisionPro_VMS_<version>.msi/.exe
                                                    7. GitHub release build-<stamp> in MachineConfiguration
```

- Workflow: `.github/workflows/build-installers.yml` (this repo).
- Script: `Pipeline/Build-Installers.ps1`, which can also be run by hand on the build server.
- If no repo has new commits, the scheduled run ends in seconds without building.
- Builds run in their own folder (default `F:\ABSBuild`, set by `ABS_BUILD_ROOT` in the runner's `.env`). Its clones are reset to the remote on every run, so never develop in it.
- Each run keeps `drop\<stamp>` (MSMs, exe, `build-info.json` with the commit of each repo) and `logs\<stamp>` (one log per step, plus MSBuild binlogs). The last 10 of each are kept.

## One-time setup on the build server

1. Sign in as the account that has Visual Studio, the .NET SDK, WiX Toolset 3.14 (for CustomActions.Common) and the GitHub SSH keys.
2. On GitHub, open MachineConfiguration > Settings > Actions > Runners > New self-hosted runner and copy the token.
3. In an elevated PowerShell:
   ```powershell
   F:\TestBinary\MachineConfiguration-main\Pipeline\Install-BuildRunner.ps1 -Token <token> -BuildRoot F:\ABSBuild -SeedFrom F:\TestBinary
   ```
   `-SeedFrom` copies in the files that no build produces (ExportMedia, Help, the custom action DLL). It is needed only once.
4. Exclude the build root and `C:\actions-runner` from antivirus scanning. **Kaspersky** (on the current PC) blocks MSBuild from writing `Quartz.dll`, which fails the AppServer build, and can delete the setup exe right after it is built.
5. Optional, for builds right after a push instead of within 15 minutes:
   - create a fine-grained token with *Contents: read and write* on AbsoluteBuildServer/MachineConfiguration;
   - add it as secret `BUILDSERVER_TOKEN` in VisionProAppServer and WebClientRepo.

## Run a build by hand
- **From GitHub:** Actions > Build installers > Run workflow.
- **On the server:** `Pipeline\Build-Installers.ps1 -Force`. Add `-SkipExe` to build only the MSMs.

## Notes
- `CustomActions.Common` needs the WiX 3 toolset to rebuild. Without it, the pipeline reuses the seeded `CustomActions.Common.CA.dll`.
- The web client and setup helpers are compiled against .NET 4.8 (`TargetFrameworkVersion=v4.8`), because build machines rarely have the 4.5/4.6 targeting packs.
- The pipeline makes the js/css bundles itself and turns off the web project's post-build `BundlerMinifier clean`.
- `-SkipServerBuild` reuses the AppServer/NVR/SNMP binaries already in the build root, for packaging-only runs.
