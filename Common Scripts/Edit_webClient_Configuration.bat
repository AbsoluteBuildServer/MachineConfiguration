@echo ============================================================================================================
@echo ====== 		Run ContentFileEditor.exe 		  ============================================================
@echo ====== this exe automatic change configuration of Web.config and ResourceVersions.config contents ==========
@echo ============================================================================================================

@echo ======  for testing
REM set BUILD_SOURCESDIRECTORY=D:\Work\Vicon VMS\Main\Installations\ViconVMS
REM @echo exe path:
REM @echo %BUILD_SOURCESDIRECTORY%\Tools\ContentFileEditor.exe
REM pause
REM @echo change dir to %BUILD_SOURCESDIRECTORY%\Tools\
REM pushd %BUILD_SOURCESDIRECTORY%\Tools\
REM pause
REM "%BUILD_SOURCESDIRECTORY%\Tools\ContentFileEditor.exe"
@echo ======

start /d "D:\BuildTools\Tools\" ContentFileEditor.exe



