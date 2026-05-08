using System;
using System.Windows;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Models;

namespace RestaurantIHEC.Dialogs
{
    public partial class ModifierMenuDialog : Window
    {
        private readonly MenuService _menuService = new MenuService();
        private Menu _menu;

        public ModifierMenuDialog(Menu menu)
        {
            InitializeComponent();
            _menu = menu;
            LoadData();
        }

        private void LoadData()
        {
            if (_menu != null)
            {
                PlatPrincipalTextBox.Text = _menu.PlatPrincipal;
                DessertTextBox.Text = _menu.Dessert;
                BoissonTextBox.Text = _menu.Boisson;
                PrixTextBox.Text = _menu.Prix.ToString("F2");
                PlacesTextBox.Text = _menu.NombrePlacesDisponibles.ToString();
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(PlatPrincipalTextBox.Text))
            {
                MessageBox.Show("Le plat principal est requis", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PrixTextBox.Text, out decimal prix) || prix <= 0)
            {
                MessageBox.Show("Le prix doit être un nombre positif", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(PlacesTextBox.Text, out int places) || places < 0)
            {
                MessageBox.Show("Le nombre de places doit être un nombre positif", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _menu.PlatPrincipal = PlatPrincipalTextBox.Text;
                _menu.Dessert = DessertTextBox.Text;
                _menu.Boisson = BoissonTextBox.Text;
                _menu.Prix = prix;
                _menu.NombrePlacesDisponibles = places;

                _menuService.Modifier(_menu);

                MessageBox.Show("Menu modifié avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
