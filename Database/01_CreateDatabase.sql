/* ======================================================================================
   SCRIPT DE CRÉATION DE LA BASE DE DONNÉES RESTAURANT IHEC
   Système de Gestion du Restaurant de l'IHEC
   
   Date : 17/04/2026
   Version : 1.0
   
   Description : 
   - Création de la base de données
   - Création des tables principales
   - Définition des contraintes et des index
   - Configuration des clés primaires et étrangères
   ===================================================================================== */

-- ========================================================================================
-- 1. CRÉATION DE LA BASE DE DONNÉES
-- ========================================================================================

IF EXISTS (SELECT 1 FROM sys.databases WHERE name = 'DB_RestaurantIHEC')
BEGIN
    DROP DATABASE DB_RestaurantIHEC;
END
GO

CREATE DATABASE DB_RestaurantIHEC;
GO

-- Utiliser la nouvelle base de données
USE DB_RestaurantIHEC;
GO

-- ========================================================================================
-- 2. CRÉATION DES TABLES
-- ========================================================================================

-- ========================================================================================
-- TABLE : UTILISATEUR
-- Description : Stocke les informations des utilisateurs (Admin, Personnel, Étudiant)
-- ========================================================================================
CREATE TABLE Utilisateur (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(100) NOT NULL,
    Prenom NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) UNIQUE NOT NULL,
    MotDePasse NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Personnel', 'Etudiant')),
    DateCreation DATETIME DEFAULT GETDATE(),
    EstActif BIT DEFAULT 1,
    
    -- Ajout de colonnes de audit
    DateModification DATETIME DEFAULT GETDATE(),
    ModifiePar NVARCHAR(100) DEFAULT 'System'
);

-- Index sur Email pour optimiser les recherches lors de l'authentification
CREATE UNIQUE INDEX IX_Utilisateur_Email ON Utilisateur(Email);

-- Index sur Role pour optimiser les filtres par rôle
CREATE INDEX IX_Utilisateur_Role ON Utilisateur(Role);

-- Index sur EstActif pour les requêtes de filtrage
CREATE INDEX IX_Utilisateur_EstActif ON Utilisateur(EstActif);

-- ========================================================================================
-- TABLE : PERSONNEL
-- Description : Informations détaillées du personnel du restaurant
-- ========================================================================================
CREATE TABLE Personnel (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nom NVARCHAR(100) NOT NULL,
    Prenom NVARCHAR(100) NOT NULL,
    Poste NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(20),
    Email NVARCHAR(150),
    DateEmbauche DATE NOT NULL,
    EstActif BIT DEFAULT 1,
    DateCreation DATETIME DEFAULT GETDATE(),
    DateModification DATETIME DEFAULT GETDATE()
);

-- Index sur Email pour recherche
CREATE INDEX IX_Personnel_Email ON Personnel(Email);

-- Index sur EstActif
CREATE INDEX IX_Personnel_EstActif ON Personnel(EstActif);

-- ========================================================================================
-- TABLE : MENU
-- Description : Menus proposés chaque jour avec dates et informations
-- ========================================================================================
CREATE TABLE Menu (
    Id INT PRIMARY KEY IDENTITY(1,1),
    DateMenu DATE NOT NULL UNIQUE,
    PlatPrincipal NVARCHAR(200) NOT NULL,
    Dessert NVARCHAR(100),
    Boisson NVARCHAR(100),
    Prix DECIMAL(10,2) NOT NULL CHECK (Prix > 0),
    NombrePlacesDisponibles INT NOT NULL DEFAULT 100 CHECK (NombrePlacesDisponibles >= 0),
    NombrePlacesTotales INT NOT NULL DEFAULT 100 CHECK (NombrePlacesTotales > 0),
    EstActif BIT DEFAULT 1,
    DateCreation DATETIME DEFAULT GETDATE(),
    DateModification DATETIME DEFAULT GETDATE(),
    Description NVARCHAR(500)
);

-- Index sur DateMenu pour optimiser les recherches chronologiques
CREATE UNIQUE INDEX IX_Menu_DateMenu ON Menu(DateMenu);

-- Index sur EstActif
CREATE INDEX IX_Menu_EstActif ON Menu(EstActif);

