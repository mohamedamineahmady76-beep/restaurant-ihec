namespace RestaurantIHEC.Utils
{
    using System;
    using System.Configuration;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Classe utilitaire pour les opérations de sécurité (hachage mots de passe, validation)
    /// </summary>
    public class SecurityHelper
    {
        /// <summary>
        /// Hache un mot de passe en SHA256
        /// </summary>
        /// <param name="password">Mot de passe à hacher</param>
        /// <returns>Mot de passe hachérisé</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Le mot de passe ne peut pas être vide.");
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        /// <summary>
        /// Vérifie si un mot de passe correspond au hash
        /// </summary>
        /// <param name="password">Mot de passe en clair</param>
        /// <param name="hash">Hash à vérifier</param>
        /// <returns>True si le mot de passe est correct</returns>
        public static bool VerifyPassword(string password, string hash)
        {
            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(hash);
        }

        /// <summary>
        /// Valide le format d'une adresse email
        /// </summary>
        /// <param name="email">Email à valider</param>
        /// <returns>True si le format est valide</returns>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Valide la force d'un mot de passe
        /// </summary>
        /// <param name="password">Mot de passe à valider</param>
        /// <returns>Liste des erreurs ou vide si OK</returns>
        public static string ValidatePasswordStrength(string password)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(password))
            {
                errors.AppendLine("Le mot de passe ne peut pas être vide.");
                return errors.ToString();
            }

            if (password.Length < 8)
                errors.AppendLine("Le mot de passe doit avoir au minimum 8 caractères.");

            if (!Regex.IsMatch(password, @"[a-z]"))
                errors.AppendLine("Le mot de passe doit contenir au moins une minuscule.");

            if (!Regex.IsMatch(password, @"[A-Z]"))
                errors.AppendLine("Le mot de passe doit contenir au moins une majuscule.");

            if (!Regex.IsMatch(password, @"[0-9]"))
                errors.AppendLine("Le mot de passe doit contenir au moins un chiffre.");

            if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?\"":{}|<>]"))
                errors.AppendLine("Le mot de passe doit contenir au moins un caractère spécial.");

            return errors.ToString();
        }

        /// <summary>
        /// Génère un mot de passe temporaire sécurisé
        /// </summary>
        /// <returns>Mot de passe temporaire</returns>
        public static string GenerateTemporaryPassword()
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
            StringBuilder password = new StringBuilder();
            Random random = new Random();

            for (int i = 0; i < 12; i++)
            {
                password.Append(validChars[random.Next(validChars.Length)]);
            }

            return password.ToString();
        }
    }

    /// <summary>
    /// Classe utilitaire pour la gestion de la configuration
    /// </summary>
    public class ConfigurationHelper
    {
        /// <summary>
        /// Récupère la chaîne de connexion à la base de données
        /// </summary>
        /// <returns>Chaîne de connexion</returns>
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DB_RestaurantIHEC"]?.ConnectionString 
                ?? throw new ConfigurationErrorsException("Chaîne de connexion 'DB_RestaurantIHEC' non trouvée dans App.config");
        }

        /// <summary>
        /// Récupère une valeur de configuration
        /// </summary>
        /// <param name="key">Clé de configuration</param>
        /// <returns>Valeur ou chaîne vide</returns>
        public static string GetAppSetting(string key)
        {
            return ConfigurationManager.AppSettings[key] ?? string.Empty;
        }

        /// <summary>
        /// Récupère une valeur booléenne de configuration
        /// </summary>
        public static bool GetAppSettingBool(string key)
        {
            string value = GetAppSetting(key);
            return bool.TryParse(value, out bool result) && result;
        }

        /// <summary>
        /// Récupère une valeur entière de configuration
        /// </summary>
        public static int GetAppSettingInt(string key, int defaultValue = 0)
        {
            string value = GetAppSetting(key);
            return int.TryParse(value, out int result) ? result : defaultValue;
        }
    }

    /// <summary>
    /// Classe utilitaire pour les logs
    /// </summary>
    public class LoggerHelper
    {
        private static readonly string LogFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\";

        /// <summary>
        /// Enregistre un message dans un fichier log
        /// </summary>
        public static void Log(string message, string level = "INFO")
        {
            try
            {
                if (!System.IO.Directory.Exists(LogFilePath))
                    System.IO.Directory.CreateDirectory(LogFilePath);

                string fileName = LogFilePath + DateTime.Now.ToString("yyyy-MM-dd") + ".txt";
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

                System.IO.File.AppendAllText(fileName, logMessage + Environment.NewLine);
            }
            catch
            {
                // Silencieux en cas d'erreur lors du logging
            }
        }

        /// <summary>
        /// Enregistre une erreur
        /// </summary>
        public static void LogError(string message, Exception ex = null)
        {
            string fullMessage = ex != null ? $"{message}\n{ex.Message}\n{ex.StackTrace}" : message;
            Log(fullMessage, "ERROR");
        }

        /// <summary>
        /// Enregistre un avertissement
        /// </summary>
        public static void LogWarning(string message)
        {
            Log(message, "WARNING");
        }
    }
}
