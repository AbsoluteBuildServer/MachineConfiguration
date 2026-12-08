set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI For SNMP-Module  					 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ViconVMS\Module_SNMP.aip" /NewSync APPDIR\SNMP \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\SNMP

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ABSlnVMS\Module_SNMP.aip" 

