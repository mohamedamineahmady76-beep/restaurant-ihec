namespace RestaurantIHEC.Models
{
    using System;

    /// <summary>
    /// Énumération pour les statuts de réservation
    /// </summary>
    public enum StatutReservation
    {
        Confirmee,
        Annulee,
        En_attente
    }

    /// <summary>
    /// Classe modèle pour l'entité Reservation
    /// Représente une réservation de repas par un étudiant
    /// </summary>
    public class Reservation
    {
        /// <summary>
        /// Identifiant unique de la réservation
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ID de l'utilisateur (étudiant) qui a fait la réservation
        /// </summary>
        public int UtilisateurId { get; set; }

        /// <summary>
        /// Navigation property vers l'utilisateur
        /// </summary>
        public Utilisateur Utilisateur { get; set; }

        /// <summary>
        /// ID du menu réservé
        /// </summary>
        public int MenuId { get; set; }

        /// <summary>
        /// Navigation property vers le menu
        /// </summary>
        public Menu Menu { get; set; }

        /// <summary>
        /// Date et heure de création de la réservation
        /// </summary>
        public DateTime DateReservation { get; set; }

        /// <summary>
        /// Statut de la réservation (Confirmee, Annulee, En_attente)
        /// </summary>
        public string Statut { get; set; }

        /// <summary>
        /// Date d'annulation (si applicable)
        /// </summary>
        public DateTime? DateAnnulation { get; set; }

        /// <summary>
        /// Commentaire optionnel (allergies, préférences, etc.)
        /// </summary>
        public string Commentaire { get; set; }

        /// <summary>
        /// Date de création
        /// </summary>
        public DateTime DateCreation { get; set; }

        /// <summary>
        /// Date de dernière modification
        /// </summary>
        public DateTime DateModification { get; set; }

        /// <summary>
        /// Vérifie si la réservation est confirmée
        /// </summary>
        public bool IsConfirmee()
        {
            return this.Statut == StatutReservation.Confirmee.ToString();
        }

        /// <summary>
        /// Vérifie si la réservation est annulée
        /// </summary>
        public bool IsAnnulee()
        {
            return this.Statut == StatutReservation.Annulee.ToString();
        }

        /// <summary>
        /// Calcule le nombre de jours avant la réservation
        /// </summary>
        public int GetJoursAvantReservation()
        {
            if (this.Menu == null) return 0;
            return (int)(this.Menu.DateMenu - DateTime.Now).TotalDays;
        }

        /// <summary>
        /// Vérifie si la réservation peut être annulée (délai de 24h)
        /// </summary>
        public bool PeutEtreAnnulee()
        {
            if (this.Menu == null) return false;
            return this.GetJoursAvantReservation() > 0 && this.IsConfirmee();
        }

        /// <summary>
        /// Formattage pour affichage
        /// </summary>
        public override string ToString()
        {
            string nom = this.Utilisateur != null ? this.Utilisateur.GetNomComplet() : "Inconnu";
            string plat = this.Menu != null ? this.Menu.PlatPrincipal : "Menu supprimé";
            return $"{nom} - {plat} ({this.Statut})";
        }
    }
}
