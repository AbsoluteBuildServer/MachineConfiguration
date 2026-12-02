@echo ========================================================================
@echo ====== 		Copy Publish to DropFolder 		 =========
@echo ========================================================================
REM echo D|"C:\Windows\System32\xcopy" "\\10.10.20.2\NextGen\Team-Player\fb-plugin\LatestForInstall\player*" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\ /E /K 
robocopy \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient %DropFolder%\WebClient\ /E
REM "C:\Windows\System32\xcopy" \\10.10.20.2\NextGen\Team-Player\fb-plugin\LatestForInstall\player* \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\ /S /E /K 
