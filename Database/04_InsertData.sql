/* ======================================================================================
   DONNÉES DE TEST - RESTAURANT IHEC
   Insertion de données de test pour démonstration et développement
   
   Date : 17/04/2026
   Version : 1.0
   
   Données incluent :
   - 1 Admin
   - 2 Personnel
   - 5 Étudiants
   - 7 Menus (une semaine)
   - Exemples de réservations
   ===================================================================================== */

USE DB_RestaurantIHEC;
GO

-- ========================================================================================
-- SECTION 1 : INSERTION DES UTILISATEURS
-- ========================================================================================

-- Suppression des données existantes (pour réinitialisation)
DELETE FROM Reservation;
DELETE FROM Menu;
DELETE FROM Personnel;
DELETE FROM Utilisateur;
DELETE FROM Log_Connexions;
DELETE FROM Log_Operations;
GO

-- Désactiver les contraintes de clés étrangères temporairement
ALTER TABLE Reservation NOCHECK CONSTRAINT ALL;
GO

-- ========================================================================================
-- 1.1 ADMINISTRATEUR
-- ========================================================================================

INSERT INTO Utilisateur (Nom, Prenom, Email, MotDePasse, Role, EstActif)
VALUES 
    ('ADMIN', 'Système', 'admin@ihec.edu.tn', 'Admin@123!Hashed', 'Admin', 1);

-- ========================================================================================
-- 1.2 PERSONNEL
-- ========================================================================================

INSERT INTO Utilisateur (Nom, Prenom, Email, MotDePasse, Role, EstActif)
VALUES 
    ('BEN AÏSSA', 'Mohamed', 'm.benaissa@ihec.edu.tn', 'Personnel@123!Hashed', 'Personnel', 1),
    ('FATHALLAH', 'Amira', 'a.fathallah@ihec.edu.tn', 'Personnel@123!Hashed', 'Personnel', 1);

-- ========================================================================================
-- 1.3 ÉTUDIANTS
-- ========================================================================================

INSERT INTO Utilisateur (Nom, Prenom, Email, MotDePasse, Role, EstActif)
VALUES 
    ('HAOUARI', 'Raouf', 'raouf.haouari@ihec.edu.tn', 'Etudiant@123!Hashed', 'Etudiant', 1),
    ('CHAMMARI', 'Salim', 'salim.chammari@ihec.edu.tn', 'Etudiant@123!Hashed', 'Etudiant', 1),
    ('MAKHLOUF', 'Hana', 'hana.makhlouf@ihec.edu.tn', 'Etudiant@123!Hashed', 'Etudiant', 1),
    ('BACCAR', 'Karim', 'karim.baccar@ihec.edu.tn', 'Etudiant@123!Hashed', 'Etudiant', 1),
    ('TLILI', 'Layla', 'layla.tlili@ihec.edu.tn', 'Etudiant@123!Hashed', 'Etudiant', 1);

PRINT '✓ 8 utilisateurs créés (1 Admin + 2 Personnel + 5 Étudiants)';
GO

-- ========================================================================================
-- SECTION 2 : INSERTION DES DONNÉES PERSONNEL
-- ========================================================================================

INSERT INTO Personnel (Nom, Prenom, Poste, Telephone, Email, DateEmbauche, EstActif)
VALUES 
    ('BEN AÏSSA', 'Mohamed', 'Chef Cuisinier', '21650000001', 'm.benaissa@ihec.edu.tn', '2022-01-15', 1),
    ('FATHALLAH', 'Amira', 'Serveur/Serveuse', '21650000002', 'a.fathallah@ihec.edu.tn', '2023-09-01', 1),
    ('TRIGUI', 'Farah', 'Assistant Cuisine', '21650000003', 'f.trigui@ihec.edu.tn', '2023-11-20', 1);

PRINT '✓ 3 employés créés';
GO

-- ========================================================================================
-- SECTION 3 : INSERTION DES MENUS (SEMAINE)
-- ========================================================================================

DECLARE @DateDebut DATE = CAST(GETDATE() AS DATE);

