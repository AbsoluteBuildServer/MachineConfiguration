set AI=%AI_EXE_PATH%
REM set OutputLocation=U:\AISetup

REM set BUILD_SOURCESDIRECTORY=D:\Work\ABSln VMS
pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\*.*" /S /D
REM pause


@echo ========================================================================
@echo ====== 		Run AI For RunAI_AS-Module 			 =========
@echo ========================================================================
@echo ========================================================================
@echo We need to copy latest player to the webclient folder
@echo ========================================================================

Echo Deleting Player folder
REM rd /S /Q %TFSDrop%\Installation\ABSln_VMS\Src\WebClient\player\windows
REM rd /S /Q %TFSDrop%\Installation\ABSln_VMS\Src\WebClient\player\mac
REM rd /S /Q %TFSDrop%\Installation\ABSln_VMS\Src\WebClient\player\linux
REM robocopy "\\10.10.20.2\NextGen\Team-Player\fb-plugin\LatestForInstall\player" %TFSDrop%\Installation\Vicon_VMS\Src\WebClient\player\ /E
"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\Module_WEB.aip" /NewSync APPDIR\WebClient %TFSDrop%\Installation\ABSln_VMS\Src\WebClient
REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\Module_WEB.aip"


