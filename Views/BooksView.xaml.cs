using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Library.Models;
using Library.ViewModels;

namespace Library.Views
{
    public partial class BooksView : UserControl
    {
        public BooksView()
        {
            InitializeComponent();

            DataContextChanged += BooksView_DataContextChanged;                                                                     //подписываемся на событие смены DataContext 
        }

        //этот метод срабатывает, когда DataContext установлен
        private void BooksView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is BooksViewModel vm)                                                               //если DataContext - это BooksViewModel, подписываемся на ее событие
            {
                vm.ShowFormRequested += OnShowFormRequested;
            }
        }


        private void OnShowFormRequested(Book book)                                                                                 //ловим событие из ViewModel
        {
            var window = new BookFormWindow(book);                                                                                  //создаем и открываем окно тут во вью
            if (window.ShowDialog() == true)                                                                    //шоу диалог ждет, пока окно закроют и там уже сохраняет или нет
            {
                //если в окне нажали сохранить - надо ViewModel обновить список
                if (DataContext is BooksViewModel vm)
                {
                    vm.LoadBooks();
                }
            }
        }
    }
}