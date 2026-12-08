@echo ================================================================================================================================================
@echo ================== 		Replace Player PFX "ABSln system lab" with ABSln external CA (GoDaddy)					 =====================================
@echo ================================================================================================================================================



attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\*.*" /S /D


"C:\Windows\System32\xcopy" "C:\Build_Tools\PFX_File\ABSlnVMS.pfx" "%BUILD_SOURCESDIRECTORY%\Main\Installations\ABSlnVMS\CerFile\pfxfile\" /R /Y


