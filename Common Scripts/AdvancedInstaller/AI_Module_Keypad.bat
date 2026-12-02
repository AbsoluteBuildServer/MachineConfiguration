set AI="%AI_EXE_PATH%"

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=C:\Builds\5\Vicon VMS\Client\src

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ViconVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI For Keypad-Module						 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ViconVMS\Module_Keypad.aip" /NewSync ProgramFilesFolder\VICON\Valerus Keypad PLC %TFSDrop%\Installation\Vicon_VMS\Src\KeyPad\ViconDrivers
																																		
REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ViconVMS\Vicon Keypad_EXE.aip" /NewSync WindowsVolume\TempFolder %TFSDrop%\Installation\Vicon_VMS\Src\KeyPad\ViconDrivers