set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D

rem "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR\NVR.aip" /SetOutputLocation -buildname MsiBuild -path %OutputLocation%\MSI

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR\NVR.aip" /SetOutputLocation -buildname ExeBuild -path %OutputLocation%\EXE

REM "AdvancedInstaller.com" /build "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR\NVR.aip" -buildslist "MsiBuild" 


REM @echo ========================================================================
REM @echo ====== 		Copy Latest nvr.exe into AppServer folder		 =========
REM @echo ========================================================================

REM "C:\Windows\System32\xcopy" "%SourcesDir%\Main\Installations\ViconVMS\ExeBuildSetupFiles\Vicon_NVR*.exe" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles\

@echo ========================================================================
@echo ====== 		Run AI For ViconIG_MSI folder						 =========
@echo ========================================================================

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconIG_MSI.aip" /NewSync APPDIR\Proxy \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\Proxy

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconIG_MSI.aip" -buildslist MsiBuild

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconIG_EXE.aip" -buildslist ExeBuild 
