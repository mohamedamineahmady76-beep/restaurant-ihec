namespace RestaurantIHEC.Models
{
    using System;

    /// <summary>
    /// Classe modèle pour l'entité Menu
    /// Représente un menu journalier au restaurant
    /// </summary>
    public class Menu
    {
        /// <summary>
        /// Identifiant unique du menu
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Date du menu (jour unique)
        /// </summary>
        public DateTime DateMenu { get; set; }

        /// <summary>
        /// Plat principal du menu
        /// </summary>
        public string PlatPrincipal { get; set; }

        /// <summary>
        /// Dessert proposé
        /// </summary>
        public string Dessert { get; set; }

        /// <summary>
        /// Boisson incluse
        /// </summary>
        public string Boisson { get; set; }

        /// <summary>
        /// Prix du menu en dinars
        /// </summary>
        public decimal Prix { get; set; }

        /// <summary>
        /// Nombre de places disponibles restantes
        /// </summary>
        public int NombrePlacesDisponibles { get; set; }

        /// <summary>
        /// Nombre total de places (capacité)
        /// </summary>
        public int NombrePlacesTotales { get; set; }

        /// <summary>
        /// Indique si le menu est actif
        /// </summary>
        public bool EstActif { get; set; }

        /// <summary>
        /// Description optionnelle du menu
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Date de création
        /// </summary>
        public DateTime DateCreation { get; set; }

        /// <summary>
        /// Date de dernière modification
        /// </summary>
        public DateTime DateModification { get; set; }

        /// <summary>
        /// Vérifie si des places sont disponibles
        /// </summary>
        public bool HasPlacesDisponibles()
        {
            return this.NombrePlacesDisponibles > 0;
        }

        /// <summary>
        /// Calcule le taux de remplissage en pourcentage
        /// </summary>
        public decimal GetTauxRemplissage()
        {
            if (this.NombrePlacesTotales == 0) return 0;
            decimal placesUtilisees = this.NombrePlacesTotales - this.NombrePlacesDisponibles;
            return (placesUtilisees / this.NombrePlacesTotales) * 100;
        }

        /// <summary>
        /// Récupère le jour de la semaine
        /// </summary>
        public string GetJourSemaine()
        {
            return this.DateMenu.ToString("dddd", new System.Globalization.CultureInfo("fr-FR"));
        }

        /// <summary>
        /// Formattage pour affichage
        /// </summary>
        public override string ToString()
        {
            return $"{this.DateMenu:dd/MM/yyyy} - {this.PlatPrincipal} ({this.NombrePlacesDisponibles}/{this.NombrePlacesTotales} places)";
        }
    }
}
