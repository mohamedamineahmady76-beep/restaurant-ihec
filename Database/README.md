# 🗄️ Phase 2 : Scripts SQL - Restaurant IHEC

## 📁 Structure des Fichiers

```
Database/
├── 01_CreateDatabase.sql      # Création de la base et des tables
├── 02_StoredProcedures.sql   # Procédures stockées
├── 03_Triggers.sql            # Triggers automatisés
├── 04_InsertData.sql          # Données de test
└── README.md                  # Ce fichier
```

---

## 🚀 Guide d'Exécution

### Prérequis

- SQL Server 2019 ou supérieur
- SQL Server Management Studio (SSMS)
- Permission création de base de données

### Étapes d'Installation

#### 1️⃣ **Créer la Base de Données**

```sql
-- Ouvrir SQL Server Management Studio
-- Se connecter au serveur SQL
-- Ouvrir le fichier "01_CreateDatabase.sql"
-- Exécuter (F5)
```

**Résultat attendu :**

- ✅ Base de données `DB_RestaurantIHEC` créée
- ✅ 6 tables créées (Utilisateur, Personnel, Menu, Reservation, Log_Operations, Log_Connexions)
- ✅ Index créés pour optimisation
- ✅ Contraintes d'intégrité configurées

---

#### 2️⃣ **Créer les Procédures Stockées**

```sql
-- Ouvrir le fichier "02_StoredProcedures.sql"
-- Exécuter (F5)
```

**Procédures créées :**

| Nom                                      | Utilité                        |
| ---------------------------------------- | ------------------------------ |
| `SP_Utilisateur_Creer`                   | Création avec validation       |
| `SP_Utilisateur_Authentifier`            | Authentification + logs        |
| `SP_Utilisateur_Modifier`                | Modification sécurisée         |
| `SP_Utilisateur_Supprimer`               | Soft delete                    |
| `SP_Reservation_Creer`                   | Réservation avec vérifications |
| `SP_Reservation_Annuler`                 | Annulation + libération places |
| `SP_Stats_ReservationsParJour`           | Statistiques quotidiennes      |
| `SP_Stats_PlatsPopulaires`               | Plats les plus réservés        |
| `SP_Util_ObtenirReservationsUtilisateur` | Historique réservations        |
| `SP_Menu_ObtenirMenuSemaine`             | Menus de la semaine            |

---

#### 3️⃣ **Créer les Triggers**

```sql
-- Ouvrir le fichier "03_Triggers.sql"
-- Exécuter (F5)
```

**Triggers créés :**

| Nom                                        | Déclenchement     | Action                |
| ------------------------------------------ | ----------------- | --------------------- |
| `TR_Reservation_DecrementPlaces`           | AFTER INSERT      | Décrémente places     |
| `TR_Reservation_AnnulationIncrementPlaces` | AFTER UPDATE      | Libère places         |
| `TR_Utilisateur_UpdateDateModification`    | AFTER UPDATE      | MAJ date modification |
| `TR_Menu_UpdateDateModification`           | AFTER UPDATE      | MAJ date modification |
| `TR_Utilisateur_LogDeletion`               | AFTER UPDATE      | Log soft delete       |
| `TR_Reservation_ValidateUserRole`          | INSTEAD OF INSERT | Valide rôle étudiant  |

---

#### 4️⃣ **Insérer les Données de Test**

```sql
-- Ouvrir le fichier "04_InsertData.sql"
-- Exécuter (F5)
```

**Données insertées :**

- ✅ 1 Admin
- ✅ 2 Personnel
- ✅ 5 Étudiants
- ✅ 7 Menus (une semaine)
- ✅ 17 Réservations de test

---

## 📋 Schéma des Données

### Table UTILISATEUR

```sql
Id (INT, PK, AUTO)
Nom (NVARCHAR 100)
Prenom (NVARCHAR 100)
Email (NVARCHAR 150, UNIQUE)
MotDePasse (NVARCHAR 255)
Role (NVARCHAR 20): Admin | Personnel | Etudiant
DateCreation (DATETIME, DEFAULT: GETDATE())
EstActif (BIT, DEFAULT: 1)
```

### Table PERSONNEL

```sql
Id (INT, PK, AUTO)
Nom, Prenom (NVARCHAR 100)
Poste (NVARCHAR 100)
Telephone, Email (NVARCHAR)
DateEmbauche (DATE)
EstActif (BIT)
```

### Table MENU

```sql
Id (INT, PK, AUTO)
DateMenu (DATE, UNIQUE)
PlatPrincipal (NVARCHAR 200)
Dessert (NVARCHAR 100)
Boisson (NVARCHAR 100)
Prix (DECIMAL 10,2) > 0
NombrePlacesDisponibles (INT >= 0)
NombrePlacesTotales (INT)
EstActif (BIT)
```

### Table RESERVATION

```sql
Id (INT, PK, AUTO)
UtilisateurId (INT, FK → Utilisateur)
MenuId (INT, FK → Menu)
DateReservation (DATETIME, DEFAULT: GETDATE())
Statut (NVARCHAR 20): Confirmee | Annulee | En_attente
UNIQUE(UtilisateurId, MenuId)  -- Une réserve par jour max
```

---

## 🔍 Exemples d'Utilisation

### ✅ Créer une Réservation

