using System;
using System.Windows;
using RestaurantIHEC.BLL;

namespace RestaurantIHEC.Dialogs
{
    public partial class AjouterMenuDialog : Window
    {
        private readonly MenuService _menuService = new MenuService();

        public AjouterMenuDialog()
        {
            InitializeComponent();
            DatePicker.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (!DatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("La date est requise", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PlatPrincipalTextBox.Text))
            {
                MessageBox.Show("Le plat principal est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DessertTextBox.Text))
            {
                MessageBox.Show("Le dessert est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(BoissonTextBox.Text))
            {
                MessageBox.Show("La boisson est requise", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PrixTextBox.Text, out decimal prix) || prix <= 0)
            {
                MessageBox.Show("Le prix doit être un nombre positif", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var result = _menuService.Creer(
                    DatePicker.SelectedDate.Value,
                    PlatPrincipalTextBox.Text,
                    DessertTextBox.Text,
                    BoissonTextBox.Text,
                    prix,
                    100  // Places par défaut
                );

                if (result.Success)
                {
                    MessageBox.Show("Menu créé avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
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
