set AI="C:\Program Files (x86)\Caphyon\Advanced Installer 13.0\bin\x86"

REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS
REM set OutputLocation=U:\AISetup

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D

@echo ========================================================================
@echo ====== 		Run AI for ViconPlayer_EXE 							 =========
@echo ========================================================================

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconPlayer_EXE.aip" /NewSync APPDIR\WebClient \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconPlayer_EXE.aip" -buildslist ExeBuild

