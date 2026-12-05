using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Library.Infrastructure
{
    public class RelayCommand : ICommand   //для связывания кнопок в ксамл с методами
    {
        private Action<object> _execute; //сам метод (что делать)
        private Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}