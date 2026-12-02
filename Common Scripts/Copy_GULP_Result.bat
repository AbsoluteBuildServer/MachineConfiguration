@echo ========================================================================
@echo ====== 		Copy GulpResult into AI src dir 		 =========
@echo ========================================================================

REM Echo Deleting StandalonePlayer folder
REM rd /S /Q \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\player\StandalonePlayer

REM echo D|"C:\Windows\System32\xcopy" "\\10.10.20.2\NextGen\Team-Player\fb-plugin\LatestForInstall\player*" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\ /E /K 
REM robocopy "%BUILD_SOURCESDIRECTORY%\ViconVMS.Web.Portal\ViconVMS.Web.StandalonePlayer\dist\index.html" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\player\StandalonePlayer /E

"C:\Windows\System32\xcopy.exe" "%BUILD_SOURCESDIRECTORY%\ViconVMS.Web.Portal\ViconVMS.Web.Portal\App\Content\*.*" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\App\Content /E /Y /R /I
"C:\Windows\System32\xcopy.exe" "%BUILD_SOURCESDIRECTORY%\ViconVMS.Web.Portal\ViconVMS.Web.Portal\LoginApp\Content\*.*" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\LoginApp\Content /E /Y /R /I
"C:\Windows\System32\xcopy.exe" "%BUILD_SOURCESDIRECTORY%\ViconVMS.Web.Portal\ViconVMS.Web.Portal\ExPlayer\Content\*.*" \\10.10.20.2\TFSDrop\Installation\Vicon_VMS\Src\WebClient\ExPlayer\Content /E /Y /R /I