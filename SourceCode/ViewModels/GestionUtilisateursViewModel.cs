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
    /// ViewModel pour la gestion des utilisateurs (CRUD)
    /// </summary>
    public class GestionUtilisateursViewModel : BaseViewModel
    {
        private readonly UtilisateurService _utilisateurService;
        private ObservableCollection<Utilisateur> _utilisateurs;
        private Utilisateur _selectedUtilisateur;
        private string _searchText;
        private bool _isLoading;

        public ObservableCollection<Utilisateur> Utilisateurs
        {
            get => _utilisateurs;
            set
            {
                _utilisateurs = value;
                OnPropertyChanged(nameof(Utilisateurs));
            }
        }

        public Utilisateur SelectedUtilisateur
        {
            get => _selectedUtilisateur;
            set
            {
                _selectedUtilisateur = value;
                OnPropertyChanged(nameof(SelectedUtilisateur));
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

        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand RefreshCommand { get; }

        private ObservableCollection<Utilisateur> _allUtilisateurs;

        public GestionUtilisateursViewModel()
        {
            _utilisateurService = new UtilisateurService();
            
            AddCommand = new RelayCommand(ExecuteAdd);
            EditCommand = new RelayCommand(ExecuteEdit, CanExecuteEdit);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
            RefreshCommand = new RelayCommand(ExecuteRefresh);

            LoadUtilisateurs();
        }

        private void LoadUtilisateurs()
        {
            try
            {
                IsLoading = true;
                var list = _utilisateurService.ObtenirTous();
                _allUtilisateurs = new ObservableCollection<Utilisateur>(list);
                Utilisateurs = new ObservableCollection<Utilisateur>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des utilisateurs: {ex.Message}", 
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
                Utilisateurs = new ObservableCollection<Utilisateur>(_allUtilisateurs);
                return;
            }

            var searchLower = SearchText.ToLower();
            var filtered = new ObservableCollection<Utilisateur>();

            foreach (var utilisateur in _allUtilisateurs)
            {
                if (utilisateur.Nom.ToLower().Contains(searchLower) ||
                    utilisateur.Prenom.ToLower().Contains(searchLower) ||
                    utilisateur.Email.ToLower().Contains(searchLower))
                {
                    filtered.Add(utilisateur);
                }
            }

            Utilisateurs = filtered;
        }

        private void ExecuteAdd(object parameter)
        {
            var dialog = new AjouterUtilisateurDialog();
            dialog.Owner = Application.Current.MainWindow;
            
            if (dialog.ShowDialog() == true)
            {
                LoadUtilisateurs();
            }
        }

        private bool CanExecuteEdit(object parameter)
        {
            return SelectedUtilisateur != null;
        }

        private void ExecuteEdit(object parameter)
        {
            if (SelectedUtilisateur == null)
                return;

            var dialog = new ModifierUtilisateurDialog(SelectedUtilisateur);
            dialog.Owner = Application.Current.MainWindow;
            
            if (dialog.ShowDialog() == true)
            {
                LoadUtilisateurs();
            }
        }

        private bool CanExecuteDelete(object parameter)
        {
            return SelectedUtilisateur != null && SelectedUtilisateur.Id != App.CurrentUser.Id;
        }

        private void ExecuteDelete(object parameter)
        {
            if (SelectedUtilisateur == null)
                return;

            var result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer {SelectedUtilisateur.Nom} {SelectedUtilisateur.Prenom} ?",
                "Confirmation", 
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _utilisateurService.Supprimer(SelectedUtilisateur.Id);
                    LoadUtilisateurs();
                    MessageBox.Show("Utilisateur supprimé avec succès", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la suppression: {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExecuteRefresh(object parameter)
        {
            LoadUtilisateurs();
            SearchText = string.Empty;
        }
    }
}