```sql
DECLARE @ReservationId INT;

EXEC SP_Reservation_Creer
    @UtilisateurId = 3,  -- ID Étudiant
    @MenuId = 1,         -- ID Menu
    @ReservationId = @ReservationId OUTPUT;

SELECT 'Réservation ID: ' + CAST(@ReservationId AS VARCHAR) AS Resultat;
```

### ✅ Authentifier un Utilisateur

```sql
DECLARE @UserId INT, @Role NVARCHAR(20), @NomComplet NVARCHAR(200);

EXEC SP_Utilisateur_Authentifier
    @Email = 'raouf.haouari@ihec.edu.tn',
    @MotDePasse = 'Etudiant@123!Hashed',
    @UtilisateurId = @UserId OUTPUT,
    @Role = @Role OUTPUT,
    @NomComplet = @NomComplet OUTPUT;

SELECT @UserId AS Id, @Role AS Role, @NomComplet AS NomComplet;
```

### ✅ Obtenir Statistiques

```sql
EXEC SP_Stats_ReservationsParJour;
```

### ✅ Consulter Réservations d'un Étudiant

```sql
EXEC SP_Util_ObtenirReservationsUtilisateur
    @UtilisateurId = 3,
    @Statut = 'Confirmee';
```

### ✅ Annuler une Réservation

```sql
EXEC SP_Reservation_Annuler
    @ReservationId = 1,
    @UtilisateurId = 3;
```

---

## 🔐 Contraintes de Sécurité Implémentées

### 1. **Validation des Données**

- Email unique et obligatoire
- Rôles contrôlés par CHECK
- Prix positif obligatoire
- Places >= 0

### 2. **Intégrité Métier**

- Une seule réservation par jour par étudiant (UNIQUE)
- Seuls les étudiants peuvent réserver
- Décrément automatique des places
- Validation du statut menu

### 3. **Audit et Logs**

- Tous les INSERT/UPDATE/DELETE loggés
- Historique des connexions
- Soft delete (données jamais supprimées)
- Timestamps automatiques

### 4. **Transactions**

- Réservation atomique (INSERT + UPDATE)
- Annulation atomique (UPDATE + UPDATE)
- Rollback automatique en cas d'erreur

---

## 📊 Requêtes Utiles

### Voir la charge du restaurant (%)

```sql
SELECT
    DateMenu,
    PlatPrincipal,
    NombrePlacesTotales - NombrePlacesDisponibles AS PlacesUtilisees,
    CAST(100.0 * (NombrePlacesTotales - NombrePlacesDisponibles) / NombrePlacesTotales AS DECIMAL(5,2)) AS TauxRemplissage
FROM Menu
WHERE DateMenu >= CAST(GETDATE() AS DATE)
ORDER BY DateMenu;
```

### Top 5 Plats Populaires

```sql
SELECT TOP 5
    m.PlatPrincipal,
    COUNT(r.Id) AS NombreReservations
FROM Menu m
LEFT JOIN Reservation r ON m.Id = r.MenuId AND r.Statut = 'Confirmee'
GROUP BY m.PlatPrincipal
ORDER BY NombreReservations DESC;
```

### Réservations du Jour

```sql
SELECT
    u.Prenom + ' ' + u.Nom AS Etudiant,
    m.PlatPrincipal,
    r.DateReservation,
    r.Statut
FROM Reservation r
INNER JOIN Utilisateur u ON r.UtilisateurId = u.Id
INNER JOIN Menu m ON r.MenuId = m.Id
WHERE CAST(m.DateMenu AS DATE) = CAST(GETDATE() AS DATE)
  AND r.Statut = 'Confirmee'
ORDER BY r.DateReservation;
```

---

## ⚠️ Points Importants

### ❌ À NE PAS FAIRE

```sql
-- ❌ Suppression physique (interdite)
DELETE FROM Utilisateur WHERE Id = 1;

-- ❌ Modification directe des places (utiliser la procédure)
UPDATE Menu SET NombrePlacesDisponibles = 50 WHERE Id = 1;

-- ❌ Création manuelle de réservations (pas de vérifications)
INSERT INTO Reservation VALUES (...);
```

### ✅ À FAIRE

```sql
-- ✅ Utiliser les procédures
EXEC SP_Utilisateur_Supprimer @Id = 1;

-- ✅ Utiliser les procédures
EXEC SP_Reservation_Creer
    @UtilisateurId = 1,
    @MenuId = 1,
    @ReservationId = @id OUTPUT;
```

---

## 🐛 Dépannage

### Erreur : "Cet email est déjà utilisé"

- Vérifier l'email n'existe pas dans la BD
- Appliquer l'INSERT DATA **UNE FOIS** seulement

### Erreur : "Vous avez déjà une réservation"

- OK - C'est la contrainte métier
- L'étudiant doit annuler la première

### Erreur : "Aucune place disponible"

- Le menu est plein
- Choisir un autre menu

### Erreur de Transaction

- Vérifier que le MenuId/UtilisateurId sont valides
- Consultez les tables avant d'exécuter

---

## 📞 Support

Pour plus d'informations, consultez :

- [PHASE1_ANALYSE_CONCEPTION.md](../Documentation/PHASE1_ANALYSE_CONCEPTION.md)
- Documentation du code source C#

---

**Base de données version 1.0 - 17/04/2026**
