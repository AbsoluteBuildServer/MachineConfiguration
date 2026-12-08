set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=C:\Builds\5\ABSln VMS\Client\src

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI For Keypad-EXE						 =========
@echo ========================================================================

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSln keypad_EXE.aip" -buildslist ExeBuild

