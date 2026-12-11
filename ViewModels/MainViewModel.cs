using System;                                                                               
using System.Collections.Generic;                                                           
using System.Text;                                                                         
using Library.Infrastructure;                                                               
using System.Windows.Input;                                                                

namespace Library.ViewModels                                                                
{
    public class MainViewModel : ViewModelBase                                                      
    {
        public string CurrentUser { get; set; }    //фио пользователя (для шапки)

        //текущий экран (null - пусто, или объект ViewModel)
        private object _currentView;        //хранит текущую ViewModel
        public object CurrentView                                                                                                               //к этому свойству привязан ContentControl в XAML
        {
            get => _currentView;        //возвращаем тек экран
            set { _currentView = value; OnPropertyChanged(); }                                                                                          //меняем экран и обновляем UI
        }

        public ICommand OpenBooksCommand { get; set; }     //тут команды                                                                                            
        public ICommand OpenReadersCommand { get; set; }                                                                                                
        public ICommand OpenLoansCommand { get; set; }                                                                                                  

        public MainViewModel(string userName)                                                                                                   //конструктор принимает имя из окна логина
        {
            CurrentUser = userName;                                                         //сохраняем имя
            //команды создают соответствующие вьюМодел и кладут их в CurrentView
            OpenBooksCommand = new RelayCommand(o => CurrentView = new BooksViewModel());                                                               //при клике создаем BooksViewModel
            OpenReadersCommand = new RelayCommand(o => CurrentView = new ReadersViewModel());                                                           //при клике создаем ReadersViewModel
            OpenLoansCommand = new RelayCommand(o => CurrentView = new LoansViewModel());                                                               //при клике создаем LoansViewModel

            CurrentView = new BooksViewModel();                                             //при запуске сразу показываем книги
        }
    }
}