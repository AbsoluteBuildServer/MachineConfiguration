
 attrib -r "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\packages\VII.Cryptography\*.*" /S /D
 del "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\packages\VII.Cryptography\*.*" /f /q

robocopy \\10.10.20.2\TFSDrop\Installation\LatestCryptography "%BUILD_SOURCESDIRECTORY%\Main\Installations\ViconVMS\packages\VII.Cryptography" /E