INSERT INTO Menu (DateMenu, PlatPrincipal, Dessert, Boisson, Prix, NombrePlacesDisponibles, NombrePlacesTotales, EstActif, Description)
VALUES 
    -- Lundi
    (@DateDebut, 
     'Couscous Royal aux Légumes et Viande', 
     'Tarte aux Fraises', 
     'Jus d''Orange Frais', 
     8.50, 100, 100, 1, 
     'Couscous traditionnel préparé avec soin'),
     
    -- Mardi
    (DATEADD(DAY, 1, @DateDebut),
     'Pâtes à la Carbonara',
     'Mousse au Chocolat',
     'Eau Minérale',
     7.50, 100, 100, 1,
     'Pâtes fraîches avec sauce crémeuse'),
     
    -- Mercredi
    (DATEADD(DAY, 2, @DateDebut),
     'Poulet Grillé à la Chermoula',
     'Salade de Fruits de Saison',
     'Thé à la Menthe',
     8.00, 100, 100, 1,
     'Poulet mariné aux épices traditionnelles'),
     
    -- Jeudi
    (DATEADD(DAY, 3, @DateDebut),
     'Brochettes d''Agneau et Légumes',
     'Baklava',
     'Jus de Citron',
     9.00, 100, 100, 1,
     'Brochettes cuites au charbon de bois'),
     
    -- Vendredi
    (DATEADD(DAY, 4, @DateDebut),
     'Tajine de Poisson aux Fruits Secs',
     'Crème Brûlée',
     'Lait Fermenté',
     8.50, 100, 100, 1,
     'Poisson frais dans une sauce succulente'),
     
    -- Samedi
    (DATEADD(DAY, 5, @DateDebut),
     'Steack Frites avec Sauce Béarnaise',
     'Île Flottante',
     'Vin Blanc (optionnel)',
     9.50, 100, 100, 1,
     'Bifteck cuisiné à perfection'),
     
    -- Dimanche
    (DATEADD(DAY, 6, @DateDebut),
     'Bouillabaisse Méditerranéenne',
     'Tiramisu',
     'Cappuccino',
     9.00, 100, 100, 1,
     'Soupe de poisson avec croûtons et rouille');

PRINT '✓ 7 menus créés pour la semaine';
GO

-- ========================================================================================
-- SECTION 4 : INSERTION DES RÉSERVATIONS TEST
-- ========================================================================================

DECLARE @UtilisateurId1 INT = (SELECT Id FROM Utilisateur WHERE Email = 'raouf.haouari@ihec.edu.tn');
DECLARE @UtilisateurId2 INT = (SELECT Id FROM Utilisateur WHERE Email = 'salim.chammari@ihec.edu.tn');
DECLARE @UtilisateurId3 INT = (SELECT Id FROM Utilisateur WHERE Email = 'hana.makhlouf@ihec.edu.tn');
DECLARE @UtilisateurId4 INT = (SELECT Id FROM Utilisateur WHERE Email = 'karim.baccar@ihec.edu.tn');
DECLARE @UtilisateurId5 INT = (SELECT Id FROM Utilisateur WHERE Email = 'layla.tlili@ihec.edu.tn');

DECLARE @MenuId1 INT = (SELECT Id FROM Menu ORDER BY DateMenu OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY);
DECLARE @MenuId2 INT = (SELECT Id FROM Menu ORDER BY DateMenu OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY);
DECLARE @MenuId3 INT = (SELECT Id FROM Menu ORDER BY DateMenu OFFSET 2 ROWS FETCH NEXT 1 ROWS ONLY);
DECLARE @MenuId4 INT = (SELECT Id FROM Menu ORDER BY DateMenu OFFSET 3 ROWS FETCH NEXT 1 ROWS ONLY);
DECLARE @MenuId5 INT = (SELECT Id FROM Menu ORDER BY DateMenu OFFSET 4 ROWS FETCH NEXT 1 ROWS ONLY);

-- Réservations Lundi
INSERT INTO Reservation (UtilisateurId, MenuId, Statut)
VALUES 
    (@UtilisateurId1, @MenuId1, 'Confirmee'),
    (@UtilisateurId2, @MenuId1, 'Confirmee'),
    (@UtilisateurId3, @MenuId1, 'Confirmee'),
    (@UtilisateurId4, @MenuId1, 'Confirmee');

-- Réservations Mardi
INSERT INTO Reservation (UtilisateurId, MenuId, Statut)
VALUES 
    (@UtilisateurId1, @MenuId2, 'Confirmee'),
    (@UtilisateurId2, @MenuId2, 'Confirmee'),
    (@UtilisateurId5, @MenuId2, 'Confirmee');

