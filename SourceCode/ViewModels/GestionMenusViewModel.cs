using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Models;
using RestaurantIHEC.Dialogs;
using RestaurantIHEC.Utils;

namespace RestaurantIHEC.ViewModels
{
    /// <summary>
    /// ViewModel pour la gestion des menus
    /// </summary>
    public class GestionMenusViewModel : BaseViewModel
    {
        private readonly MenuService _menuService;
        private ObservableCollection<Menu> _menus;
        private Menu _selectedMenu;
        private bool _isLoading;

        public ObservableCollection<Menu> Menus
        {
            get => _menus;
            set
            {
                _menus = value;
                OnPropertyChanged(nameof(Menus));
            }
        }

        public Menu SelectedMenu
        {
            get => _selectedMenu;
            set
            {
                _selectedMenu = value;
                OnPropertyChanged(nameof(SelectedMenu));
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        public GestionMenusViewModel()
        {
            _menuService = new MenuService();
            
            AddCommand = new RelayCommand(ExecuteAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteEdit);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
            RefreshCommand = new RelayCommand(ExecuteRefresh);

            LoadMenus();
        }

        private void LoadMenus()
        {
            try
            {
                IsLoading = true;
                var menus = _menuService.ObtenirMenusActuels();
                Menus = new ObservableCollection<Menu>(menus);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des menus: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteAdd(object parameter)
        {
            var dialog = new AjouterMenuDialog();
            dialog.Owner = Application.Current.MainWindow;
            
            if (dialog.ShowDialog() == true)
            {
                LoadMenus();
            }
        }

        private bool CanExecuteEdit(object parameter)
        {
            return SelectedMenu != null;
        }

        private void ExecuteEdit(object parameter)
        {
            if (SelectedMenu == null)
                return;

            var dialog = new ModifierMenuDialog(SelectedMenu);
            dialog.Owner = Application.Current.MainWindow;
            
            if (dialog.ShowDialog() == true)
            {
                LoadMenus();
            }
        }

        private bool CanExecuteDelete(object parameter)
        {
            return SelectedMenu != null && SelectedMenu.DateMenu >= DateTime.Today;
        }

        private void ExecuteDelete(object parameter)
        {
            if (SelectedMenu == null)
                return;

            var result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer le menu du {SelectedMenu.DateMenu:dd/MM/yyyy} ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _menuService.Supprimer(SelectedMenu.Id);
                    LoadMenus();
                    MessageBox.Show("Menu supprimé avec succès", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la suppression: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExecuteRefresh(object parameter)
        {
            LoadMenus();
        }
    }
}
