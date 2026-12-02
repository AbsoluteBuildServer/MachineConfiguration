@echo ========================================================================
@echo ====== 		Copy Files into LatestCryptography folder		 =========
@echo ========================================================================


robocopy "%BUILD_SOURCESDIRECTORY%\Server\Common\VII.Cryptography\bin\release" \\10.10.20.2\TFSDrop\Installation\LatestCryptography\ /E




