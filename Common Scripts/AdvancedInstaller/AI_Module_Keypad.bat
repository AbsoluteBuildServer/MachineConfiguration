set AI="%AI_EXE_PATH%"

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=C:\Builds\5\ABSln VMS\Client\src

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI For Keypad-Module						 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\Module_Keypad.aip" /NewSync ProgramFilesFolder\ABSLN\VisionPro Keypad PLC %TFSDrop%\Installation\ABSln_VMS\Src\KeyPad\ABSlnDrivers
																																		
REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\ABSln Keypad_EXE.aip" /NewSync WindowsVolume\TempFolder %TFSDrop%\Installation\ABSln_VMS\Src\KeyPad\ABSlnDrivers