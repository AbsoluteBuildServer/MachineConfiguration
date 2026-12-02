set AI=%AI_EXE_PATH%
REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS

REM set OutputLocation=U:\AISetup

pushd %AI%

attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D

REM "AdvancedInstaller.com" /edit "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconNVR_EXE.aip" /NewSync APPDIR\NVR \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\NVR 

"AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\ViconNVR_EXE.aip" -buildslist ExeBuild
	
	
REM "AdvancedInstaller.com" /rebuild "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\NVR\NVR.aip" -buildslist ExeBuild 

