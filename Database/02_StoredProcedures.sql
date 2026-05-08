/* ======================================================================================
   PROCÉDURES STOCKÉES - RESTAURANT IHEC
   Réalise les opérations métier complexes au niveau de la base de données
   
   Date : 17/04/2026
   Version : 1.0
   ===================================================================================== */

USE DB_RestaurantIHEC;
GO

-- ========================================================================================
-- SECTION 1 : PROCÉDURES DE GESTION DES UTILISATEURS
-- ========================================================================================

-- ========================================================================================
-- PROCÉDURE : SP_Utilisateur_Creer
-- Description : Crée un nouvel utilisateur avec validation
-- ========================================================================================
CREATE PROCEDURE SP_Utilisateur_Creer
    @Nom NVARCHAR(100),
    @Prenom NVARCHAR(100),
    @Email NVARCHAR(150),
    @MotDePasse NVARCHAR(255),
    @Role NVARCHAR(20),
    @UtilisateurId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Validation : Email unique
        IF EXISTS (SELECT 1 FROM Utilisateur WHERE Email = @Email AND EstActif = 1)
        BEGIN
            RAISERROR('Cet email est déjà utilisé.', 16, 1);
            RETURN -1;
        END
        
        -- Validation : Role valide
        IF @Role NOT IN ('Admin', 'Personnel', 'Etudiant')
        BEGIN
            RAISERROR('Le rôle spécifié est invalide.', 16, 1);
            RETURN -1;
        END
        
        -- Insertion du nouvel utilisateur
        INSERT INTO Utilisateur (Nom, Prenom, Email, MotDePasse, Role, EstActif)
        VALUES (@Nom, @Prenom, @Email, @MotDePasse, @Role, 1);
        
        SET @UtilisateurId = SCOPE_IDENTITY();
        
        -- Log de l'opération
        INSERT INTO Log_Operations (TypeOperation, NomTable, IdEnregistrement, Nouvelle_Valeur, Statut)
        VALUES ('INSERT', 'Utilisateur', @UtilisateurId, CONCAT('Email: ', @Email, ' | Role: ', @Role), 'Succes');
        
    END TRY
    BEGIN CATCH
        INSERT INTO Log_Operations (TypeOperation, NomTable, Statut)
        VALUES ('INSERT', 'Utilisateur', 'Erreur');
        THROW;
    END CATCH
END
GO

-- ========================================================================================
-- PROCÉDURE : SP_Utilisateur_Authentifier
-- Description : Vérifie les identifiants pour l'authentification
-- ========================================================================================
CREATE PROCEDURE SP_Utilisateur_Authentifier
    @Email NVARCHAR(150),
    @MotDePasse NVARCHAR(255),
    @UtilisateurId INT OUTPUT,
    @Role NVARCHAR(20) OUTPUT,
    @NomComplet NVARCHAR(200) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        SELECT 
            @UtilisateurId = Id,
            @Role = Role,
            @NomComplet = CONCAT(Prenom, ' ', Nom)
        FROM Utilisateur
        WHERE Email = @Email 
          AND MotDePasse = @MotDePasse 
          AND EstActif = 1;
        
        -- Si authentification réussie
        IF @UtilisateurId IS NOT NULL
        BEGIN
            -- Log de la connexion réussie
            INSERT INTO Log_Connexions (UtilisateurId, Email, Statut)
            VALUES (@UtilisateurId, @Email, 'Succes');
            
            INSERT INTO Log_Operations (UtilisateurId, TypeOperation, NomTable, Statut)
            VALUES (@UtilisateurId, 'LOGIN', 'Utilisateur', 'Succes');
        END
        ELSE
        BEGIN
            -- Log de tentative de connexion échouée
            INSERT INTO Log_Connexions (Email, Statut)
            VALUES (@Email, 'Echec');
        END
        
    END TRY
    BEGIN CATCH
        INSERT INTO Log_Connexions (Email, Statut)
        VALUES (@Email, 'Erreur');
        THROW;
    END CATCH
END
GO

