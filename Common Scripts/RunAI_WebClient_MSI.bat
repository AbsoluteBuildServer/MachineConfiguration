set AI=%AI_EXE_PATH%

REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS
REM set OutputLocation=U:\AISetup

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI for WebClient 							 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconWeb_MSI.aip" /NewSync APPDIR\WebClient \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconWeb_MSI.aip" -buildslist MsiBuild

