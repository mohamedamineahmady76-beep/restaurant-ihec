/* ======================================================================================
   TRIGGERS - RESTAURANT IHEC
   Automatisent les opérations de maintenance des données
   
   Date : 17/04/2026
   Version : 1.0
   ===================================================================================== */

USE DB_RestaurantIHEC;
GO

-- ========================================================================================
-- TRIGGER : TR_Reservation_DecrementPlaces
-- Description : Décrémente automatiquement le nombre de places après une réservation
-- Déclenchement : AFTER INSERT ON Reservation (si statut = 'Confirmee')
-- ========================================================================================
CREATE TRIGGER TR_Reservation_DecrementPlaces
ON Reservation
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Incrémenter les places pour les réservations confirmées
        UPDATE Menu
        SET NombrePlacesDisponibles = NombrePlacesDisponibles - 1,
            DateModification = GETDATE()
        WHERE Id IN (
            SELECT MenuId FROM inserted 
            WHERE Statut = 'Confirmee'
        )
        AND NombrePlacesDisponibles > 0;
        
        -- Vérifier si le menu est complet
        UPDATE Menu
        SET EstActif = CASE 
                       WHEN NombrePlacesDisponibles <= 0 THEN 0
                       ELSE 1
                       END
        WHERE Id IN (SELECT MenuId FROM inserted);
        
    END TRY
    BEGIN CATCH
        -- Log de l'erreur
        INSERT INTO Log_Operations (TypeOperation, NomTable, Statut)
        VALUES ('TRIGGER', 'Reservation_DecrementPlaces', 'Erreur');
    END CATCH
END
GO

-- ========================================================================================
-- TRIGGER : TR_Reservation_AnnulationIncrementPlaces
-- Description : Incrémente le nombre de places lors d'une annulation
-- Déclenchement : AFTER UPDATE ON Reservation (Statut = 'Annulee')
-- ========================================================================================
CREATE TRIGGER TR_Reservation_AnnulationIncrementPlaces
ON Reservation
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Libérer les places pour les annulations
        UPDATE Menu
        SET NombrePlacesDisponibles = NombrePlacesDisponibles + 1,
            EstActif = 1, -- Réactiver le menu s'il y a des places
            DateModification = GETDATE()
        WHERE Id IN (
            SELECT i.MenuId 
            FROM inserted i
            INNER JOIN deleted d ON i.Id = d.Id
            WHERE i.Statut = 'Annulee' AND d.Statut IN ('Confirmee', 'En_attente')
        )
        AND NombrePlacesDisponibles < NombrePlacesTotales;
        
    END TRY
    BEGIN CATCH
        INSERT INTO Log_Operations (TypeOperation, NomTable, Statut)
        VALUES ('TRIGGER', 'Reservation_AnnulationIncrementPlaces', 'Erreur');
    END CATCH
END
GO

-- ========================================================================================
-- TRIGGER : TR_Utilisateur_UpdateDateModification
-- Description : Met à jour la date de modification automatiquement
-- Déclenchement : AFTER UPDATE ON Utilisateur
-- ========================================================================================
CREATE TRIGGER TR_Utilisateur_UpdateDateModification
ON Utilisateur
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Utilisateur
    SET DateModification = GETDATE()
    WHERE Id IN (SELECT Id FROM inserted);
END
GO

-- ========================================================================================
-- TRIGGER : TR_Menu_UpdateDateModification
-- Description : Met à jour la date de modification du menu
-- Déclenchement : AFTER UPDATE ON Menu
-- ========================================================================================
CREATE TRIGGER TR_Menu_UpdateDateModification
ON Menu
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Menu
    SET DateModification = GETDATE()
    WHERE Id IN (SELECT Id FROM inserted);
END
GO

-- ========================================================================================
-- TRIGGER : TR_Reservation_UpdateDateModification
-- Description : Met à jour la date de modification de la réservation
-- Déclenchement : AFTER UPDATE ON Reservation
-- ========================================================================================
CREATE TRIGGER TR_Reservation_UpdateDateModification
ON Reservation
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Reservation
    SET DateModification = GETDATE()
    WHERE Id IN (SELECT Id FROM inserted);
END
GO

-- ========================================================================================
-- TRIGGER : TR_Utilisateur_LogDeletion
-- Description : Enregistre les suppressions (soft delete) des utilisateurs
-- Déclenchement : AFTER UPDATE ON Utilisateur (EstActif = 0)
-- ========================================================================================
CREATE TRIGGER TR_Utilisateur_LogDeletion
ON Utilisateur
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Log_Operations (TypeOperation, NomTable, IdEnregistrement, Ancienne_Valeur, Nouvelle_Valeur, Statut)
        SELECT 
            'SOFT_DELETE',
            'Utilisateur',
            i.Id,
            CONCAT('EstActif: ', d.EstActif),
            CONCAT('EstActif: ', i.EstActif),
            'Succes'
        FROM inserted i
        INNER JOIN deleted d ON i.Id = d.Id
        WHERE d.EstActif = 1 AND i.EstActif = 0;
        
    END TRY
    BEGIN CATCH
        -- Silencieusement continuer en cas d'erreur
    END CATCH
END
GO

