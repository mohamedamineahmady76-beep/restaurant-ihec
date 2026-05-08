using System.Text.RegularExpressions;

namespace RestaurantIHEC.Utils.Validators
{
    /// <summary>
    /// Validateur pour les adresses email
    /// </summary>
    public class EmailValidator
    {
        private static readonly Regex EmailRegex = new Regex(
            @"^[^\s@]+@[^\s@]+\.[^\s@]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        /// <summary>
        /// Valide le format d'une adresse email
        /// </summary>
        /// <param name="email">L'adresse email à valider</param>
        /// <returns>true si l'email est valide, false sinon</returns>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return EmailRegex.IsMatch(email);
        }
    }
}
