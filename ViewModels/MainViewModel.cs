using System;
using System.Collections.Generic;
using System.Text;
using Library.Infrastructure;
using System.Windows.Input;

namespace Library.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public string CurrentUser { get; set; }

        //Текущий экран (null - пусто, или объект ViewModel)
        private object _currentView;
        public object CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public ICommand OpenBooksCommand { get; set; }
        public ICommand OpenReadersCommand { get; set; }
        public ICommand OpenLoansCommand { get; set; }

        public MainViewModel(string userName)
        {
            CurrentUser = userName;
            //команды создают соответствующие вьюМодел и кладут их в CurrentView
            OpenBooksCommand = new RelayCommand(o => CurrentView = new BooksViewModel());
            OpenReadersCommand = new RelayCommand(o => CurrentView = new ReadersViewModel());
            OpenLoansCommand = new RelayCommand(o => CurrentView = new LoansViewModel());

            //по умолчанию открыть книги
            CurrentView = new BooksViewModel();
        }
    }
}