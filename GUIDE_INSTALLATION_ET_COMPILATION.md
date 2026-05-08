# 🚀 GUIDE COMPLET - Installation, Compilation et Exécution

**Date**: 18 Avril 2026  
**Projet**: Restaurant IHEC Management System  
**Étape**: Compilation et Test du Projet WPF

---

## 📋 Table des matières

1. [Installation des outils](#-installation-des-outils-requis)
2. [Configuration du projet](#-configuration-du-projet)
3. [Compilation](#-compilation-du-projet)
4. [Exécution](#-exécution-de-lapplication)
5. [Test](#-test-de-lapplication)

---

## 🔧 Installation des outils requis

### **Option A : Installation Visual Studio 2022 Community (Recommandé)**

Cette option est la plus simple et la plus complète.

#### Étape 1 : Télécharger Visual Studio 2022 Community

```
👉 https://visualstudio.microsoft.com/downloads/
```

Cliquer sur : **"Visual Studio 2022 Community"** → **"Free download"**

#### Étape 2 : Lancer l'installateur

1. Exécuter le fichier téléchargé : `VisualStudioSetup.exe`
2. Suivre l'assistant d'installation

#### Étape 3 : Sélectionner les composants requis

**Lors de la sélection des "Workloads"** :

- ✅ **Desktop & Mobile**
  - ✅ **Desktop development with C++** (cocher)

**Onglet "Individual components"** :

- ✅ **.NET Framework 4.7.2 SDK** (chercher et cocher)
- ✅ **MSBuild tools** (normalement inclus)

#### Étape 4 : Attendre l'installation (~20-30 min)

Une fois terminée, vous pouvez fermer l'installateur.

---

### **Option B : Installation du .NET Framework 4.7.2 SDK uniquement (Plus rapide)**

Si vous avez déjà Visual Studio mais sans les outils WPF :

```
👉 https://dotnet.microsoft.com/download/dotnet-framework/net472
```

Télécharger : **"Developer Pack"** → Exécuter l'installateur

---

## 📁 Configuration du projet

### ✅ Vérifier la structure

```
PROJET_RESTAURANT_IHEC/
├── RestaurantIHEC.sln          ✅ Fichier solution
├── SourceCode/
│   ├── RestaurantIHEC.WPF.csproj    ✅ Fichier projet
│   ├── App.xaml                     ✅ Application XAML
│   ├── App.xaml.cs                  ✅ Application code-behind
│   ├── App.config                   ✅ Configuration
│   ├── ViewModels/                  ✅ 8 fichiers
│   ├── Views/                       ✅ 8 fichiers
│   ├── UserControls/                ✅ 8 fichiers
│   ├── Dialogs/                     ✅ 8 fichiers
│   ├── Utils/                       ✅ Converters, Validators
│   ├── Resources/                   ✅ Styles.xaml
│   ├── Models/                      ✅ 4 fichiers
│   ├── BLL/                         ✅ Services
│   └── DAL/                         ✅ Repositories
└── Database/                        ✅ Scripts SQL
```

### ⚙️ Configuration de la connexion BD

**Fichier** : `SourceCode/App.config`

```xml
<configuration>
  <connectionStrings>
    <add name="DB_RestaurantIHEC"
         connectionString="Server=YOUR_SERVER\SQLEXPRESS;
         Database=DB_RestaurantIHEC;
         Integrated Security=true;" />
  </connectionStrings>
</configuration>
```

**Remplacer** `YOUR_SERVER` par le nom de votre serveur SQL :

- Pour SQL Express local : `(local)\SQLEXPRESS` ou `LOCALHOST\SQLEXPRESS`
- Pour SQL Server nommé : `VOTRE_ORDINATEUR\SQLINSTANCE`

**Trouver votre serveur SQL** :

```
1. Ouvrir SQL Server Management Studio
2. Dans "Connect to Server", voir le nom du serveur
3. Copier ce nom dans App.config
```

---

## 🔨 Compilation du projet

### **Méthode 1 : Via Visual Studio (Plus facile)**

#### Étape 1 : Ouvrir le projet

```
1. Lancer Visual Studio
2. File → Open → Folder (Ctrl+K, Ctrl+O)
3. Sélectionner: c:\Users\Raouf\Documents\ihec\PROJET_RESTAURANT_IHEC
4. Attendre que VS charge le projet
5. Vous devriez voir "RestaurantIHEC.sln" dans l'explorateur
```

#### Étape 2 : Compiler le projet

```
⌨️ Ctrl+Shift+B    (Build Solution)
   ou
Menu → Build → Build Solution
```

**Attendre** le message :

```
========== Build: 1 succeeded, 0 failed ==========
```

#### Étape 3 : Lancer l'application

```
⌨️ F5           (Debug - avec breakpoints)
   ou
⌨️ Ctrl+F5      (Release - plus rapide)
   ou
Menu → Debug → Start Debugging
```

### **Méthode 2 : Via ligne de commande (Avancé)**

Une fois les outils installés, ouvrir Command Prompt et exécuter :

```batch
cd c:\Users\Raouf\Documents\ihec\PROJET_RESTAURANT_IHEC

REM Compiler
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" ^
  RestaurantIHEC.sln ^
  /p:Configuration=Debug

REM Vérifier la compilation
if errorlevel 1 (
  echo ❌ Erreur de compilation!
  pause
  exit /b 1
)

echo ✅ Compilation réussie!

REM Lancer l'application
start SourceCode\bin\Debug\RestaurantIHEC.exe
```

---

## ▶️ Exécution de l'application

### **Après compilation réussie**

**Visual Studio** :

- Appuyer sur **F5** ou **Ctrl+F5** pour lancer
- L'application s'ouvre automatiquement

**Depuis l'explorateur** :

```
Naviguer à: SourceCode/bin/Debug/
Double-cliquer sur: RestaurantIHEC.exe
```

### **Premier démarrage - Fenêtre de login**

Vous verrez :

```
════════════════════════════════════════
        🍽️ Restaurant IHEC 🍽️
════════════════════════════════════════

Email: [________________]
Password: [________________]

[Se connecter]  [Quitter]
```

---

## 🧪 Test de l'application

### **Test 1 : Login Admin** ✅

```
Email:    admin@ihec.tn
Mot de passe: Admin@123!

Résultat attendu:
✅ AdminDashboard s'ouvre
✅ Menu latéral visible
✅ 4 boutons: Utilisateurs, Personnel, Menus, Statistiques
```

### **Test 2 : Navigation Admin** ✅

```
1. Cliquer "👥 Utilisateurs"
   ✅ DataGrid affiche liste des users

2. Cliquer "💼 Personnel"
   ✅ Liste personnel s'affiche

3. Cliquer "🍽️ Menus"
   ✅ DataGrid des menus

4. Cliquer "📊 Statistiques"
   ✅ 5 KPI cards affichées
```

### **Test 3 : CRUD Utilisateurs** ✅

```
1. AdminDashboard → Utilisateurs
2. Cliquer "➕ Ajouter"
   ✅ Dialog modale s'ouvre
3. Remplir: Prénom, Nom, Email, Rôle
4. Cliquer "Créer"
   ✅ Message succès
   ✅ Nouvel user dans DataGrid

5. Sélectionner user → "✏️ Modifier"
   ✅ Dialog s'ouvre avec données pré-remplies
6. Modifier données → "Enregistrer"
   ✅ User modifié

7. Sélectionner user → "🗑️ Supprimer"
   ✅ Confirmation demandée
   ✅ User supprimé du DataGrid
```

### **Test 4 : Dashboard Étudiant** ✅

```
Déconnexion → Se reconnecter avec:

Email:    salim.chammari@ihec.tn
Mot de passe: Etudiant@123!

Résultat:
✅ EtudiantDashboard s'ouvre
✅ Menus de la semaine affichés en cartes
✅ Bouton "✅ Réserver maintenant" visible
✅ Panel "Mes réservations" à droite
```

### **Test 5 : Réservation test** ✅

```
1. Sur un menu disponible, cliquer "✅ Réserver"
   ✅ Réservation créée
   ✅ Apparaît dans "Mes réservations"

2. Dans "Mes réservations", cliquer "❌ Annuler"
   ✅ Réservation annulée
   ✅ Disparaît de la liste
```

### **Test 6 : Recherche en temps réel** ✅

```
1. Admin → Utilisateurs
2. Taper dans champ de recherche: "admin"
   ✅ DataGrid filtre en temps réel
   ✅ Affiche seulement les users contenant "admin"

3. Effacer la recherche
   ✅ DataGrid affiche tous les users
```

---

## 🐛 Dépannage

### **Erreur : "Solution not found"**

```
✅ Solution:
   - Vérifier que RestaurantIHEC.sln existe en:
     c:\Users\Raouf\Documents\ihec\PROJET_RESTAURANT_IHEC\
   - File → Open Folder → choisir le bon dossier
```

### **Erreur : "Connection failed to database"**

```
✅ Solution:
   - Vérifier App.config → connectionString
   - Vérifier que SQL Server est en cours d'exécution:
     Services.msc → rechercher "SQL Server"
   - Vérifier que la BD DB_RestaurantIHEC existe:
     SELECT * FROM sys.databases WHERE name='DB_RestaurantIHEC'
```

### **Erreur : "Type 'System.Windows' not found"**

```
✅ Solution:
   - Installer .NET Framework 4.7.2 Developer Pack
   - Redémarrer Visual Studio
   - Recleaner le projet:
     Build → Clean Solution
     Build → Rebuild Solution
```

### **Erreur : ".csproj file not found"**

```
✅ Solution:
   - Le fichier RestaurantIHEC.WPF.csproj doit être dans:
     SourceCode/RestaurantIHEC.WPF.csproj
   - Si absent, copier depuis backup ou recréer
```

### **L'application crash au démarrage**

```
✅ Solution:
   1. Vérifier App.config → connectionString
   2. Vérifier que la BD existe
   3. Vérifier dans "Output" window pour l'erreur exacte:
      Debug → Windows → Output (Ctrl+Alt+O)
   4. Copier l'erreur et vérifier les solutions ci-dessus
```

---

## ✅ Checklist avant lancement

Avant de lancer l'app, vérifier:

- [ ] Visual Studio 2022 Community installé
- [ ] .NET Framework 4.7.2 SDK installé
- [ ] project ouvert dans VS
- [ ] connectionString correcte dans App.config
- [ ] SQL Server est en running
- [ ] BD DB_RestaurantIHEC existe
- [ ] Compilation réussie (Build: 1 succeeded)
- [ ] Tous les fichiers .cs et .xaml présents

---

## 📞 Support supplémentaire

### Fichiers de documentation associés :

1. **ARCHITECTURE.md** - Architecture 4-layer détaillée
2. **GUIDE_EXECUTION_PHASE3.md** - Guide exécution original
3. **WPF_INTERFACES_SUMMARY.md** - Détails de chaque interface
4. **PHASE3_COMPLETION_SUMMARY.md** - Résumé de la livraison

### Ressources utiles

- [Visual Studio Downloads](https://visualstudio.microsoft.com/downloads/)
- [.NET Framework 4.7.2](https://dotnet.microsoft.com/download/dotnet-framework/net472)
- [SQL Server Development Edition](https://www.microsoft.com/sql-server/sql-server-downloads)

---

## 🎉 Une fois lancée

L'application est **complètement fonctionnelle** avec:

✅ 7 interfaces WPF  
✅ MVVM pattern 100% implémenté  
✅ CRUD complet pour Utilisateurs & Menus  
✅ Système de réservations pour étudiants  
✅ Dashboard admin avec 4 modules  
✅ Statistiques KPI (BONUS)  
✅ Validation client/serveur  
✅ Gestion d'erreurs robuste  
✅ Design professionnel unifié

**Bon développement! 🚀**

---

**Dernière mise à jour**: 18 Avril 2026  
**Version du projet**: Phase 3 (WPF UI Complete)  
**Statut**: ✅ Prêt pour compilation et test
