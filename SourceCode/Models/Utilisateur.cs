namespace RestaurantIHEC.Models
{
    using System;

    /// <summary>
    /// Classe modèle pour l'entité Utilisateur
    /// Représente un utilisateur de l'application (Admin, Personnel, Étudiant)
    /// </summary>
    public class Utilisateur
    {
        /// <summary>
        /// Identifiant unique de l'utilisateur
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nom de l'utilisateur
        /// </summary>
        public string Nom { get; set; }

        /// <summary>
        /// Prénom de l'utilisateur
        /// </summary>
        public string Prenom { get; set; }

        /// <summary>
        /// Email unique - utilisé pour l'authentification
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Mot de passe hachérisé (BCrypt)
        /// </summary>
        public string MotDePasse { get; set; }

        /// <summary>
        /// Rôle de l'utilisateur : Admin, Personnel, Etudiant
        /// </summary>
        public string Role { get; set; }

        /// <summary>
        /// Date de création du compte
        /// </summary>
        public DateTime DateCreation { get; set; }

        /// <summary>
        /// Date de dernier modification
        /// </summary>
        public DateTime DateModification { get; set; }

        /// <summary>
        /// Indique si l'utilisateur est actif (soft delete)
        /// </summary>
        public bool EstActif { get; set; }

        /// <summary>
        /// Retourne le nom complet de l'utilisateur
        /// </summary>
        public string NomComplet => $"{this.Prenom} {this.Nom}";

        /// <summary>
        /// Retourne le nom complet de l'utilisateur
        /// </summary>
        public string GetNomComplet()
        {
            return this.NomComplet;
        }

        /// <summary>
        /// Vérifie si l'utilisateur a un rôle spécifique
        /// </summary>
        public bool HasRole(string role)
        {
            return this.Role == role;
        }

        /// <summary>
        /// Vérifie si l'utilisateur est administrateur
        /// </summary>
        public bool IsAdmin()
        {
            return this.Role == "Admin";
        }

        /// <summary>
        /// Vérifie si l'utilisateur est un étudiant
        /// </summary>
        public bool IsEtudiant()
        {
            return this.Role == "Etudiant";
        }

        /// <summary>
        /// Vérifie si l'utilisateur est personnel
        /// </summary>
        public bool IsPersonnel()
        {
            return this.Role == "Personnel";
        }

        public override string ToString()
        {
            return $"{this.GetNomComplet()} ({this.Role})";
        }
    }
}
