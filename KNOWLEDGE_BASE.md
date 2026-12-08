# MachineConfiguration – Knowledge Base of Recent Changes

Written for: engineers maintaining the installer projects.

Full knowledge base (licensing, migrations, services, open items): `VisionProAppServer/docs/KNOWLEDGE_BASE.md`.

## Installer changes

- `Module_AS.aip` (AppServer module, Advanced Installer):
  - Sources repointed to the Release output; LicProtector references removed.
  - `ABS.License.Offline.dll` added to the module.
  - `ABS.Provider.ONVIF.data` taken from the `Providers` copy.
  - `ActivationLicense` points at `C:/ABSLicenseVendor/ABS.ActivationLicense.dat` (not stored in git).
  - Services `ABS AppServer` and `ABS RAS` defined here.
- `Module_NVR.aip`: service `ABS NVR`.

## Installer cleanup (second pass)

Both modules (`Module_AS.aip`, `Module_NVR.aip`):
- **Services start at install**: `ServiceControl` `Event` changed from `128` to `129`.
- **Sync folder** repointed to the Release output (`AppServer\bin\Release`, `NVR\Bin\Release`) and now excludes `Log`, `Database`, `Statistics`, `Data`, `App.config`, `*.vshost.exe`. The sync added every file in that tree, which caused the `_1`/`_2` duplicates, sequence-0 rows (MSI error 1334), and shipped a developer DB.
- **Duplicates removed**: `Providers` copies of DLLs and XML docs that also exist in the app root. AS: 48 files and 28 components. NVR: 50 files and 29 components, plus the XML-doc rows in `Ionic.Zip.xml` (AS key path moved to `README.txt`).
- **Stale sources repointed**: `ABS.*` rows that pointed at old `SysTrayApp`/`Providers`/`BuildOutput` copies now point at the Release root. `IQeyeModelData.xml` comes from the ONVIF provider's Release output.
- **Tray apps auto-start**: a `StartupFolder` directory and a second shortcut (`ApplicationServerUtils_Startup`, `NVRUtils_Startup`) for each tray exe.

Third pass (no `BuildOutput` sources left):
- `Module_SNMP.aip`: rows and sync folder moved from `F:\TestBinary\BuildOutput\SNMP` to `VisionProAppServer\SNMPServer\ABS.SNMPServer.Host\bin\Release`. SQLite, ONVIF data and `IQeyeModelData.xml` come from the AppServer / ONVIF Release outputs.
- `Module_AS.aip` / `Module_NVR.aip`: XML doc and `.pdb` rows that only existed in `BuildOutput` removed. RedundancyAgent `System.Data.SQLite.dll`, SysTrayApp `Microsoft.Web.Administration.dll` and the root/Tester `ABS.Redundancy.Agent.AppServer.dll` now come from the Release output.

Before building: delete `Module_SNMP-cache` as well as `Module_AS-cache`, `Module_NVR-cache`, `ABSlnVMS-cache`. A stale cache causes error 1334. Details are in the full KB, section 4.

## Branding assets

- `VisionPro.VMS.ServerSetup/CameraIcon.ico`: server-style icon (white mark rotated 180° on green tile).
- `VisionPro.VMS.ServerSetup/Resources/ABSLogo.png`: B and S stretched to the width of A.
- `VisionPro.VMS.ServerSetup/VisionLogo.ico`: updated.

## Not in git (build outputs, do not commit)

`output-msm/`, `output-exe/`, `*-cache/`, `Module_AS.back(14.6).aip`.
