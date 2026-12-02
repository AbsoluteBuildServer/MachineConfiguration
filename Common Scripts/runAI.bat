set AI="C:\Program Files (x86)\Caphyon\Advanced Installer 13.0\bin\x86"

set OutputLocation=U:\AISetup

rem pushd %AI%
rem "AdvancedInstaller.com" /edit %SourcesDirectory%\ViconVMS\AppServer\AppServer.aip /SetVersion 1.0.0
dir > c:\test\AIFolder.txt
%AI%\AdvancedInstaller.com /edit %SourcesDirectory%\Main\Installations\ViconVMS\AppServer\AppServer.aip /SetOutputLocation -buildname MsiBuild -path %OutputLocation%\MSI

%AI%\AdvancedInstaller.com /edit %SourcesDirectory%\Main\Installations\ViconVMS\AppServer\AppServer.aip /SetOutputLocation -buildname ExeBuild -path %OutputLocation%\EXE

rem "{ [-buildslist <builds_list>] ""|""[-configurationslist <configurations_list>] }"

%AI%\AdvancedInstaller.com /build %SourcesDirectory%\Main\Installations\ViconVMS\AppServer\AppServer.aip -buildslist "MsiBuild;ExeBuild"


