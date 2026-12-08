set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup

REM set BUILD_SOURCESDIRECTORY=D:\Work\ABSln VMS
pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\*.*" /S /D
REM pause


@echo ========================================================================
@echo ====== 		Run AI For RunAI_Player-Module 			 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\Module_Player32.aip" /NewSync APPDIR\Player32 %TFSDrop%\Installation\ABSln_VMS\Src\Player\32bit\PLUGIN_OUT_DIR_32
"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\Module_Player32.aip"

REM running sync for player msi on WindowsVolume\TempFolder
REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\ABSlnPlayer_MSI.aip" /NewSync WindowsVolume\TempFolder %TFSDrop%\Installation\ABSln_VMS\Src\Player\32bit\PLUGIN_OUT_DIR_32
