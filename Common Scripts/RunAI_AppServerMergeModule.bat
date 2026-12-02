set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup

REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS
pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D
REM pause


@echo ========================================================================
@echo ====== 		Run AI For RunAI_AS-Module 			 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\AS-Module.aip" /NewSync APPDIR\AppServer \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NvrMergeModule.aip" -buildslist MsiBuild
"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\AS-Module.aip"

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NvrMergeModule.aip" -buildslist ExeBuild
