@echo ================================================================================================================================================
@echo ================== 		Replace PFX client/server "ABSln system lab" with ABSln external CA (GoDaddy)					 =====================================
@echo ================================================================================================================================================


attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\*.*" /S /D


"C:\Windows\System32\xcopy" "D:\BuildTools\PFX_File\ABSlnVMS.pfx" "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\CerFile\pfxfile\" /R /Y


