namespace RestaurantIHEC.BLL
{
    using System;
    using RestaurantIHEC.DAL;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Service d'authentification
    /// Gère la connexion et la session des utilisateurs
    /// </summary>
    public class AuthenticationService
    {
        private readonly UtilisateurRepository utilisateurRepository;
        private static Utilisateur utilisateurEnCours;

        public AuthenticationService()
        {
            this.utilisateurRepository = new UtilisateurRepository();
        }

        /// <summary>
        /// Authentifie un utilisateur
        /// </summary>
        public bool Login(string email, string motDePasse)
        {
            try
            {
                // Validation des paramètres
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(motDePasse))
                {
                    LoggerHelper.LogWarning("Tentative de connexion avec paramètres vides");
                    return false;
                }

                // Validation du format email
                if (!SecurityHelper.IsValidEmail(email))
                {
                    LoggerHelper.LogWarning($"Format email invalide: {email}");
                    return false;
                }

                // Rechercher l'utilisateur
                Utilisateur utilisateur = this.utilisateurRepository.GetByEmail(email);

                if (utilisateur == null)
                {
                    LoggerHelper.LogWarning($"Utilisateur non trouvé: {email}");
                    return false;
                }

                // Hasher le mot de passe fourni et comparer
                string motDePasseHashe = SecurityHelper.HashPassword(motDePasse);

                if (motDePasseHashe != utilisateur.MotDePasse)
                {
                    LoggerHelper.LogWarning($"Mot de passe incorrect pour: {email}");
                    return false;
                }

                // Vérifier que l'utilisateur est actif
                if (!utilisateur.EstActif)
                {
                    LoggerHelper.LogWarning($"Tentative de connexion avec compte inactif: {email}");
                    return false;
                }

                // Définir l'utilisateur en cours
                utilisateurEnCours = utilisateur;

                // Enregistrer la connexion réussie
                LoggerHelper.Log($"Connexion réussie: {utilisateur.GetNomComplet()} ({utilisateur.Role})");

                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de l'authentification", ex);
                return false;
            }
        }

        /// <summary>
        /// Déconnecte l'utilisateur en cours
        /// </summary>
        public void Logout()
        {
            if (utilisateurEnCours != null)
            {
                LoggerHelper.Log($"Déconnexion: {utilisateurEnCours.GetNomComplet()}");
                utilisateurEnCours = null;
            }
        }

        /// <summary>
        /// Récupère l'utilisateur en cours de session
        /// </summary>
        public static Utilisateur GetCurrentUser()
        {
            return utilisateurEnCours;
        }

        /// <summary>
        /// Vérifie si un utilisateur est connecté
        /// </summary>
        public static bool IsLoggedIn()
        {
            return utilisateurEnCours != null;
        }

        /// <summary>
        /// Change le mot de passe d'un utilisateur
        /// </summary>
        public bool ChangePassword(int utilisateurId, string ancienMotDePasse, string nouveauMotDePasse)
        {
            try
            {
                // Valider le nouveau mot de passe
                string erreurs = SecurityHelper.ValidatePasswordStrength(nouveauMotDePasse);
                if (!string.IsNullOrEmpty(erreurs))
                {
                    LoggerHelper.LogWarning($"Mot de passe faible: {erreurs}");
                    return false;
                }

                // Récupérer l'utilisateur
                Utilisateur utilisateur = this.utilisateurRepository.GetById(utilisateurId);
                if (utilisateur == null)
                    return false;

                // Vérifier l'ancien mot de passe
                string ancienHashe = SecurityHelper.HashPassword(ancienMotDePasse);
                if (ancienHashe != utilisateur.MotDePasse)
                {
                    LoggerHelper.LogWarning($"Ancien mot de passe incorrect pour {utilisateur.Email}");
                    return false;
                }

                // Mettre à jour le mot de passe
                utilisateur.MotDePasse = SecurityHelper.HashPassword(nouveauMotDePasse);
                this.utilisateurRepository.Update(utilisateur);

                LoggerHelper.Log($"Mot de passe changé pour {utilisateur.Email}");
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors du changement de mot de passe", ex);
                return false;
            }
        }
    }
}
