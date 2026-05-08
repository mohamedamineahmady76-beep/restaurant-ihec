using System;
using System.Windows;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Models;

namespace RestaurantIHEC.Dialogs
{
    /// <summary>
    /// Logique d'interaction pour ModifierUtilisateurDialog.xaml
    /// </summary>
    public partial class ModifierUtilisateurDialog : Window
    {
        private readonly UtilisateurService _utilisateurService = new UtilisateurService();
        private Utilisateur _utilisateur;

        public ModifierUtilisateurDialog(Utilisateur utilisateur)
        {
            InitializeComponent();
            this.Height = 600;
            _utilisateur = utilisateur;
            LoadData();
        }

        private void LoadData()
        {
            if (_utilisateur != null)
            {
                IdTextBox.Text = _utilisateur.Id.ToString();
                PrenomTextBox.Text = _utilisateur.Prenom;
                NomTextBox.Text = _utilisateur.Nom;
                EmailTextBox.Text = _utilisateur.Email;
                RoleTextBox.Text = _utilisateur.Role;
                PasswordTextBox.Text = _utilisateur.MotDePasse;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(PrenomTextBox.Text))
            {
                MessageBox.Show("Le prénom est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(NomTextBox.Text))
            {
                MessageBox.Show("Le nom est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _utilisateur.Prenom = PrenomTextBox.Text;
                _utilisateur.Nom = NomTextBox.Text;

                var result = _utilisateurService.Modifier(_utilisateur);

                if (result.Success)
                {
                    MessageBox.Show("Utilisateur modifié avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show($"Erreur: {result.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
