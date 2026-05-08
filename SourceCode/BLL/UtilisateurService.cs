namespace RestaurantIHEC.BLL
{
    using System;
    using System.Collections.Generic;
    using RestaurantIHEC.DAL;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Service de gestion des utilisateurs
    /// </summary>
    public class UtilisateurService
    {
        private readonly UtilisateurRepository utilisateurRepository;

        public UtilisateurService()
        {
            this.utilisateurRepository = new UtilisateurRepository();
        }

        /// <summary>
        /// Crée un nouvel utilisateur
        /// </summary>
        public UtilisateurResult CreateUtilisateur(string nom, string prenom, string email, string motDePasse, string role)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom) || 
                    string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(motDePasse))
                {
                    return new UtilisateurResult { Success = false, Message = "Tous les champs sont obligatoires" };
                }

                if (!SecurityHelper.IsValidEmail(email))
                {
                    return new UtilisateurResult { Success = false, Message = "Email invalide" };
                }

                // Vérifier l'unicité de l'email
                Utilisateur existant = this.utilisateurRepository.GetByEmail(email);
                if (existant != null)
                {
                    return new UtilisateurResult { Success = false, Message = "Cet email est déjà utilisé" };
                }

                // Hasher le mot de passe
                string motDePasseHashe = SecurityHelper.HashPassword(motDePasse);

                Utilisateur utilisateur = new Utilisateur
                {
                    Nom = nom,
                    Prenom = prenom,
                    Email = email,
                    MotDePasse = motDePasseHashe,
                    Role = role,
                    EstActif = true,
                    DateCreation = DateTime.Now,
                    DateModification = DateTime.Now
                };

                int id = this.utilisateurRepository.Create(utilisateur);

                if (id > 0)
                {
                    LoggerHelper.Log($"Utilisateur créé - {utilisateur.GetNomComplet()} ({role})");
                    return new UtilisateurResult { Success = true, Message = "Utilisateur créé avec succès", UserId = id };
                }

                return new UtilisateurResult { Success = false, Message = "Erreur lors de la création" };
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la création d'utilisateur", ex);
                return new UtilisateurResult { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// Récupère un utilisateur par ID
        /// </summary>
        public Utilisateur GetUtilisateur(int id)
        {
            try
            {
                return this.utilisateurRepository.GetById(id);
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération d'utilisateur", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère tous les utilisateurs
        /// </summary>
        public List<Utilisateur> GetAll()
        {
            try
            {
                return this.utilisateurRepository.GetAll();
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des utilisateurs", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère les utilisateurs par rôle
        /// </summary>
        public List<Utilisateur> GetByRole(string role)
        {
            try
            {
                return this.utilisateurRepository.GetByRole(role);
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des utilisateurs par rôle", ex);
                throw;
            }
        }

        /// <summary>
        /// Modifie un utilisateur
        /// </summary>
        public UtilisateurResult UpdateUtilisateur(int id, string nom, string prenom, string email, string role)
        {
            try
            {
                Utilisateur utilisateur = this.utilisateurRepository.GetById(id);
                if (utilisateur == null)
                    return new UtilisateurResult { Success = false, Message = "Utilisateur non trouvé" };

                utilisateur.Nom = nom;
                utilisateur.Prenom = prenom;
                utilisateur.Email = email;
                utilisateur.Role = role;
                utilisateur.DateModification = DateTime.Now;

                this.utilisateurRepository.Update(utilisateur);
                LoggerHelper.Log($"Utilisateur modifié - {utilisateur.GetNomComplet()}");
                return new UtilisateurResult { Success = true, Message = "Utilisateur modifié" };
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la modification d'utilisateur", ex);
                return new UtilisateurResult { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// Supprime (soft delete) un utilisateur
        /// </summary>
        public bool DeleteUtilisateur(int id)
        {
            try
            {
                this.utilisateurRepository.Delete(id);
                LoggerHelper.Log($"Utilisateur supprimé (ID: {id})");
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la suppression d'utilisateur", ex);
                return false;
            }
        }
    }

    /// <summary>
    /// Classe de résultat pour les opérations sur utilisateurs
    /// </summary>
    public class UtilisateurResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int UserId { get; set; }
    }
}