-- ========================================================================================
-- PROCÉDURE : SP_Utilisateur_Modifier
-- Description : Modifie les informations d'un utilisateur
-- ========================================================================================
CREATE PROCEDURE SP_Utilisateur_Modifier
    @Id INT,
    @Nom NVARCHAR(100),
    @Prenom NVARCHAR(100),
    @Email NVARCHAR(150),
    @Role NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Validation : Email unique (sauf celui-ci)
        IF EXISTS (SELECT 1 FROM Utilisateur 
                   WHERE Email = @Email AND Id <> @Id AND EstActif = 1)
        BEGIN
            RAISERROR('Cet email est déjà utilisé.', 16, 1);
            RETURN -1;
        END
        
        -- Mise à jour
        UPDATE Utilisateur
        SET 
            Nom = @Nom,
            Prenom = @Prenom,
            Email = @Email,
            Role = @Role,
            DateModification = GETDATE()
        WHERE Id = @Id;
        
        -- Log
        INSERT INTO Log_Operations (TypeOperation, NomTable, IdEnregistrement, Nouvelle_Valeur, Statut)
        VALUES ('UPDATE', 'Utilisateur', @Id, CONCAT('Email: ', @Email), 'Succes');
        
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ========================================================================================
-- PROCÉDURE : SP_Utilisateur_Supprimer (Soft Delete)
-- Description : Désactive un utilisateur (Soft Delete)
-- ========================================================================================
CREATE PROCEDURE SP_Utilisateur_Supprimer
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Utilisateur
        SET EstActif = 0,
            DateModification = GETDATE()
        WHERE Id = @Id;
        
        INSERT INTO Log_Operations (TypeOperation, NomTable, IdEnregistrement, Statut)
        VALUES ('SOFT_DELETE', 'Utilisateur', @Id, 'Succes');
        
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ========================================================================================
-- SECTION 2 : PROCÉDURES DE GESTION DES RÉSERVATIONS
-- ========================================================================================

-- ========================================================================================
-- PROCÉDURE : SP_Reservation_Creer
-- Description : Crée une réservation avec vérifications des contraintes
-- ========================================================================================
CREATE PROCEDURE SP_Reservation_Creer
    @UtilisateurId INT,
    @MenuId INT,
    @ReservationId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Vérification 1 : Menu existe et est actif
        IF NOT EXISTS (SELECT 1 FROM Menu WHERE Id = @MenuId AND EstActif = 1)
        BEGIN
            RAISERROR('Le menu sélectionné n''est pas disponible.', 16, 1);
            RETURN -1;
        END
        
        -- Vérification 2 : Utilisateur est un étudiant actif
        IF NOT EXISTS (SELECT 1 FROM Utilisateur 
                      WHERE Id = @UtilisateurId 
                        AND Role = 'Etudiant' 
                        AND EstActif = 1)
        BEGIN
            RAISERROR('Utilisateur invalide ou non actif.', 16, 1);
            RETURN -1;
        END
        
        -- Vérification 3 : Une seule réservation par jour par étudiant
        IF EXISTS (SELECT 1 FROM Reservation r 
                   INNER JOIN Menu m ON r.MenuId = m.Id
                   WHERE r.UtilisateurId = @UtilisateurId 
                     AND m.DateMenu = (SELECT DateMenu FROM Menu WHERE Id = @MenuId)
                     AND r.Statut IN ('Confirmee', 'En_attente'))
        BEGIN
            RAISERROR('Vous avez déjà une réservation pour cette date.', 16, 1);
            RETURN -1;
        END
        
        -- Vérification 4 : Places disponibles
        IF (SELECT NombrePlacesDisponibles FROM Menu WHERE Id = @MenuId) <= 0
        BEGIN
            RAISERROR('Aucune place disponible pour ce menu.', 16, 1);
            RETURN -1;
        END
        
        -- Transaction : Créer la réservation ET décrémenter les places
        BEGIN TRANSACTION;
        
        -- Insérer la réservation
        INSERT INTO Reservation (UtilisateurId, MenuId, Statut)
        VALUES (@UtilisateurId, @MenuId, 'Confirmee');
        
        SET @ReservationId = SCOPE_IDENTITY();
        
        -- Décrémenter les places
        UPDATE Menu
        SET NombrePlacesDisponibles = NombrePlacesDisponibles - 1,
            DateModification = GETDATE()
        WHERE Id = @MenuId;
        
        COMMIT TRANSACTION;
        
        -- Log
        INSERT INTO Log_Operations (UtilisateurId, TypeOperation, NomTable, IdEnregistrement, Statut)
        VALUES (@UtilisateurId, 'INSERT', 'Reservation', @ReservationId, 'Succes');
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        INSERT INTO Log_Operations (UtilisateurId, TypeOperation, NomTable, Statut)
        VALUES (@UtilisateurId, 'INSERT', 'Reservation', 'Erreur');
        THROW;
    END CATCH
