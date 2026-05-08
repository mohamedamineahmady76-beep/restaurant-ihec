# 🍽️ Restaurant IHEC - Application de Gestion

Système complet de gestion pour le restaurant de l'IHEC permettant de gérer les utilisateurs, les menus hebdomadaires et les réservations de repas.

## 📋 Vue d'ensemble

### Fonctionnalités principales

- ✅ **Authentification** - Connexion sécurisée avec hachage de mots de passe
- ✅ **Gestion Utilisateurs** - Admin, Personnel, Étudiants
- ✅ **Gestion Menus** - Création et modification de menus hebdomadaires
- ✅ **Réservations** - Réservation de repas avec contraintes métier
- ✅ **Statistiques** - Rapports sur les réservations et menus
- ✅ **Logs & Audit** - Traçabilité complète des opérations

### Acteurs du Système
dotnet run --project SourceCode\RestaurantIHEC.WPF.csproj
**Administrateur**

- Gestion complète des utilisateurs (CRUD)
- Gestion du personnel
- Création et modification des menus
- Consultation des statistiques

**Personnel**

- Consultation de la liste des réservations
- Affichage des menus

**Étudiant**

- Consultation des menus disponibles
- Réservation de repas (1 par jour max)
- Annulation de réservations
- Historique des réservations

---

## 🛠️ Stack Technique

| Composant           | Technologie                    |
| ------------------- | ------------------------------ |
| **Langage**         | C# .NET Framework 4.7.2        |
| **Base de Données** | Microsoft SQL Server 2019+     |
| **Interface**       | Windows Forms ou WPF           |
| **Sécurité**        | SHA256 Password Hashing        |
| **Logs**            | Fichier texte + Event Log      |
| **Architecture**    | Couches (DAL, BLL, UI, Models) |

---

## 📁 Structure du Projet

```
SourceCode/
├── App.config                 # Configuration générale
├── Models/                    # Entités métier (POCO)
│   ├── Utilisateur.cs
│   ├── Personnel.cs
│   ├── Menu.cs
│   └── Reservation.cs
├── DAL/                       # Data Access Layer (Repositories)
│   ├── DataAccessBase.cs      # Classe de base
│   ├── UtilisateurRepository.cs
│   ├── MenuRepository.cs
│   └── ReservationRepository.cs
├── BLL/                       # Business Logic Layer (Services)
│   ├── AuthenticationService.cs
│   ├── UtilisateurService.cs
│   ├── MenuService.cs
│   └── ReservationService.cs
├── UI/                        # User Interface (Forms)
│   ├── LoginForm.cs
│   ├── DashboardAdmin.cs
│   ├── DashboardEtudiant.cs
│   └── FormsCRUD/
└── Utils/                     # Utilitaires
    └── Helpers.cs             # Sécurité, Configuration, Logs
```

---

## 🗄️ Base de Données

### Tables Principales

- **Utilisateur** - Authentification et gestion des rôles
- **Personnel** - Informations du personnel
- **Menu** - Menus journaliers
- **Reservation** - Réservations des étudiants

### Tables Audit

- **Log_Operations** - Traçabilité de toutes les opérations
- **Log_Connexions** - Historique des connexions

### Procédures Stockées

Environ 15 procédures pour :

- Création/modification d'utilisateurs
- Authentification sécurisée
- Gestion des réservations
- Génération de statistiques

### Triggers

11 triggers pour :

- Décrémentation automatique des places
- Libération des places lors d'annulation
- Mise à jour des timestamps
- Logging des suppressions (soft delete)
- Validation des opérations

---

## 🚀 Installation et Configuration

### Prérequis

- SQL Server 2019 ou supérieur
- .NET Framework 4.7.2
- Visual Studio 2019+

### Étapes d'Installation

#### 1. Créer la Base de Données

```bash
# Exécuter les scripts SQL dans l'ordre
Database/01_CreateDatabase.sql
Database/02_StoredProcedures.sql
Database/03_Triggers.sql
Database/04_InsertData.sql
```

#### 2. Configurer la Connexion

Modifier `App.config` :

```xml
<connectionStrings>
    <add name="DB_RestaurantIHEC"
         connectionString="Server=YOUR_SERVER;Database=DB_RestaurantIHEC;User Id=sa;Password=YOUR_PASSWORD;" />
</connectionStrings>
```

#### 3. Compiler le Projet C#

```bash
# Ouvrir Visual Studio
# Build → Rebuild Solution
```

#### 4. Exécuter l'Application

```bash
# Appuyer sur F5 ou Debug → Start Debugging
```

---

## 🔐 Compte de Test par Défaut

| Rôle      | Email                     | Mot de passe           |
| --------- | ------------------------- | ---------------------- |
| Admin     | admin@ihec.edu.tn         | Admin@123!Hashed\*     |
| Personnel | m.benaissa@ihec.edu.tn    | Personnel@123!Hashed\* |
| Étudiant  | raouf.haouari@ihec.edu.tn | Etudiant@123!Hashed\*  |

\*Les mots de passe dans la BD sont en SHA256. Pour le login, utiliser les mots de passe avant hachage.

---