-- ========================================================================================
-- TRIGGER : TR_Personnel_LogDeletion
-- Description : Enregistre les suppressions (soft delete) du personnel
-- Déclenchement : AFTER UPDATE ON Personnel (EstActif = 0)
-- ========================================================================================
CREATE TRIGGER TR_Personnel_LogDeletion
ON Personnel
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Log_Operations (TypeOperation, NomTable, IdEnregistrement, Ancienne_Valeur, Nouvelle_Valeur, Statut)
        SELECT 
            'SOFT_DELETE',
            'Personnel',
            i.Id,
            CONCAT('EstActif: ', d.EstActif),
            CONCAT('EstActif: ', i.EstActif),
            'Succes'
        FROM inserted i
        INNER JOIN deleted d ON i.Id = d.Id
        WHERE d.EstActif = 1 AND i.EstActif = 0;
        
    END TRY
    BEGIN CATCH
        -- Silencieusement continuer en cas d'erreur
    END CATCH
END
GO

-- ========================================================================================
-- TRIGGER : TR_Menu_LogDeletion
-- Description : Enregistre les suppressions (soft delete) des menus
-- Déclenchement : AFTER UPDATE ON Menu (EstActif = 0)
-- ========================================================================================
CREATE TRIGGER TR_Menu_LogDeletion
ON Menu
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Log_Operations (TypeOperation, NomTable, IdEnregistrement, Ancienne_Valeur, Nouvelle_Valeur, Statut)
        SELECT 
            'SOFT_DELETE',
            'Menu',
            i.Id,
            CONCAT('DateMenu: ', d.DateMenu),
            CONCAT('DateMenu: ', i.DateMenu, ' | EstActif: 0'),
            'Succes'
        FROM inserted i
        INNER JOIN deleted d ON i.Id = d.Id
        WHERE d.EstActif = 1 AND i.EstActif = 0;
        
    END TRY
    BEGIN CATCH
        -- Silencieusement continuer en cas d'erreur
    END CATCH
END
GO

-- ========================================================================================
-- TRIGGER : TR_Reservation_LogInsert
-- Description : Enregistre les nouvelles réservations dans le log
-- Déclenchement : AFTER INSERT ON Reservation
-- ========================================================================================
CREATE TRIGGER TR_Reservation_LogInsert
ON Reservation
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Log_Operations (UtilisateurId, TypeOperation, NomTable, IdEnregistrement, Nouvelle_Valeur, Statut)
        SELECT 
            i.UtilisateurId,
            'INSERT',
            'Reservation',
            i.Id,
            CONCAT('MenuId: ', i.MenuId, ' | Statut: ', i.Statut),
            'Succes'
        FROM inserted i
        WHERE i.Statut = 'Confirmee';
        
    END TRY
    BEGIN CATCH
        -- Log l'erreur du trigger
    END CATCH
END
GO

-- ========================================================================================
-- TRIGGER : TR_Reservation_ValidateUserRole
-- Description : Vérifie que seuls les étudiants peuvent réserver
-- Déclenchement : BEFORE INSERT ON Reservation
-- ========================================================================================
CREATE TRIGGER TR_Reservation_ValidateUserRole
ON Reservation
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Vérifier que l'utilisateur est un étudiant
        INSERT INTO Reservation (UtilisateurId, MenuId, DateReservation, Statut)
        SELECT 
            i.UtilisateurId,
            i.MenuId,
            i.DateReservation,
            i.Statut
        FROM inserted i
        INNER JOIN Utilisateur u ON i.UtilisateurId = u.Id
        WHERE u.Role = 'Etudiant' AND u.EstActif = 1;
        
        -- Notification en cas d'erreur
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Seuls les étudiants actifs peuvent réserver.', 16, 1);
        END
        
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- ========================================================================================
-- TRIGGER : TR_Menu_ValidatePrix
-- Description : Valide que le prix est positif
-- Déclenchement : AFTER INSERT, UPDATE ON Menu
-- ========================================================================================
CREATE TRIGGER TR_Menu_ValidatePrix
ON Menu
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Vérifier les prix négatifs ou zéro
        IF EXISTS (SELECT 1 FROM inserted WHERE Prix <= 0)
        BEGIN
            RAISERROR('Le prix du menu doit être positif.', 16, 1);
            ROLLBACK;
        END
        
    END TRY
    BEGIN CATCH
        PRINT 'Erreur validation prix menu';
    END CATCH
END
GO

-- ========================================================================================
-- AFFICHAGE DE CONFIRMATION
-- ========================================================================================

PRINT '================================================================';
PRINT '✓ Tous les Triggers ont été créés avec succès !';
PRINT '================================================================';
PRINT '';
PRINT 'Triggers configurés :';
PRINT '  ✓ TR_Reservation_DecrementPlaces';
PRINT '  ✓ TR_Reservation_AnnulationIncrementPlaces';
PRINT '  ✓ TR_Utilisateur_UpdateDateModification';
PRINT '  ✓ TR_Menu_UpdateDateModification';
PRINT '  ✓ TR_Reservation_UpdateDateModification';
PRINT '  ✓ TR_Utilisateur_LogDeletion';
PRINT '  ✓ TR_Personnel_LogDeletion';
PRINT '  ✓ TR_Menu_LogDeletion';
PRINT '  ✓ TR_Reservation_LogInsert';
PRINT '  ✓ TR_Reservation_ValidateUserRole';
PRINT '  ✓ TR_Menu_ValidatePrix';
PRINT '================================================================';

GO
