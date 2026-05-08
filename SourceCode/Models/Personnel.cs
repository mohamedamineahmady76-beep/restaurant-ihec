namespace RestaurantIHEC.Models
{
    using System;

    /// <summary>
    /// Classe modèle pour l'entité Personnel
    /// Représente un employé du restaurant
    /// </summary>
    public class Personnel
    {
        /// <summary>
        /// Identifiant unique du personnel
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom du personnel
        /// </summary>
        public string Nom { get; set; }

        /// <summary>
        /// Prénom du personnel
        /// </summary>
        public string Prenom { get; set; }

        /// <summary>
        /// Poste/fonction (Chef Cuisinier, Serveur, etc.)
        /// </summary>
        public string Poste { get; set; }

        /// <summary>
        /// Numéro de téléphone
        /// </summary>
        public string Telephone { get; set; }

        /// <summary>
        /// Email professionnel
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Date d'embauche
        /// </summary>
        public DateTime DateEmbauche { get; set; }

        /// <summary>
        /// Indique si le personnel est actif
        /// </summary>
        public bool EstActif { get; set; }

        /// <summary>
        /// Date de création du dossier
        /// </summary>
        public DateTime DateCreation { get; set; }

        /// <summary>
        /// Date de dernière modification
        /// </summary>
        public DateTime DateModification { get; set; }

        /// <summary>
        /// Retourne le nom complet du personnel
        /// </summary>
        public string GetNomComplet()
        {
            return $"{this.Prenom} {this.Nom}";
        }

        /// <summary>
        /// Calcule l'ancienneté en années
        /// </summary>
        public int GetAnciennete()
        {
            return DateTime.Now.Year - this.DateEmbauche.Year;
        }

        /// <summary>
        /// Formattage pour affichage
        /// </summary>
        public override string ToString()
        {
            return $"{this.GetNomComplet()} - {this.Poste}";
        }
    }
}
