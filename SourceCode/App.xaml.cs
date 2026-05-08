using System.Windows;
using RestaurantIHEC.Models;

namespace RestaurantIHEC
{
    /// <summary>
    /// Logique d'interaction pour App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Utilisateur CurrentUser { get; set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Catch unhandled exceptions globally to diagnose crashes
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            System.AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Une erreur fatale s'est produite: {e.Exception.Message}\n\nTrace:\n{e.Exception.StackTrace}", 
                            "Erreur Critique", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true; // Prevent app sequence death if possible
        }

        private void CurrentDomain_UnhandledException(object sender, System.UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as System.Exception;
            MessageBox.Show($"Erreur non gérée: {ex?.Message}", "Crash", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
