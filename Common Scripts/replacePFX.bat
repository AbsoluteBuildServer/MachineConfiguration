@echo ================================================================================================================================================
@echo ================== 		Replace PFX client/server "Vicon system lab" with Vicon external CA (GoDaddy)					 =====================================
@echo ================================================================================================================================================


attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D


"C:\Windows\System32\xcopy" "D:\BuildTools\PFX_File\ViconVMS.pfx" "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\CerFile\pfxfile\" /R /Y


