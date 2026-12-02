set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup

REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS
pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D
REM pause


@echo ========================================================================
@echo ====== 		Run AI For RunAI_NVR-Module 			 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\Module_ViconNetGateway.aip" /NewSync APPDIR\NVR \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\ViconNetGateway 

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\Module_ViconNetGateway.aip" -buildslist MsiBuild
"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\Module_ViconNetGateway.aip"


"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR-Module.aip" /NewSync APPDIR\NVR \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\NVR 

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR-Module.aip" -buildslist MsiBuild
"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR-Module.aip"

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR-Module.aip" -buildslist ExeBuild
