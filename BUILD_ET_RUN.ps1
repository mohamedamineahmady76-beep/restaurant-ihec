# ================================================================================
# SCRIPT DE COMPILATION ET EXÉCUTION (PowerShell)
# Restaurant IHEC WPF Application
# Version: 2.0 | Date: 18 Avril 2026
# ================================================================================

# Configuration
$ErrorActionPreference = "Stop"
$WarningPreference = "SilentlyContinue"

# Couleurs
$Green = "Green"
$Red = "Red"
$Yellow = "Yellow"
$Cyan = "Cyan"

# ================================================================================
# FONCTION: Afficher un titre
# ================================================================================
function Write-Title($message) {
    Write-Host ""
    Write-Host "================================================================================" -ForegroundColor $Cyan
    Write-Host "🍽️  $message" -ForegroundColor $Cyan
    Write-Host "================================================================================" -ForegroundColor $Cyan
    Write-Host ""
}

# ================================================================================
# FONCTION: Afficher un succès
# ================================================================================
function Write-Success($message) {
    Write-Host "✅ $message" -ForegroundColor $Green
}

# ================================================================================
# FONCTION: Afficher une erreur
# ================================================================================
function Write-Error-Custom($message) {
    Write-Host "❌ $message" -ForegroundColor $Red
}

# ================================================================================
# FONCTION: Afficher une étape
# ================================================================================
function Write-Step($step, $message) {
    Write-Host "[ÉTAPE $step/4] $message" -ForegroundColor $Yellow
}

#==================================================================================
# DÉBUT DU SCRIPT
# ================================================================================

Write-Title "RESTAURANT IHEC - Compilation et Exécution"