END
GO

-- ========================================================================================
-- PROCÉDURE : SP_Reservation_Annuler
-- Description : Annule une réservation et libère une place
-- ========================================================================================
CREATE PROCEDURE SP_Reservation_Annuler
    @ReservationId INT,
    @UtilisateurId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        DECLARE @MenuId INT;
        
        -- Récupérer le MenuId
        SELECT @MenuId = MenuId FROM Reservation WHERE Id = @ReservationId;
        
        IF @MenuId IS NULL
        BEGIN
            RAISERROR('Réservation non trouvée.', 16, 1);
            RETURN -1;
        END
        
        -- Vérifier que la réservation appartient à l'utilisateur
        IF NOT EXISTS (SELECT 1 FROM Reservation 
                      WHERE Id = @ReservationId 
                        AND UtilisateurId = @UtilisateurId
                        AND Statut = 'Confirmee')
        BEGIN
            RAISERROR('Réservation invalide ou déjà annulée.', 16, 1);
            RETURN -1;
        END
        
        BEGIN TRANSACTION;
        
        -- Marquer la réservation comme annulée
        UPDATE Reservation
        SET Statut = 'Annulee',
            DateAnnulation = GETDATE(),
            DateModification = GETDATE()
        WHERE Id = @ReservationId;
        
        -- Libérer une place
        UPDATE Menu
        SET NombrePlacesDisponibles = NombrePlacesDisponibles + 1,
            DateModification = GETDATE()
        WHERE Id = @MenuId;
        
        COMMIT TRANSACTION;
        
        -- Log
        INSERT INTO Log_Operations (UtilisateurId, TypeOperation, NomTable, IdEnregistrement, Statut)
        VALUES (@UtilisateurId, 'UPDATE', 'Reservation', @ReservationId, 'Succes');
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        INSERT INTO Log_Operations (UtilisateurId, TypeOperation, NomTable, Statut)
        VALUES (@UtilisateurId, 'UPDATE', 'Reservation', 'Erreur');
        THROW;
    END CATCH
END
GO

-- ========================================================================================
-- SECTION 3 : PROCÉDURES DE RAPPORTS ET STATISTIQUES
-- ========================================================================================

-- ========================================================================================
-- PROCÉDURE : SP_Stats_ReservationsParJour
-- Description : Obtient les statistiques de réservations par jour
-- ========================================================================================
CREATE PROCEDURE SP_Stats_ReservationsParJour
    @DateDebut DATE = NULL,
    @DateFin DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Si les dates ne sont pas fournies, utiliser la semaine courante
    IF @DateDebut IS NULL
        SET @DateDebut = DATEADD(DAY, -DATEPART(WEEKDAY, GETDATE()) + 2, CAST(GETDATE() AS DATE));
    
    IF @DateFin IS NULL
        SET @DateFin = DATEADD(DAY, 6, @DateDebut);
    
    SELECT
        m.DateMenu AS Date,
        m.PlatPrincipal,
        COUNT(r.Id) AS NombreReservations,
        m.NombrePlacesTotales,
        m.NombrePlacesDisponibles,
        m.NombrePlacesTotales - m.NombrePlacesDisponibles AS PlacesOccupees,
        CAST(100.0 * (m.NombrePlacesTotales - m.NombrePlacesDisponibles) / m.NombrePlacesTotales AS DECIMAL(5,2)) AS TauxRemplissage
    FROM Menu m
    LEFT JOIN Reservation r ON m.Id = r.MenuId AND r.Statut = 'Confirmee'
    WHERE m.DateMenu BETWEEN @DateDebut AND @DateFin
    GROUP BY m.Id, m.DateMenu, m.PlatPrincipal, m.NombrePlacesTotales, m.NombrePlacesDisponibles
    ORDER BY m.DateMenu;
END
GO

