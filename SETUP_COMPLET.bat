@REM Setup complet - Creation BD + Compilation + Lancement
@REM Restaurant IHEC WPF Application
@REM Date: 18 Avril 2026

@echo off
setlocal enabledelayedexpansion

REM Couleurs et styles
set GREEN=[42m
set RED=[41m
set YELLOW=[43m
set RESET=[0m

echo.
echo ================================================================================
echo       RESTAURANT IHEC - Setup Complet
echo       Creation Base de Donnees + Compilation + Lancement
echo ================================================================================
echo.

REM ==============================================================================
REM ETAPE 1: Creer la base de donnees
REM ==============================================================================

echo [ETAPE 1] Creation de la base de donnees...
echo.

REM Creer un script SQL temporaire pour creer la BD
set "SQLSCRIPT=%TEMP%\create_db.sql"

(
echo USE master;
echo IF EXISTS ^(SELECT 1 FROM sys.databases WHERE name = 'DB_RestaurantIHEC'^)
echo BEGIN
echo     DROP DATABASE DB_RestaurantIHEC;
echo END
echo GO
echo CREATE DATABASE DB_RestaurantIHEC;
echo GO
) > "%SQLSCRIPT%"

REM Executer le script avec sqlcmd
sqlcmd -S (local)\SQLEXPRESS -i "%SQLSCRIPT%" -v ON

if errorlevel 1 (
    echo.
    echo ERREUR: Impossible de creer la BD!
    echo.
    echo Verifications:
    echo   1. Assurez-vous que SQL Server est demarrer
    echo   2. Ouvrir services.msc et verifier "SQL Server (SQLEXPRESS)"
    echo   3. Relancer ce script
    echo.
    pause
    del "%SQLSCRIPT%"
    exit /b 1
)

echo OK Base de donnees creee
echo.

REM ==============================================================================
REM ETAPE 2: Executer les scripts SQL principaux
REM ==============================================================================

echo [ETAPE 2] Execution des scripts SQL...
echo.

set DBDIR=%~dp0Database

for %%F in (
    "%DBDIR%\01_CreateDatabase.sql"
    "%DBDIR%\02_StoredProcedures.sql"
    "%DBDIR%\03_Triggers.sql"
    "%DBDIR%\04_InsertData.sql"
) do (
    if exist "%%F" (
        echo Execution: %%~nxF
        sqlcmd -S (local)\SQLEXPRESS -d DB_RestaurantIHEC -i "%%F" -v ON
        if errorlevel 1 (
            echo ERREUR lors de l'execution de %%~nxF
        ) else (
            echo OK %%~nxF execute
        )
        echo.
    ) else (
        echo ATTENTION: Script non trouve %%~nxF
    )
)

echo OK Tous les scripts executes
echo.

REM ==============================================================================
REM ETAPE 3: Configurer App.config
REM ==============================================================================

echo [ETAPE 3] Configuration de App.config...
echo.

set "APPCONFIG=%~dp0SourceCode\App.config"

REM Modifier la chaîne de connexion
powershell -NoProfile -Command ^
    "$content = Get-Content '%APPCONFIG%' -Raw; " ^ &
    "$newConnString = 'Server=.\SQLEXPRESS; Database=DB_RestaurantIHEC; Integrated Security=true;'; " ^ &
    "$pattern = 'connectionString=\"[^\"]*\"'; " ^ &
    "$replacement = ('connectionString=\"' + $newConnString + '\"'); " ^ &
    "$newContent = $content -replace $pattern, $replacement; " ^ &
    "Set-Content -Path '%APPCONFIG%' -Value $newContent -Encoding UTF8"

echo OK App.config configure
echo.

REM ==============================================================================
REM ETAPE 4: Compiler le projet
REM ==============================================================================

echo [ETAPE 4] Compilation du projet...
echo.

REM Chercher MSBuild
set MSBUILD_PATH=

if exist "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set "MSBUILD_PATH=C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
    echo OK MSBuild trouve (VS 2022 Community)
) else if exist "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set "MSBUILD_PATH=C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
    echo OK MSBuild trouve (VS 2019 Community)
) else (
    echo.
    echo ERREUR: Visual Studio n'est pas trouve!
    echo.
    echo Solution:
    echo   1. Installer Visual Studio 2022 Community
    echo   2. Selectionner "Desktop development with C++"
    echo   3. Relancer ce script
    echo.
    pause
    exit /b 1
)

echo.
echo Nettoyage des versions precedentes...
if exist "%~dp0SourceCode\bin" rmdir /s /q "%~dp0SourceCode\bin" >nul 2>&1
if exist "%~dp0SourceCode\obj" rmdir /s /q "%~dp0SourceCode\obj" >nul 2>&1

echo Compilation en cours...
call "!MSBUILD_PATH!" "%~dp0RestaurantIHEC.sln" /p:Configuration=Debug /verbosity:minimal

if errorlevel 1 (
    echo.
    echo ERREUR: La compilation a echouee!
    echo.
    pause
    exit /b 1
)

echo OK Compilation reussie!
echo.

REM ==============================================================================
REM ETAPE 5: Lancer l'application
REM ==============================================================================

echo [ETAPE 5] Lancement de l'application...
echo.

set "EXE_PATH=%~dp0SourceCode\bin\Debug\RestaurantIHEC.exe"

if not exist "!EXE_PATH!" (
    echo ERREUR: Executable non trouve!
    echo Attendu: !EXE_PATH!
    pause
    exit /b 1
)

echo Lancement: !EXE_PATH!
start "" "!EXE_PATH!"

echo.
echo ================================================================================
echo       SUCCES!
echo ================================================================================
echo.
echo Identifiants de test:
echo   Admin:      admin@ihec.tn / Admin@123!
echo   Etudiant:    salim.chammari@ihec.tn / Etudiant@123!
echo   Personnel:   khalil.farah@ihec.tn / Personnel@123!
echo.
echo Serveur SQL utilise: .\SQLEXPRESS
echo.
echo ================================================================================

REM Nettoyage
del "%SQLSCRIPT%" >nul 2>&1

endlocal
pause
