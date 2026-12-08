set AI=%AI_EXE_PATH%

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\*.*" /S /D

@echo ========================================================================
@echo We need to copy IG file to the application server folder
@echo ========================================================================

REM "C:\Windows\System32\xcopy" %BUILD_SOURCESDIRECTORY%\ABSlnVMS\output-exe\*IG*.* %TFSDrop%\Installation\ABSln_VMS\Src\AppServer\SetupFiles\




@echo ========================================================================
@echo We need to Set the version of the VMS and create a version file in the
@echo AS directory
@echo ========================================================================

for /f "tokens=1,2 delims=_ " %%a in ("%Version%") do set Name=%%a&set Ver=%%b
"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSlnVMS.aip" /SetVersion %Ver%

@echo ========================================================================
@echo ====== 		Run AI for ABSln VMS    		     =========
echo ========================================================================

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSlnnetGateway_EXE.aip" -buildslist ExeBuild
"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSlnVMS.aip" -buildslist ExeBuild