## 📌 Contraintes Métier Implémentées

✅ **Une seule réservation par jour par étudiant**

- Contrainte UNIQUE (UtilisateurId, MenuId)
- Vérification dans la procédure SP_Reservation_Creer

✅ **Nombre de places limité**

- Vérification avant création de réservation
- Décrémentation automatique via trigger
- Libération automatique en cas d'annulation

✅ **Validation des rôles**

- Seuls les Admin peuvent créer des utilisateurs
- Seuls les Étudiants peuvent réserver
- Trigger empêche les insertions directes de réservations

✅ **Soft Delete obligatoire**

- Aucune suppression physique
- Les données conservent l'historique
- Colonne EstActif pour la logique soft delete

✅ **Hachage des mots de passe**

- SHA256 en base de données
- Validation força lors de l'authentification
- Mots de passe jamais en clair

---

## 🔄 Flux Principal d'Utilisation

### Authentification

```
1. Lancer l'application
2. Entrer email + mot de passe
3. AuthenticationService.Login() vérifie les identifiants
4. Redirection vers le dashboard approprié au rôle
```

### Réservation (Étudiant)

```
1. Consulter les menus disponibles
2. Sélectionner un menu
3. Cliquer sur "Réserver"
4. ReservationService vérifie :
   - Menu actif
   - Places disponibles
   - Une réserve max/jour
5. Création atomique de la réservation
6. Décrémentation automatique des places
```

### Gestion Menu (Admin)

```
1. Accès à la section "Menus"
2. Créer/Modifier/Supprimer des menus
3. MenuService valide les données
4. Trigger met à jour les timestamps
5. Log enregistré automatiquement
```

---

## 📊 Scripts Utiles pour Admin

### Voir la charge du restaurant (%)

```sql
EXEC SP_Stats_ReservationsParJour
```

### Top plats populaires

```sql
EXEC SP_Stats_PlatsPopulaires @NombreTop = 10
```

### Réservations du jour

```sql
SELECT u.Prenom + ' ' + u.Nom AS Etudiant,
       m.PlatPrincipal,
       r.DateReservation,
       r.Statut
FROM Reservation r
INNER JOIN Utilisateur u ON r.UtilisateurId = u.Id
INNER JOIN Menu m ON r.MenuId = m.Id
WHERE CAST(m.DateMenu AS DATE) = CAST(GETDATE() AS DATE)
  AND r.Statut = 'Confirmee'
ORDER BY r.DateReservation
```

---

## 🐛 Dépannage

### Erreur : "Cannot open database 'DB_RestaurantIHEC'"

- Vérifier que les scripts SQL ont été exécutés complètement
- Vérifier la chaîne de connexion dans App.config
- Tester la connexion avec SQL Server Management Studio

### Erreur : "Email déjà utilisé"

- L'email existe déjà dans la base
- Les données de test incluent des utilisateurs pré-insérés
- Utiliser un email différent

### Erreur : "Vous avez déjà une réservation pour cette date"

- L'étudiant a déjà réservé pour ce jour
- Doit annuler la première réservation

### Erreur de Session

- Vérifier que l'utilisateur ne s'est pas déconnecté
- Rafraîchir la page ou se reconnecter

---

## 📚 Documentation Complète

- [Phase 1 - Analyse et Conception](../Documentation/PHASE1_ANALYSE_CONCEPTION.md)
- [Database - Scripts SQL](../Database/README.md)
- [Maquettes UI](../Maquettes/)

---

## 👨‍💻 Guide du Développeur

### Ajouter une nouvelle fonctionnalité

1. **Créer le modèle** (`Models/`)

   ```csharp
   public class MaClasse { ... }
   ```

2. **Créer le repository** (`DAL/`)

   ```csharp
   public class MaClasseRepository : DataAccessBase { ... }
   ```

3. **Créer le service** (`BLL/`)

   ```csharp
   public class MaClasseService { ... }
   ```

4. **Créer la vue** (`UI/`)

   ```csharp
   public partial class MaForm : Form { ... }
   ```

5. **Tester** et valider les contraintes métier

### Bonnes Pratiques

- ✅ Utiliser toujours les Services, jamais accéder directement au DAL
- ✅ Enregistrer les opérations critiques via `LoggerHelper.Log()`
- ✅ Valider les données en entrée et en sortie
- ✅ Utiliser les transactions pour les opérations complexes
- ✅ Commentez votre code
- ✅ Testez avec les données de test

---

## 🎨 Fonctionnalités Bonus Implémentées

1. **Système de Logging** - Traçabilité complète de toutes les opérations
2. **Audit complet** - Qui a fait quoi et quand
3. **Soft Delete** - Conservation de l'historique
4. **Statistiques** - Procédures pour les rapports
5. **Validation robuste** - Format email, force de mot de passe

---

## 📞 Support et Contact

Pour plus d'informations :

- Consultez la documentation dans `Documentation/`
- Contactez l'équipe de développement
- Vérifiez les logs dans `Logs/` pour les erreurs

---

**Version :** 1.0.0  
**Date :** 17/04/2026  
**Auteur :** Agent IA  
**Statut :** Production Ready
