using System.ComponentModel;

namespace RestaurantIHEC.ViewModels
{
    /// <summary>
    /// Classe de base pour tous les ViewModels
    /// Implémente INotifyPropertyChanged pour la liaison de données
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Déclenche l'événement PropertyChanged pour notifier le binding
        /// </summary>
        /// <param name="propertyName">Nom de la propriété modifiée</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
