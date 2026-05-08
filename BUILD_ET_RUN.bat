@echo off
REM ================================================================================
REM    SCRIPT DE COMPILATION ET EXÉCUTION - Restaurant IHEC WPF
REM    Version: 2.0 | Date: 18 Avril 2026
REM ================================================================================

setlocal enabledelayedexpansion

REM Couleurs
set "GREEN=[42m"
set "RED=[41m"
set "YELLOW=[43m"
set "RESET=[0m"

echo.
echo ================================================================================
echo    🍽️  RESTAURANT IHEC - Compilation et Exécution
echo ================================================================================
echo.

REM ================================================================================
REM 1. VÉRIFIER LES OUTILS REQUIS
REM ================================================================================

echo [ÉTAPE 1/4] Vérification des outils...
echo.

REM Vérifier MSBuild
set "MSBUILD_PATH="
if exist "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set "MSBUILD_PATH=C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
    echo ✅ MSBuild trouvé (VS 2022 Community)
) else if exist "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set "MSBUILD_PATH=C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
    echo ✅ MSBuild trouvé (VS 2019 Community)
) else (
    echo.
    echo ❌ ERREUR: Visual Studio n'est pas trouvé!
    echo.
    echo Solution:
    echo   1. Installer Visual Studio 2022 Community depuis:
    echo      https://visualstudio.microsoft.com/downloads/
    echo   2. Sélectionner "Desktop development with C++"
    echo   3. Installer ".NET Framework 4.7.2 SDK"
    echo   4. Relancer ce script
    echo.
    pause
    exit /b 1
)

REM Vérifier le projet solution
if not exist "RestaurantIHEC.sln" (
    echo.
    echo ❌ ERREUR: RestaurantIHEC.sln non trouvé!
    echo Position correcte: %CD%\RestaurantIHEC.sln
    echo.
    pause
    exit /b 1
)
echo ✅ Fichier solution trouvé

if not exist "SourceCode\RestaurantIHEC.WPF.csproj" (
    echo.
    echo ❌ ERREUR: RestaurantIHEC.WPF.csproj non trouvé!
    echo Position correcte: %CD%\SourceCode\RestaurantIHEC.WPF.csproj
    echo.
    pause
    exit /b 1
)
echo ✅ Fichier projet trouvé

REM Vérifier App.config
if not exist "SourceCode\App.config" (
    echo.
    echo ❌ ERREUR: App.config non trouvé!
    echo Position correcte: %CD%\SourceCode\App.config
    echo.
    pause
    exit /b 1
)
echo ✅ Fichier App.config trouvé

echo.

REM ================================================================================
REM 2. NETTOYER LES BUILDS PRÉCÉDENTS
REM ================================================================================

echo [ÉTAPE 2/4] Nettoyage des versions précédentes...
echo.

if exist "SourceCode\bin" (
    echo Suppression du dossier bin...
    rmdir /s /q "SourceCode\bin" >nul 2>&1
    echo ✅ Dossier bin supprimé
)

if exist "SourceCode\obj" (
    echo Suppression du dossier obj...
    rmdir /s /q "SourceCode\obj" >nul 2>&1
    echo ✅ Dossier obj supprimé
)

echo.

REM ================================================================================
REM 3. COMPILER LE PROJET
REM ================================================================================

echo [ÉTAPE 3/4] Compilation du projet...
echo ( Cela peut prendre 30-60 secondes )
echo.

call "!MSBUILD_PATH!" RestaurantIHEC.sln /p:Configuration=Debug /verbosity:minimal

if errorlevel 1 (
    echo.
    echo ❌ ERREUR: La compilation a échoué!
    echo.
    echo Vérifications à faire:
    echo   1. Assurez-vous que tous les fichiers .cs et .xaml existent
    echo   2. Vérifier App.config pour les erreurs de syntax
    echo   3. Vérifier que .NET Framework 4.7.2 est installé
    echo   4. Exécuter "Build → Clean Solution" dans Visual Studio
    echo   5. Redémarrer Visual Studio
    echo.
    pause
    exit /b 1
)

echo.
echo ✅ Compilation réussie!
echo.

REM ================================================================================
REM 4. EXÉCUTER L'APPLICATION
REM ================================================================================

echo [ÉTAPE 4/4] Lancement de l'application...
echo.

set "EXE_PATH=SourceCode\bin\Debug\RestaurantIHEC.exe"

if not exist "!EXE_PATH!" (
    echo.
    echo ❌ ERREUR: Exécutable non trouvé!
    echo Attendu: %CD%\!EXE_PATH!
    echo.
    pause
    exit /b 1
)

echo ✅ Exécutable trouvé
echo.
echo Lancement: !EXE_PATH!
echo.

start "" "!EXE_PATH!"

echo.
echo ✅ Application lancée!
echo.
echo Identifiants de test:
echo   Admin:    admin@ihec.tn / Admin@123!
echo   Étudiant: salim.chammari@ihec.tn / Etudiant@123!
echo.
echo ================================================================================
echo    À bientôt! 🍽️
echo ================================================================================
echo.

pause

endlocal
