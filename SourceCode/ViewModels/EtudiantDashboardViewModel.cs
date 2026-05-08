using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Models;
using RestaurantIHEC.Utils;

namespace RestaurantIHEC.ViewModels
{
    /// <summary>
    /// ViewModel pour le Dashboard Étudiant
    /// Gère les réservations de repas pour les étudiants
    /// </summary>
    public class EtudiantDashboardViewModel : BaseViewModel
    {
        private readonly MenuService _menuService;
        private readonly ReservationService _reservationService;
        private ObservableCollection<Menu> _menusDisponibles;
        private ObservableCollection<Reservation> _mesReservations;
        private Menu _selectedMenu;
        private bool _isLoading;

        public ObservableCollection<Menu> MenusDisponibles
        {
            get => _menusDisponibles;
            set
            {
                _menusDisponibles = value;
                OnPropertyChanged(nameof(MenusDisponibles));
            }
        }

        public ObservableCollection<Reservation> MesReservations
        {
            get => _mesReservations;
            set
            {
                _mesReservations = value;
                OnPropertyChanged(nameof(MesReservations));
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

        public string UserFullName => App.CurrentUser?.GetNomComplet() ?? "Étudiant";

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged(nameof(IsLoading));
            }
        }

        public ICommand ReserverCommand { get; }
        public ICommand AnnulerCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand LogoutCommand { get; }

        public EtudiantDashboardViewModel()
        {
            _menuService = new MenuService();
            _reservationService = new ReservationService();

            ReserverCommand = new RelayCommand<Menu>(ExecuteReserver, CanReserver);
            AnnulerCommand = new RelayCommand<Reservation>(ExecuteAnnuler);
            RefreshCommand = new RelayCommand(ExecuteRefresh);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                IsLoading = true;

                // Charger menus de la semaine
                var menus = _menuService.ObtenirMenusSemaine(DateTime.Now);
                MenusDisponibles = new ObservableCollection<Menu>(menus);

                // Charger mes réservations
                if (App.CurrentUser != null)
                {
                    var reservations = _reservationService.ObtenirParUtilisateur(App.CurrentUser.Id);
                    MesReservations = new ObservableCollection<Reservation>(reservations);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la charge des données: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private bool CanReserver(Menu menu)
        {
            if (menu == null || App.CurrentUser == null)
                return false;

            // Vérifier si l'utilisateur a des places disponibles
            if (!menu.HasPlacesDisponibles())
                return false;

            // Vérifier si déjà réservé ce jour
            foreach (var res in MesReservations)
            {
                if (res.MenuId == menu.Id && res.Statut == "Confirmee")
                    return false;
            }

            return true;
        }

        private void ExecuteReserver(Menu menu)
        {
            if (menu == null || App.CurrentUser == null)
                return;

            try
            {
                var reservation = new Reservation
                {
                    UtilisateurId = App.CurrentUser.Id,
                    MenuId = menu.Id,
                    DateReservation = DateTime.Now,
                    Statut = "Confirmee"
                };

                var result = _reservationService.Creer(reservation);

                if (result.Success)
                {
                    MessageBox.Show("Réservation effectuée avec succès ! 🎉", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                else
                {
                    // Ne pas afficher de message si c'est une erreur de doublon (déjà réservé)
                    if (!result.Message.ToLower().Contains("déjà"))
                    {
                        MessageBox.Show($"Erreur : {result.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    LoadData(); // Rafraîchir pour désactiver le bouton
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la réservation: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExecuteAnnuler(Reservation reservation)
        {
            if (reservation == null)
                return;

            var result = MessageBox.Show(
                "Voulez-vous vraiment annuler cette réservation ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _reservationService.Annuler(reservation.Id);
                    LoadData();
                    MessageBox.Show("Réservation annulée", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de l'annulation: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExecuteRefresh(object parameter)
        {
            LoadData();
        }

        private void ExecuteLogout(object parameter)
        {
            App.CurrentUser = null;
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
                mainWindow.Close();

            // Rouvrir la fenêtre de login
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
        }
    }
}