-- ========================================================================================
-- PROCÉDURE : SP_Stats_PlatsPopulaires
-- Description : Obtient les plats les plus réservés
-- ========================================================================================
CREATE PROCEDURE SP_Stats_PlatsPopulaires
    @NombreTop INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@NombreTop)
        m.PlatPrincipal,
        COUNT(r.Id) AS NombreReservations,
        COUNT(DISTINCT r.UtilisateurId) AS NombreEtudiants,
        CAST(AVG(CAST(m.NombrePlacesTotales - m.NombrePlacesDisponibles AS FLOAT) / m.NombrePlacesTotales * 100) AS DECIMAL(5,2)) AS TauxMoyenRemplissage
    FROM Menu m
    INNER JOIN Reservation r ON m.Id = r.MenuId AND r.Statut = 'Confirmee'
    GROUP BY m.PlatPrincipal
    ORDER BY NombreReservations DESC;
END
GO

-- ========================================================================================
-- PROCÉDURE : SP_Stats_ComparaisonWeekly
-- Description : Compare les réservations de deux semaines
-- ========================================================================================
CREATE PROCEDURE SP_Stats_ComparaisonWeekly
    @DateSemaine1 DATE,
    @DateSemaine2 DATE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Debut1 DATE = DATEADD(DAY, -DATEPART(WEEKDAY, @DateSemaine1) + 2, @DateSemaine1);
    DECLARE @Fin1 DATE = DATEADD(DAY, 6, @Debut1);
    DECLARE @Debut2 DATE = DATEADD(DAY, -DATEPART(WEEKDAY, @DateSemaine2) + 2, @DateSemaine2);
    DECLARE @Fin2 DATE = DATEADD(DAY, 6, @Debut2);
    
    SELECT
        'Semaine 1' AS Semaine,
        COUNT(r.Id) AS TotalReservations,
        COUNT(DISTINCT r.UtilisateurId) AS NombreEtudiants,
        AVG(CAST(m.NombrePlacesTotales - m.NombrePlacesDisponibles AS FLOAT)) AS MoyennePlacesUtilisees
    FROM Menu m
    LEFT JOIN Reservation r ON m.Id = r.MenuId AND r.Statut = 'Confirmee'
    WHERE m.DateMenu BETWEEN @Debut1 AND @Fin1
    
    UNION ALL
    
    SELECT
        'Semaine 2' AS Semaine,
        COUNT(r.Id) AS TotalReservations,
        COUNT(DISTINCT r.UtilisateurId) AS NombreEtudiants,
        AVG(CAST(m.NombrePlacesTotales - m.NombrePlacesDisponibles AS FLOAT)) AS MoyennePlacesUtilisees
    FROM Menu m
    LEFT JOIN Reservation r ON m.Id = r.MenuId AND r.Statut = 'Confirmee'
    WHERE m.DateMenu BETWEEN @Debut2 AND @Fin2;
END
GO

-- ========================================================================================
-- SECTION 4 : PROCÉDURES UTILITAIRES
-- ========================================================================================

-- ========================================================================================
-- PROCÉDURE : SP_Util_ObtenirReservationsUtilisateur
-- Description : Obtient toutes les réservations d'un utilisateur
-- ========================================================================================
CREATE PROCEDURE SP_Util_ObtenirReservationsUtilisateur
    @UtilisateurId INT,
    @Statut NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT
        r.Id,
        r.MenuId,
        m.DateMenu,
        m.PlatPrincipal,
        m.Dessert,
        m.Boisson,
        m.Prix,
        r.Statut,
        r.DateReservation,
        r.DateAnnulation
    FROM Reservation r
    INNER JOIN Menu m ON r.MenuId = m.Id
    WHERE r.UtilisateurId = @UtilisateurId
      AND (@Statut IS NULL OR r.Statut = @Statut)
    ORDER BY m.DateMenu DESC;
END
GO

-- ========================================================================================
-- PROCÉDURE : SP_Menu_ObtenirMenuSemaine
-- Description : Obtient les menus de la semaine courante
-- ========================================================================================
CREATE PROCEDURE SP_Menu_ObtenirMenuSemaine
    @DateDebut DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @DateDebut IS NULL
        SET @DateDebut = CAST(GETDATE() AS DATE);
    
    DECLARE @DateFin DATE = DATEADD(DAY, 6, @DateDebut);
    
    SELECT
        Id,
        DateMenu,
        PlatPrincipal,
        Dessert,
        Boisson,
        Prix,
        NombrePlacesDisponibles,
        NombrePlacesTotales,
        EstActif,
        Description
    FROM Menu
    WHERE DateMenu BETWEEN @DateDebut AND @DateFin
      AND EstActif = 1
    ORDER BY DateMenu;
END
GO

PRINT '✓ Toutes les procédures stockées ont été créées avec succès !';
GO
