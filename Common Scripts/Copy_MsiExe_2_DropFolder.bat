@echo ========================================================================
@echo ====== 		Copy list of Files into Client folders 		 =========
@echo ========================================================================

@echo ====== First Clean the folder  =========

Echo Deleting all files in %DropFolder%
rem del %DropFolder%\* /F /Q

Echo Deleting all folders from %DropFolder%
rem for /d %%p in (%DropFolder%\*) Do rd /Q /S "%%p"
@echo Folder deleted.


@echo ====== Copy MSI and EXE  =========
REM xcopy "%SourcesDir%\Main\Installations\ViconVMS\MsiBuildSetupFiles\AppServer.msi" "%DropFolder%\MSI\AppServer.msi"

REM xcopy "%SourcesDir%\Main\Installations\ViconVMS\MsiBuildSetupFiles\NVR.msi" "%DropFolder%\MSI\NVR.msi"

REM xcopy "%SourcesDir%\Main\Installations\ViconVMS\MsiBuildSetupFiles\License Protector.msi" "%DropFolder%\MSI\License Protector.msi"

"C:\Windows\System32\xcopy" %SourcesDir%\Main\Installations\ViconVMS\ExeBuildSetupFiles\*.*" "%DropFolder%\EXE\"

"C:\Windows\System32\xcopy" %SourcesDir%\Main\Installations\ViconVMS\MsiBuildSetupFiles\*.*" "%DropFolder%\MSI\"

"C:\Windows\System32\xcopy" %SourcesDir%\Main\Installations\ViconVMS\InstallManager\InstallManager-SetupFiles\InstallManager.exe "%DropFolder%\MSI\"

"C:\Windows\System32\xcopy" %SourcesDir%\Main\Installations\ViconVMS\InstallManager\InstallManager-SetupFiles\InstallManager.msi "%DropFolder%\MSI\"

Echo copy Vicon VMS System  EXE 
"C:\Windows\System32\xcopy" %SourcesDir%\Main\Installations\ViconVMS\ExeBuild\*.*" "%DropFolder%\EXE\"

Echo copy webclient files
"C:\Windows\System32\xcopy" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient %DropFolder%\WebClient\ /S /E /K 