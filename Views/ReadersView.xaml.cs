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
    public partial class ReadersView : UserControl
    {
        public ReadersView()
        {
            InitializeComponent();

            DataContextChanged += ReadersView_DataContextChanged;                                                                           //подписываемся на смену DataContext
        }

        //когда DataContext получен
        private void ReadersView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is ReadersViewModel vm)
            {
                vm.ShowFormRequested += OnShowFormRequested;                                                                                //подписываемся на событие из ViewModel
            }
        }

        //ловим запрос на открытие окна
        private void OnShowFormRequested(Reader reader)
        {
            //создаем окно тут во вью
            var window = new ReaderFormWindow(reader);
            if (window.ShowDialog() == true)                                                                                                //если нажали "Сохранить" в окне
            {
                if (DataContext is ReadersViewModel vm)
                {
                    vm.LoadReaders(); 
                }
            }
        }
    }
}