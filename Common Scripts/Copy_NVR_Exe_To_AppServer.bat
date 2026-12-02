@echo ========================================================================
@echo ====== 		Copy Latest nvr.exe into AppServer folder		 =========
@echo ========================================================================

REM "C:\Windows\System32\xcopy" "%SourcesDir%\Main\Installations\ViconVMS\ExeBuildSetupFiles\Vicon_NVR*.exe" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles\

REM robocopy "C:\Builds\6\Vicon VMS\Client\src\Main\Installations\ViconVMS\ExeBuildSetupFiles" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles Vicon_NVR*.exe
REM robocopy "%SourcesDir%\Main\Installations\ViconVMS\ExeBuildSetupFiles" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles Vicon_NVR*.exe
robocopy "%SourcesDir%\Main\Installations\ViconVMS\output-exe" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\AppServer\SetupFiles "Vicon_NVR*.exe"





