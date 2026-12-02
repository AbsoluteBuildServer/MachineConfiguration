set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=C:\Builds\5\Vicon VMS\Client\src

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ViconVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI For Keypad-EXE						 =========
@echo ========================================================================

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ViconVMS\Vicon keypad_EXE.aip" -buildslist ExeBuild

