using System;
using System.Collections.ObjectModel;
using System.Windows;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Utils;

namespace RestaurantIHEC.ViewModels
{
    /// <summary>
    /// ViewModel pour l'affichage des statistiques
    /// </summary>
    public class StatistiquesViewModel : BaseViewModel
    {
        private readonly ReservationService _reservationService;
        private readonly MenuService _menuService;
        private int _totalReservations;
        private int _totalReservationsAujourdhui;
        private decimal _tauxRemplissageMoyen;
        private string _platPopulaire;
        private int _totalEtudiants;
        private bool _isLoading;

        public int TotalReservations
        {
            get => _totalReservations;
            set
            {
                _totalReservations = value;
                OnPropertyChanged(nameof(TotalReservations));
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

        public decimal TauxRemplissageMoyen
        {
            get => _tauxRemplissageMoyen;
            set
            {
                _tauxRemplissageMoyen = value;
                OnPropertyChanged(nameof(TauxRemplissageMoyen));
            }
        }

        public string PlatPopulaire
        {
            get => _platPopulaire;
            set
            {
                _platPopulaire = value;
                OnPropertyChanged(nameof(PlatPopulaire));
            }
        }

        public int TotalEtudiants
        {
            get => _totalEtudiants;
            set
            {
                _totalEtudiants = value;
                OnPropertyChanged(nameof(TotalEtudiants));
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

        public StatistiquesViewModel()
        {
            _reservationService = new ReservationService();
            _menuService = new MenuService();
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                IsLoading = true;

                // TODO: Implémenter les appels aux services pour charger les statistiques
                // Pour l'instant, afficher des données fictives pour le prototype

                TotalReservations = 45;
                TotalReservationsAujourdhui = 23;
                TauxRemplissageMoyen = 85.5m;
                PlatPopulaire = "Couscous Royal";
                TotalEtudiants = 150;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des statistiques: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
