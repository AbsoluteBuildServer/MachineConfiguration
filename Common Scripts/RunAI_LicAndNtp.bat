set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\*.*" /S /D

rem "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\NVR\NVR.aip" /SetOutputLocation -buildname MsiBuild -path %OutputLocation%\MSI

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\NVR\NVR.aip" /SetOutputLocation -buildname ExeBuild -path %OutputLocation%\EXE

REM "AdvancedInstaller.com" /build "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\NVR\NVR.aip" -buildslist "MsiBuild" 

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\License Protector\License Protector.aip"

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\NTP\NTP.aip" -buildslist ExeBuild 

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR\NVR.aip" /NewSync APPDIR\NVR \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\NVR 

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\NVR\NVR.aip" -buildslist MsiBuild

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\NVR\NVR.aip" -buildslist ExeBuild 


REM @echo ========================================================================
REM @echo ====== 		Copy Latest nvr.exe into AppServer folder		 =========
REM @echo ========================================================================

REM "C:\Windows\System32\xcopy" "%SourcesDir%\Main\Installations\ViconVMS\ExeBuildSetupFiles\Vicon_NVR*.exe" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles\

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\AppServer\AppServer.aip" /NewSync APPDIR\AppServer \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\AppServer\AppServer.aip" -buildslist MsiBuild

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\AppServer\AppServer.aip" -buildslist ExeBuild

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\WebClient\WebClient.aip" /NewSync APPDIR\WebClient \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\WebClient\WebClient.aip" -buildslist MsiBuild

REM REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\ABSlnSystem\ABSlnSystem.aip" -buildslist DefaultBuild

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\ABSlnSystem\ABSlnSystem.aip" -buildslist ExeBuild

REM REM "AdvancedInstaller.com" /build "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\InstallManager\InstallManager.aip