-- Réservations Mercredi
INSERT INTO Reservation (UtilisateurId, MenuId, Statut)
VALUES 
    (@UtilisateurId1, @MenuId3, 'Confirmee'),
    (@UtilisateurId3, @MenuId3, 'Confirmee'),
    (@UtilisateurId4, @MenuId3, 'Confirmee'),
    (@UtilisateurId5, @MenuId3, 'Confirmee');

-- Réservations Jeudi
INSERT INTO Reservation (UtilisateurId, MenuId, Statut)
VALUES 
    (@UtilisateurId2, @MenuId4, 'Confirmee'),
    (@UtilisateurId3, @MenuId4, 'Confirmee');

-- Réservations Vendredi
INSERT INTO Reservation (UtilisateurId, MenuId, Statut)
VALUES 
    (@UtilisateurId1, @MenuId5, 'Confirmee'),
    (@UtilisateurId2, @MenuId5, 'Confirmee'),
    (@UtilisateurId4, @MenuId5, 'Confirmee'),
    (@UtilisateurId5, @MenuId5, 'Confirmee');

PRINT '✓ 17 réservations créées';
GO

-- Réactiver les contraintes
ALTER TABLE Reservation CHECK CONSTRAINT ALL;
GO

-- ========================================================================================
-- SECTION 5 : VÉRIFICATIONS ET RAPPORTS
-- ========================================================================================

PRINT '';
PRINT '================================================================';
PRINT 'RÉSUMÉ DES DONNÉES INSÉRÉES';
PRINT '================================================================';
PRINT '';

-- Compte des utilisateurs par rôle
PRINT '📊 UTILISATEURS PAR RÔLE :';
SELECT 
    Role,
    COUNT(*) AS Nombre,
    SUM(CASE WHEN EstActif = 1 THEN 1 ELSE 0 END) AS Actifs
FROM Utilisateur
GROUP BY Role
ORDER BY Role;

PRINT '';
PRINT '📊 TOTAL UTILISATEURS :';
SELECT COUNT(*) AS 'Utilisateurs Totaux' FROM Utilisateur;

PRINT '';
PRINT '👔 PERSONNEL :';
SELECT Nom, Prenom, Poste, DateEmbauche FROM Personnel ORDER BY Nom;

PRINT '';
PRINT '🍽️ MENUS DISPONIBLES :';
SELECT 
    CONVERT(VARCHAR(10), DateMenu, 103) AS Date,
    PlatPrincipal,
    NombrePlacesDisponibles AS 'Places Dispo',
    Prix AS 'Prix (DT)'
FROM Menu 
ORDER BY DateMenu;

PRINT '';
PRINT '📋 RÉSERVATIONS :';
SELECT 
    CONVERT(VARCHAR(10), m.DateMenu, 103) AS Date,
    m.PlatPrincipal,
    COUNT(r.Id) AS 'Nombre Réservations',
    m.NombrePlacesDisponibles AS 'Places Restantes'
FROM Menu m
LEFT JOIN Reservation r ON m.Id = r.MenuId AND r.Statut = 'Confirmee'
GROUP BY m.Id, m.DateMenu, m.PlatPrincipal, m.NombrePlacesDisponibles
ORDER BY m.DateMenu;

PRINT '';
PRINT '================================================================';
PRINT '✓ DONNÉES DE TEST INSERTÉES AVEC SUCCÈS !';
PRINT '================================================================';

GO

-- ========================================================================================
-- SECTION 6 : TEST DES PROCÉDURES STOCKÉES
-- ========================================================================================

PRINT '';
PRINT 'TEST DES PROCÉDURES STOCKÉES :';
PRINT '';

-- Test 1 : Authentification
PRINT '🔒 Test Authentification Admin :';
DECLARE @UserId INT, @Role NVARCHAR(20), @NomComplet NVARCHAR(200);
EXEC SP_Utilisateur_Authentifier 
    @Email = 'admin@ihec.edu.tn',
    @MotDePasse = 'Admin@123!Hashed',
    @UtilisateurId = @UserId OUTPUT,
    @Role = @Role OUTPUT,
    @NomComplet = @NomComplet OUTPUT;

SELECT 'Utilisateur: ' + ISNULL(@NomComplet, 'Non trouvé') AS Resultat;
SELECT 'Rôle: ' + ISNULL(@Role, 'N/A') AS Resultat;

PRINT '';
PRINT '📊 Test Statistiques Réservations :';
EXEC SP_Stats_ReservationsParJour;

GO
