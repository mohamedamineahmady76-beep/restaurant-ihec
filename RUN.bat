@echo off
setlocal enabledelayedexpansion

echo.
echo ============================================================
echo  COMPILATION ET LANCEMENT - RestaurantIHEC WPF
echo ============================================================
echo.

set PROJECT_DIR=c:\Users\Raouf\Documents\ihec\PROJET_RESTAURANT_IHEC
set SOLUTION_FILE=%PROJECT_DIR%\RestaurantIHEC.sln
set OUTPUT_DIR=%PROJECT_DIR%\SourceCode\bin\Debug
set EXE_FILE=%OUTPUT_DIR%\RestaurantIHEC.exe

cd /d %PROJECT_DIR%

echo [1/4] Recherche de MSBuild...

set MSBUILD=

if exist "C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe" (
    for /f "usebackq tokens=*" %%A in (`"C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe 2^>nul`) do (
        set "MSBUILD=%%A"
    )
)

if "!MSBUILD!"=="" (
    for /d %%D in ("C:\Program Files\Microsoft Visual Studio\20*") do (
        for /d %%V in ("%%D\*") do (
            if exist "%%V\MSBuild\Current\Bin\MSBuild.exe" (
                set "MSBUILD=%%V\MSBuild\Current\Bin\MSBuild.exe"
            )
        )
    )
)

if "!MSBUILD!"=="" (
    echo [ERREUR] MSBuild introuvable
    echo.
    echo [Solution] Installer Visual Studio Community 2019 ou 2022
    echo depuis: https://www.visualstudio.com/downloads/
    echo.
    pause
    exit /b 1
)

echo [OK] MSBuild: !MSBUILD!
echo.

echo [2/4] Verif solution...
if not exist "%SOLUTION_FILE%" (
    echo [ERREUR] Solution introuvable
    pause
    exit /b 1
)
echo [OK] Solution: %SOLUTION_FILE%
echo.

echo [3/4] Compilation...
echo.
"%MSBUILD%" "%SOLUTION_FILE%" /p:Configuration=Debug /p:Platform="Any CPU"

if errorlevel 1 (
    echo.
    echo [ERREUR] Compilation echouee
    pause
    exit /b 1
)

echo.
echo [OK] Compilation reussie!
echo.

echo [4/4] Lancement de l'application...

if not exist "%EXE_FILE%" (
    echo [ERREUR] Executable non trouve: %EXE_FILE%
    pause
    exit /b 1
)

echo [OK] Demarrage: %EXE_FILE%
echo.
start "" "%EXE_FILE%"

echo.
echo Application lancee!
pause
