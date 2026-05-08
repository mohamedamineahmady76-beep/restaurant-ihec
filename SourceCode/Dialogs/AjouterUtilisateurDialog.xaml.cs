using System;
using System.Windows;
using RestaurantIHEC.BLL;

namespace RestaurantIHEC.Dialogs
{
    /// <summary>
    /// Logique d'interaction pour AjouterUtilisateurDialog.xaml
    /// </summary>
    public partial class AjouterUtilisateurDialog : Window
    {
        private readonly UtilisateurService _utilisateurService = new UtilisateurService();

        public AjouterUtilisateurDialog()
        {
            InitializeComponent();
            RoleComboBox.SelectedIndex = 0;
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

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("L'email est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string password = RestaurantIHEC.Utils.SecurityHelper.GenerateTemporaryPassword();
                
                var result = _utilisateurService.Creer(
                    PrenomTextBox.Text,
                    NomTextBox.Text,
                    EmailTextBox.Text,
                    password,
                    ((System.Windows.Controls.ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString()
                );

                if (result.Success)
                {
                    MessageBox.Show($"Utilisateur créé avec succès!\nPassword temporaire: {password}\nID: {result.UserId}",
                        "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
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
                MessageBox.Show($"Erreur lors de la création: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
