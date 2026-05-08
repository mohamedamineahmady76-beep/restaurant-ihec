using System;
using System.Windows.Input;

namespace RestaurantIHEC.Utils
{
    /// <summary>
    /// Implémentation générique typée de ICommand pour les opérations paramétrées
    /// </summary>
    /// <typeparam name="T">Type du paramètre de commande</typeparam>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Predicate<T> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Initialise une nouvelle instance de RelayCommand générique
        /// </summary>
        /// <param name="execute">Delegate d'exécution de commande</param>
        /// <param name="canExecute">Delegate de vérification d'éligibilité (optionnel)</param>
        public RelayCommand(Action<T> execute, Predicate<T> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            if (parameter == null)
            {
                return _canExecute == null || _canExecute(default(T));
            }

            if (!(parameter is T))
                return false;

            return _canExecute == null || _canExecute((T)parameter);
        }

        public void Execute(object parameter)
        {
            if (parameter == null)
            {
                _execute(default(T));
            }
            else if (parameter is T)
            {
                _execute((T)parameter);
            }
        }
    }
}