try {
    # ================================================================================
    # ÉTAPE 1: VÉRIFIER LES OUTILS REQUIS
    # ================================================================================
    
    Write-Step 1 "Vérification des outils..."
    Write-Host ""
    
    # Chercher MSBuild
    Write-Host "Recherche de MSBuild..." -ForegroundColor $Cyan
    
    $msbuildPath = $null
    $possiblePaths = @(
        "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files (x86)\Microsoft Visual Studio\2017\Community\MSBuild\15.0\Bin\MSBuild.exe"
    )
    
    foreach ($path in $possiblePaths) {
        if (Test-Path $path) {
            $msbuildPath = $path
            Write-Success "MSBuild trouvé: $path"
            break
        }
    }
    
    if (-not $msbuildPath) {
        Write-Host ""
        Write-Error-Custom "ERREUR: Visual Studio n'est pas trouvé!"
        Write-Host ""
        Write-Host "Solution:" -ForegroundColor $Yellow
        Write-Host "  1. Installer Visual Studio 2022 Community depuis:"
        Write-Host "     https://visualstudio.microsoft.com/downloads/" -ForegroundColor $Cyan
        Write-Host "  2. Sélectionner 'Desktop development with C++'"
        Write-Host "  3. Installer '.NET Framework 4.7.2 SDK'"
        Write-Host "  4. Relancer ce script"
        Write-Host ""
        Read-Host "Appuyer sur Entrée pour quitter"
        exit 1
    }
    
    # Vérifier le fichier solution
    if (-not (Test-Path "RestaurantIHEC.sln")) {
        Write-Host ""
        Write-Error-Custom "ERREUR: RestaurantIHEC.sln non trouvé!"
        Write-Host "Position attendue: $(Get-Location)\RestaurantIHEC.sln"
        Write-Host ""
        Read-Host "Appuyer sur Entrée pour quitter"
        exit 1
    }
    Write-Success "Fichier solution trouvé"
    
    # Vérifier le fichier projet
    if (-not (Test-Path "SourceCode\RestaurantIHEC.WPF.csproj")) {
        Write-Host ""
        Write-Error-Custom "ERREUR: RestaurantIHEC.WPF.csproj non trouvé!"
        Write-Host "Position attendue: $(Get-Location)\SourceCode\RestaurantIHEC.WPF.csproj"
        Write-Host ""
        Read-Host "Appuyer sur Entrée pour quitter"
        exit 1
    }
    Write-Success "Fichier projet trouvé"
    
    # Vérifier App.config
    if (-not (Test-Path "SourceCode\App.config")) {
        Write-Host ""
        Write-Error-Custom "ERREUR: App.config non trouvé!"
        Write-Host "Position attendue: $(Get-Location)\SourceCode\App.config"
        Write-Host ""
        Read-Host "Appuyer sur Entrée pour quitter"
        exit 1
    }
    Write-Success "Fichier App.config trouvé"
    
    Write-Host ""
    
    # ================================================================================
    # ÉTAPE 2: NETTOYER LES BUILDS PRÉCÉDENTS
    # ================================================================================
    
    Write-Step 2 "Nettoyage des versions précédentes..."
    Write-Host ""
    
    if (Test-Path "SourceCode\bin") {
        Write-Host "Suppression du dossier bin..." -ForegroundColor $Cyan
        Remove-Item -Path "SourceCode\bin" -Recurse -Force
        Write-Success "Dossier bin supprimé"
    }
    
    if (Test-Path "SourceCode\obj") {
        Write-Host "Suppression du dossier obj..." -ForegroundColor $Cyan
        Remove-Item -Path "SourceCode\obj" -Recurse -Force
        Write-Success "Dossier obj supprimé"
    }
    
    Write-Host ""
    
    # ================================================================================
    # ÉTAPE 3: COMPILER LE PROJET
    # ================================================================================
    
    Write-Step 3 "Compilation du projet..."
    Write-Host "( Cela peut prendre 30-60 secondes )"
    Write-Host ""
    
    $buildOutput = & $msbuildPath RestaurantIHEC.sln /p:Configuration=Debug /verbosity:minimal 2>&1
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host ""
        Write-Error-Custom "ERREUR: La compilation a échoué!"
        Write-Host ""
        Write-Host "Message d'erreur:" -ForegroundColor $Yellow
        Write-Host $buildOutput
        Write-Host ""
        Write-Host "Vérifications à faire:" -ForegroundColor $Yellow
        Write-Host "  1. Assurez-vous que tous les fichiers .cs et .xaml existent"
        Write-Host "  2. Vérifier App.config pour les erreurs de syntax"
        Write-Host "  3. Vérifier que .NET Framework 4.7.2 est installé"
        Write-Host "  4. Exécuter 'Build → Clean Solution' dans Visual Studio"
        Write-Host "  5. Redémarrer Visual Studio"
        Write-Host ""
        Read-Host "Appuyer sur Entrée pour quitter"
        exit 1
    }
    
    Write-Host $buildOutput
    Write-Host ""
    Write-Success "Compilation réussie!"
    Write-Host ""
    
    # ================================================================================
    # ÉTAPE 4: EXÉCUTER L'APPLICATION
    # ================================================================================
    
    Write-Step 4 "Lancement de l'application..."
    Write-Host ""
    
    $exePath = "SourceCode\bin\Debug\RestaurantIHEC.exe"
    
    if (-not (Test-Path $exePath)) {
        Write-Host ""
        Write-Error-Custom "ERREUR: Exécutable non trouvé!"
        Write-Host "Attendu: $(Get-Location)\$exePath"
        Write-Host ""
        Read-Host "Appuyer sur Entrée pour quitter"
        exit 1
    }
    
    Write-Success "Exécutable trouvé"
    Write-Host ""
    Write-Host "Lancement: $exePath" -ForegroundColor $Cyan
    Write-Host ""
    
    Start-Process -FilePath $exePath
    
    Write-Host ""
    Write-Success "Application lancée!"
    Write-Host ""
    Write-Host "Identifiants de test:" -ForegroundColor $Yellow
    Write-Host "  Admin:    admin@ihec.tn / Admin@123!"
    Write-Host "  Étudiant: salim.chammari@ihec.tn / Etudiant@123!"
    Write-Host ""
    Write-Host "================================================================================" -ForegroundColor $Cyan
    Write-Host "À bientôt! 🍽️" -ForegroundColor $Cyan
    Write-Host "================================================================================" -ForegroundColor $Cyan
    Write-Host ""
    
}
catch {
    Write-Host ""
    Write-Error-Custom "ERREUR NON GÉRÉE: $_"
    Write-Host ""
    Read-Host "Appuyer sur Entrée pour quitter"
    exit 1
}
