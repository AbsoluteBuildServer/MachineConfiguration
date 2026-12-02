@echo ================================================================================================================================================
@echo ================== 		Replace Player PFX "Vicon system lab" with Vicon external CA (GoDaddy)					 =====================================
@echo ================================================================================================================================================



attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\*.*" /S /D


"C:\Windows\System32\xcopy" "C:\Build_Tools\PFX_File\ViconVMS.pfx" "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\CerFile\pfxfile\" /R /Y


