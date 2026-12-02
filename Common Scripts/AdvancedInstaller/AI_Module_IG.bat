set AI=%AI_EXE_PATH%

REM set OutputLocation=U:\AISetup
REM set BUILD_SOURCESDIRECTORY=C:\Builds\5\Vicon VMS\Client\src

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\ViconVMS\*.*" /S /D

REM @echo ========================================================================
REM @echo ====== 		Copy Latest nvr.exe into AppServer folder		 =========
REM @echo ========================================================================
@echo ========================================================================
@echo ====== 		Run AI For IG-Module						 =========
@echo ========================================================================

"AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\ViconVMS\Module_IG.aip" /NewSync APPDIR\InternetGateway \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\Proxy

REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\ViconVMS\Module_IG.aip" 

