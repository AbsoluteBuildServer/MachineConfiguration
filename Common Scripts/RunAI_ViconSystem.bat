set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=C:\Builds\5\ABSln VMS\Client\src

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI for ABSln System 						 =========
@echo ========================================================================
pause

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\ABSlnSystem\ABSlnSystem.aip" -buildslist DefaultBuild

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\ABSlnSystem\ABSlnSystem.aip" -buildslist ExeBuild

REM "AdvancedInstaller.com" /build "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\InstallManager\InstallManager.aip

pause