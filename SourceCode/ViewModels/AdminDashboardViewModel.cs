using System;
using System.Windows;
using System.Windows.Input;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Utils;
using RestaurantIHEC.UserControls;
using RestaurantIHEC.Views;

namespace RestaurantIHEC.ViewModels
{
    /// <summary>
    /// ViewModel pour le Dashboard Administrateur
    /// Gère la navigation entre les différents modules d'administration
    /// </summary>
    public class AdminDashboardViewModel : BaseViewModel
    {
        private object _currentView;
        private int _totalUtilisateurs;
        private int _totalReservationsAujourdhui;
        private int _menusActifs;
        private decimal _tauxRemplissageMoyen;

        public object CurrentView
        {
            get => _currentView;
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }

        public int TotalUtilisateurs
        {
            get => _totalUtilisateurs;
            set
            {
                _totalUtilisateurs = value;
                OnPropertyChanged(nameof(TotalUtilisateurs));
            }
        }

        public int TotalReservationsAujourdhui
        {
            get => _totalReservationsAujourdhui;
            set
            {
                _totalReservationsAujourdhui = value;
                OnPropertyChanged(nameof(TotalReservationsAujourdhui));
            }
        }

        public int MenusActifs
        {
            get => _menusActifs;
            set
            {
                _menusActifs = value;
                OnPropertyChanged(nameof(MenusActifs));
            }
        }

        public decimal TauxRemplissageMoyen
        {
            get => _tauxRemplissageMoyen;
            set
            {
                _tauxRemplissageMoyen = value;
                OnPropertyChanged(nameof(TauxRemplissageMoyen));
            }
        }

        public ICommand NavigateUtilisateurs { get; }
        public ICommand NavigatePersonnel { get; }
        public ICommand NavigateMenus { get; }
        public ICommand NavigateStatistiques { get; }
        public ICommand LogoutCommand { get; }

        public AdminDashboardViewModel()
        {
            NavigateUtilisateurs = new RelayCommand(ExecuteNavigateUtilisateurs);
            NavigatePersonnel = new RelayCommand(ExecuteNavigatePersonnel);
            NavigateMenus = new RelayCommand(ExecuteNavigateMenus);
            NavigateStatistiques = new RelayCommand(ExecuteNavigateStatistiques);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            // Charger la vue par défaut
            ExecuteNavigateUtilisateurs(null);
            
            // Charger les statistiques
            LoadStatistics();
        }

        private void ExecuteNavigateUtilisateurs(object parameter)
        {
            CurrentView = new GestionUtilisateursControl();
        }

        private void ExecuteNavigatePersonnel(object parameter)
        {
            CurrentView = new GestionPersonnelControl();
        }

        private void ExecuteNavigateMenus(object parameter)
        {
            CurrentView = new GestionMenusControl();
        }

        private void ExecuteNavigateStatistiques(object parameter)
        {
            CurrentView = new StatistiquesControl();
        }

        private void ExecuteLogout(object parameter)
        {
            // Fermer l'application et retourner au login
            App.CurrentUser = null;
            
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
                mainWindow.Close();

            // Rouvrir la fenêtre de login
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }

        private void LoadStatistics()
        {
            try
            {
                // Charger les statistiques depuis les services
                var utilisateurService = new UtilisateurService();
                var menuService = new MenuService();
                var reservationService = new ReservationService();

                TotalUtilisateurs = utilisateurService.ObtenirTous().Count;
                MenusActifs = menuService.ObtenirMenusActuels().Count;
                
                // TODO: Charger réservations du jour et taux remplissage
                TotalReservationsAujourdhui = 0;
                TauxRemplissageMoyen = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des statistiques: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Rafraîchit toutes les statistiques
        /// </summary>
        public void RefreshStatistics()
        {
            LoadStatistics();
        }
    }
}
