@echo off
set MSBUILD_PATH="C:\Program Files\Microsoft SQL Server Management Studio 22\Release\MSBuild\Current\Bin\MSBuild.exe"
set PROJECT_PATH="SourceCode\RestaurantIHEC.WPF.csproj"
set EXE_PATH="SourceCode\bin\Any CPU\Debug\net8.0-windows\RestaurantIHEC.exe"

echo ===================================================
echo   GESTION RESTAURANT IHEC - LANCEMENT RAPIDE
echo ===================================================
echo.

if not exist %MSBUILD_PATH% (
    echo [ERREUR] MSBuild non trouve. 
    echo Veuillez verifier l'installation de SQL Server Management Studio 22 ou Visual Studio.
    pause
    exit /b
)

echo [1/2] Compilation du projet...
%MSBUILD_PATH% %PROJECT_PATH% /t:Build /p:Configuration=Debug /p:Platform="Any CPU" /nologo /verbosity:minimal

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERREUR] La compilation a echoue.
    pause
    exit /b
)

echo.
echo [2/2] Lancement de l'application...
start "" %EXE_PATH%

echo.
echo Application lancee avec succes !
echo.
pause
