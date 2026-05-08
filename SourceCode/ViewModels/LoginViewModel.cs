using System;
using System.Windows;
using System.Windows.Input;
using RestaurantIHEC.BLL;
using RestaurantIHEC.Models;
using RestaurantIHEC.Utils;
using RestaurantIHEC.Views;

namespace RestaurantIHEC.ViewModels
{
    /// <summary>
    /// ViewModel pour la fenêtre de connexion
    /// Gère l'authentification des utilisateurs
    /// </summary>
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthenticationService _authService;
        private string _email;
        private string _password;
        private string _errorMessage;
        private bool _isLoading;

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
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

        public ICommand LoginCommand { get; }
        public ICommand ExitCommand { get; }

        public LoginViewModel()
        {
            _authService = new AuthenticationService();
            LoginCommand = new RelayCommand(ExecuteLogin, CanExecuteLogin);
            ExitCommand = new RelayCommand(ExecuteExit);
        }

        private bool CanExecuteLogin(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !IsLoading;
        }

        private void ExecuteLogin(object parameter)
        {
            try
            {
                IsLoading = true;
                ErrorMessage = string.Empty;

                // Valider le format de l'email
                if (!Utils.Validators.EmailValidator.IsValidEmail(Email))
                {
                    ErrorMessage = "Format d'email invalide";
                    IsLoading = false;
                    return;
                }

                // Appeler le service d'authentification
                var utilisateur = _authService.Authentifier(Email, Password);

                if (utilisateur != null)
                {
                    // Stocker l'utilisateur connecté
                    App.CurrentUser = utilisateur;

                    // Ouvrir le dashboard approprié selon le rôle
                    Window dashboard = null;

                    switch (utilisateur.Role?.ToLower())
                    {
                        case "admin":
                            dashboard = new AdminDashboard();
                            break;
                        case "etudiant":
                            dashboard = new EtudiantDashboard();
                            break;
                        case "personnel":
                            dashboard = new PersonnelDashboard();
                            break;
                        default:
                            ErrorMessage = $"Rôle utilisateur non reconnu: {utilisateur.Role}";
                            IsLoading = false;
                            return;
                    }

                    var loginWindow = Application.Current.MainWindow;
                    Application.Current.MainWindow = dashboard;
                    dashboard.Show();
                    
                    // Fermer la fenêtre de login
                    loginWindow?.Close();
                }
                else
                {
                    ErrorMessage = "Email ou mot de passe incorrect";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Erreur d'authentification : {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ExecuteExit(object parameter)
        {
            Application.Current.Shutdown();
        }
    }
}
