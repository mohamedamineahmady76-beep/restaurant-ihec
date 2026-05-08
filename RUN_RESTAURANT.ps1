# Script de lancement pour le projet Restaurant IHEC

$MSBuildPath = "C:\Program Files\Microsoft SQL Server Management Studio 22\Release\MSBuild\Current\Bin\MSBuild.exe"
$ProjectPath = "SourceCode\RestaurantIHEC.WPF.csproj"
$ExePath = "SourceCode\bin\Any CPU\Debug\net8.0-windows\RestaurantIHEC.exe"

Write-Host "===================================================" -ForegroundColor Cyan
Write-Host "  GESTION RESTAURANT IHEC - LANCEMENT RAPIDE (PS)  " -ForegroundColor Cyan
Write-Host "===================================================" -ForegroundColor Cyan
Write-Host ""

if (-not (Test-Path $MSBuildPath)) {
    Write-Host "[ERREUR] MSBuild non trouvé à l'emplacement prévu." -ForegroundColor Red
    return
}

Write-Host "[1/2] Compilation en cours..." -ForegroundColor Yellow
& $MSBuildPath $ProjectPath /t:Build /p:Configuration=Debug /p:Platform="Any CPU" /nologo /verbosity:minimal

if ($LASTEXITCODE -ne 0) {
    Write-Host "[ERREUR] La compilation a échoué." -ForegroundColor Red
    return
}

Write-Host ""
Write-Host "[2/2] Lancement de l'application..." -ForegroundColor Green
Start-Process -FilePath $ExePath

Write-Host ""
Write-Host "Application lancée avec succès !" -ForegroundColor Green
Write-Host ""
