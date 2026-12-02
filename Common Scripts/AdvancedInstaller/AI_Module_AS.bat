set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup

REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS
pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ViconVMS\*.*" /S /D
REM pause

@echo ========================================================================
@echo We need to Set the version of the VMS and create a version file in the
@echo AS directory
@echo ========================================================================

for /f "tokens=1,2 delims=_ " %%a in ("%Version%") do set Name=%%a&set Ver=%%b
echo %Ver%>"%TFSDrop%\Installation\Vicon_VMS\Src\AppServer\VMS_version.txt"


@echo ========================================================================
@echo ====== 		Run AI For RunAI_AS-Module 			 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ViconVMS\Module_AS.aip" /NewSync APPDIR\AppServer %TFSDrop%\Installation\Vicon_VMS\Src\AppServer
REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ViconVMS\Module_AS.aip"


