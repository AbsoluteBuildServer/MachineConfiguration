set AI=%AI_EXE_PATH%

REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS
REM set OutputLocation=U:\AISetup

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI for Player 							 =========
@echo ========================================================================

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconPlayer_MSI" /NewSync APPDIR\Player32 \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\Player\32bit\PLUGIN_OUT_DIR_32

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconPlayer_MSI.aip" -buildslist MsiBuild

