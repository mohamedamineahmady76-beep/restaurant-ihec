namespace RestaurantIHEC.BLL
{
    using System;
    using System.Collections.Generic;
    using RestaurantIHEC.DAL;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Service de gestion des réservations
    /// Implémente la logique métier des réservations
    /// </summary>
    public class ReservationService
    {
        private readonly ReservationRepository reservationRepository;
        private readonly MenuRepository menuRepository;
        private readonly UtilisateurRepository utilisateurRepository;

        public ReservationService()
        {
            this.reservationRepository = new ReservationRepository();
            this.menuRepository = new MenuRepository();
            this.utilisateurRepository = new UtilisateurRepository();
        }

        /// <summary>
        /// Réserve un repas pour un étudiant
        /// </summary>
        public ReservationResult ReserverRepas(int utilisateurId, int menuId)
        {
            try
            {
                // Vérifier que l'utilisateur existe et est un étudiant
                Utilisateur utilisateur = this.utilisateurRepository.GetById(utilisateurId);
                if (utilisateur == null)
                    return new ReservationResult { Success = false, Message = "Utilisateur non trouvé" };

                if (!utilisateur.IsEtudiant())
                    return new ReservationResult { Success = false, Message = "Seuls les étudiants peuvent réserver" };

                // Vérifier que le menu existe
                Menu menu = this.menuRepository.GetById(menuId);
                if (menu == null)
                    return new ReservationResult { Success = false, Message = "Menu non trouvé" };

                // Vérifier que le menu est actif
                if (!menu.EstActif)
                    return new ReservationResult { Success = false, Message = "Ce menu n'est pas disponible" };

                // Vérifier les places disponibles
                if (!menu.HasPlacesDisponibles())
                    return new ReservationResult { Success = false, Message = "Aucune place disponible pour ce menu" };

                // Créer la réservation via le repository
                // La procédure stockée gère toutes les vérifications métier
                int reservationId = this.reservationRepository.Create(utilisateurId, menuId);

                if (reservationId > 0)
                {
                    LoggerHelper.Log($"Réservation créée - ID: {reservationId}, Utilisateur: {utilisateur.GetNomComplet()}, Menu: {menu.DateMenu:dd/MM/yyyy}");
                    return new ReservationResult { Success = true, Message = "Réservation confirmée", ReservationId = reservationId };
                }

                return new ReservationResult { Success = false, Message = "Erreur lors de la création de la réservation" };
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la réservation d'un repas", ex);
                return new ReservationResult { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// Annule une réservation
        /// </summary>
        public ReservationResult AnnulerReservation(int reservationId, int utilisateurId)
        {
            try
            {
                // Récupérer la réservation
                Reservation reservation = this.reservationRepository.GetById(reservationId);
                if (reservation == null)
                    return new ReservationResult { Success = false, Message = "Réservation non trouvée" };

                // Vérifier que la réservation appartient à l'utilisateur
                if (reservation.UtilisateurId != utilisateurId)
                    return new ReservationResult { Success = false, Message = "Vous ne pouvez pas annuler cette réservation" };

                // Vérifier que la réservation est confirmée
                if (reservation.Statut != "Confirmee")
                    return new ReservationResult { Success = false, Message = "Cette réservation ne peut pas être annulée" };

                // Vérifier le délai d'annulation (24h avant)
                if (reservation.Menu != null && reservation.GetJoursAvantReservation() <= 0)
                    return new ReservationResult { Success = false, Message = "Délai d'annulation dépassé (24h minimum avant le repas)" };

                // Annuler via le repository
                this.reservationRepository.Cancel(reservationId, utilisateurId);

                LoggerHelper.Log($"Réservation annulée - ID: {reservationId}");
                return new ReservationResult { Success = true, Message = "Réservation annulée avec succès" };
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de l'annulation d'une réservation", ex);
                return new ReservationResult { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// Récupère l'historique des réservations d'un étudiant
        /// </summary>
        public List<Reservation> GetHistoriqueEtudiant(int utilisateurId)
        {
            try
            {
                return this.reservationRepository.GetByUtilisateur(utilisateurId);
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération de l'historique", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère les réservations confirmées du jour
        /// </summary>
        public List<Reservation> GetReservationsDuJour()
        {
            try
            {
                return this.reservationRepository.GetDayReservations(DateTime.Now);
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des réservations du jour", ex);
                throw;
            }
        }
    }

    /// <summary>
    /// Classe de résultat pour les opérations de réservation
    /// </summary>
    public class ReservationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ReservationId { get; set; }
    }
}
