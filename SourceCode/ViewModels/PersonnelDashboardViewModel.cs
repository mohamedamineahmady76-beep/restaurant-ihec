using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Models;
using RestaurantIHEC.Utils;

namespace RestaurantIHEC.ViewModels
{
    /// <summary>
    /// ViewModel pour le Dashboard Personnel
    /// Gère la consultation des réservations du jour pour le personnel de cuisine
    /// </summary>
    public class PersonnelDashboardViewModel : BaseViewModel
    {
        private readonly ReservationService _reservationService;
        private readonly MenuService _menuService;
        private ObservableCollection<Reservation> _reservationsDuJour;
        private Menu _menuDuJour;
        private int _totalReservations;
        private bool _isLoading;

        public ObservableCollection<Reservation> ReservationsDuJour
        {
            get => _reservationsDuJour;
            set
            {
                _reservationsDuJour = value;
                OnPropertyChanged(nameof(ReservationsDuJour));
            }
        }

        public Menu MenuDuJour
        {
            get => _menuDuJour;
            set
            {
                _menuDuJour = value;
                OnPropertyChanged(nameof(MenuDuJour));
                OnPropertyChanged(nameof(HasMenu));
            }
        }

        public bool HasMenu => MenuDuJour != null;

        public int TotalReservations
        {
            get => _totalReservations;
            set
            {
                _totalReservations = value;
                OnPropertyChanged(nameof(TotalReservations));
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

        public string UserFullName => App.CurrentUser?.GetNomComplet() ?? "Personnel";

        public ICommand RefreshCommand { get; }
        public ICommand LogoutCommand { get; }

        public PersonnelDashboardViewModel()
        {
            _reservationService = new ReservationService();
            _menuService = new MenuService();

            RefreshCommand = new RelayCommand(ExecuteRefresh);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                IsLoading = true;

                // Charger le menu du jour
                var menus = _menuService.ObtenirMenusSemaine(DateTime.Now);
                MenuDuJour = menus.FirstOrDefault(m => m.DateMenu.Date == DateTime.Now.Date);

                // Charger les réservations du jour
                var reservations = _reservationService.GetReservationsDuJour();
                ReservationsDuJour = new ObservableCollection<Reservation>(reservations);
                TotalReservations = ReservationsDuJour.Count;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur chargement Dashboard Personnel", ex);
                MessageBox.Show($"Erreur lors du chargement des données: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteRefresh(object parameter)
        {
            LoadData();
        }

        private void ExecuteLogout(object parameter)
        {
            App.CurrentUser = null;
            var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w is Views.PersonnelDashboard);
            window?.Close();

            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
        }
    }
}
