set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup

REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS
pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D
REM pause


@echo ========================================================================
@echo ====== 		Run AI For RunAI_Player-Module 			 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\Module_Player32.aip" /NewSync APPDIR\Player32 %TFSDrop%\Installation\Vicon_VMS\Src\Player\32bit\PLUGIN_OUT_DIR_32
"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\Module_Player32.aip"

REM running sync for player msi on WindowsVolume\TempFolder
REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconPlayer_MSI.aip" /NewSync WindowsVolume\TempFolder %TFSDrop%\Installation\Vicon_VMS\Src\Player\32bit\PLUGIN_OUT_DIR_32
