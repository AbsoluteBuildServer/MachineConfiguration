REM set BUILD_SOURCESDIRECTORY=C:\Builds\6\Vicon VMS\Client\src
echo %BUILD_SOURCESDIRECTORY% 
 
REM call "C:\Program Files (x86)\Microsoft Visual Studio 12.0\VC\vcvarsall.bat" x86


"C:\Program Files (x86)\MSBuild\14.0\Bin\MSBuild.exe" "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\VMSSetup.sln" /m:2 /fileloggerparameters:LogFile="%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\VMSSetup_debug.log" /t:rebuild /p:configuration=Debug
rem C:\Program Files (x86)\MSBuild\12.0\bin\MSBuild.exe 
