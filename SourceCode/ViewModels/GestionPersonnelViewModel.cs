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
    /// ViewModel pour la gestion du personnel
    /// </summary>
    public class GestionPersonnelViewModel : BaseViewModel
    {
        private readonly UtilisateurService _utilisateurService;
        private ObservableCollection<Utilisateur> _personnel;
        private Utilisateur _selectedPersonnel;
        private string _searchText;
        private bool _isLoading;

        public ObservableCollection<Utilisateur> Personnel
        {
            get => _personnel;
            set
            {
                _personnel = value;
                OnPropertyChanged(nameof(Personnel));
            }
        }

        public Utilisateur SelectedPersonnel
        {
            get => _selectedPersonnel;
            set
            {
                _selectedPersonnel = value;
                OnPropertyChanged(nameof(SelectedPersonnel));
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                ApplyFilters();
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

        public ICommand RefreshCommand { get; }

        private ObservableCollection<Utilisateur> _allPersonnel;

        public GestionPersonnelViewModel()
        {
            _utilisateurService = new UtilisateurService();
            RefreshCommand = new RelayCommand(ExecuteRefresh);
            LoadPersonnel();
        }

        private void LoadPersonnel()
        {
            try
            {
                IsLoading = true;
                var list = _utilisateurService.ObtenirParRole("Personnel");
                _allPersonnel = new ObservableCollection<Utilisateur>(list);
                Personnel = new ObservableCollection<Utilisateur>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement du personnel: {ex.Message}", 
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ApplyFilters()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Personnel = new ObservableCollection<Utilisateur>(_allPersonnel);
                return;
            }

            var searchLower = SearchText.ToLower();
            var filtered = new ObservableCollection<Utilisateur>();

            foreach (var item in _allPersonnel)
            {
                if (item.Nom.ToLower().Contains(searchLower) ||
                    item.Prenom.ToLower().Contains(searchLower))
                {
                    filtered.Add(item);
                }
            }

            Personnel = filtered;
        }

        private void ExecuteRefresh(object parameter)
        {
            LoadPersonnel();
            SearchText = string.Empty;
        }
    }
}