-- ========================================================================================
-- TABLE : RESERVATION
-- Description : Réservations des étudiants pour les menus
-- Contrainte métier : Une seule réservation par étudiant par jour (via UNIQUE)
-- ========================================================================================
CREATE TABLE Reservation (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UtilisateurId INT NOT NULL FOREIGN KEY REFERENCES Utilisateur(Id),
    MenuId INT NOT NULL FOREIGN KEY REFERENCES Menu(Id),
    DateReservation DATETIME DEFAULT GETDATE(),
    Statut NVARCHAR(20) NOT NULL CHECK (Statut IN ('Confirmee', 'Annulee', 'En_attente')),
    DateAnnulation DATETIME NULL,
    Commentaire NVARCHAR(500),
    DateCreation DATETIME DEFAULT GETDATE(),
    DateModification DATETIME DEFAULT GETDATE(),
    
    -- Contrainte : Une réservation par utilisateur par menu (par jour)
    CONSTRAINT UC_UneReservationParJour UNIQUE (UtilisateurId, MenuId)
);

-- Index sur UtilisateurId pour récupérer les réservations d'un étudiant
CREATE INDEX IX_Reservation_UtilisateurId ON Reservation(UtilisateurId);

-- Index sur MenuId pour récupérer les réservations d'un menu
CREATE INDEX IX_Reservation_MenuId ON Reservation(MenuId);

-- Index sur Statut pour filtrer les réservations
CREATE INDEX IX_Reservation_Statut ON Reservation(Statut);

-- Index sur DateReservation pour les rapports chronologiques
CREATE INDEX IX_Reservation_DateReservation ON Reservation(DateReservation);

-- ========================================================================================
-- TABLE AUDIT : LOG_OPERATIONS
-- Description : Enregistrement des opérations critiques pour audit et traçabilité
-- ========================================================================================
CREATE TABLE Log_Operations (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UtilisateurId INT FOREIGN KEY REFERENCES Utilisateur(Id),
    TypeOperation NVARCHAR(50) NOT NULL, -- INSERT, UPDATE, DELETE, LOGIN, etc.
    NomTable NVARCHAR(100) NOT NULL,
    IdEnregistrement INT,
    Ancienne_Valeur NVARCHAR(MAX),
    Nouvelle_Valeur NVARCHAR(MAX),
    DateOperation DATETIME DEFAULT GETDATE(),
    Adresse_IP NVARCHAR(50),
    Statut NVARCHAR(20) DEFAULT 'Succes'
);

-- Index sur DateOperation pour les requêtes temporelles
CREATE INDEX IX_Log_DateOperation ON Log_Operations(DateOperation);

-- Index sur UtilisateurId pour tracer les actions d'un utilisateur
CREATE INDEX IX_Log_UtilisateurId ON Log_Operations(UtilisateurId);

-- ========================================================================================
-- TABLE AUDIT : LOG_CONNEXIONS
-- Description : Enregistrement des connexions des utilisateurs
-- ========================================================================================
CREATE TABLE Log_Connexions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UtilisateurId INT FOREIGN KEY REFERENCES Utilisateur(Id),
    Email NVARCHAR(150),
    DateConnexion DATETIME DEFAULT GETDATE(),
    DateDeconnexion DATETIME NULL,
    Adresse_IP NVARCHAR(50),
    Statut NVARCHAR(20) DEFAULT 'Succes' -- Succes, Echec, Timeout
);

-- Index sur UtilisateurId
CREATE INDEX IX_LogConnexion_UtilisateurId ON Log_Connexions(UtilisateurId);

-- Index sur DateConnexion
CREATE INDEX IX_LogConnexion_DateConnexion ON Log_Connexions(DateConnexion);

-- ========================================================================================
-- 3. INTÉGRITÉ RÉFÉRENTIELLE - CONTRAINTES SUPPLÉMENTAIRES
-- ========================================================================================

-- Constraints removed deliberately because SQL Server does not support subqueries in CHECK constraints

-- ========================================================================================
-- 4. RÉSUMÉ DU SCHÉMA
-- ========================================================================================

PRINT '================================================================';
PRINT 'Base de données DB_RestaurantIHEC créée avec succès !';
PRINT '================================================================';
PRINT '';
PRINT 'Tables créées :';
PRINT '  ✓ Utilisateur (Admin, Personnel, Étudiant)';
PRINT '  ✓ Personnel';
PRINT '  ✓ Menu';
PRINT '  ✓ Reservation';
PRINT '  ✓ Log_Operations (Audit)';
PRINT '  ✓ Log_Connexions (Audit)';
PRINT '';
PRINT 'Indexes créés pour optimisation des performances';
PRINT 'Contraintes d''intégrité configurées';
PRINT '================================================================';

-- Afficher l'info de la base
SELECT 
    'Base DB_RestaurantIHEC' AS Statut,
    GETDATE() AS DateCreation;

GO
