set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=D:\Work\ABSln VMS

pushd %AI%

REM attrib -r "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\*.*" /S /D
attrib -r "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\*.*" /S /D


rem "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\NVR\NVR.aip" /SetOutputLocation -buildname MsiBuild -path %OutputLocation%\MSI

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\NVR\NVR.aip" /SetOutputLocation -buildname ExeBuild -path %OutputLocation%\EXE

REM "AdvancedInstaller.com" /build "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\NVR\NVR.aip" -buildslist "MsiBuild" 


REM @echo ========================================================================
REM @echo ====== 		Copy Latest nvr.exe into AppServer folder		 =========
REM @echo ========================================================================

REM "C:\Windows\System32\xcopy" "%SourcesDir%\Main\Installations\ViconVMS\ExeBuildSetupFiles\Vicon_NVR*.exe" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles\

@echo ========================================================================
@echo ====== 		Run AI For ABSlnIG_EXE folder						 =========
@echo ========================================================================

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSlnIG_EXE.aip" /NewSync WindowsVolume\TempFolder %TFSDrop%\Installation\ABSln_VMS\Src\Proxy


REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSlnIG_EXE.aip" -buildslist MsiBuild

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSlnIG_EXE.aip" -buildslist ExeBuild 

@echo ========================================================================
@echo We need to copy IG file to the application server folder
@echo ========================================================================

REM del \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles\*ig*.exe /f /q
REM robocopy "%BUILD_SOURCESDIRECTORY%\ViconVMS\output-exe" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles "*IG*.exe"