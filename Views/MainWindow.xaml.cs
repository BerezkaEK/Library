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
using System.Windows.Shapes;
using Library.ViewModels;

namespace Library.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(string userName)
        {
            InitializeComponent();
            DataContext = new MainViewModel(userName);                                                                                          //передаю имя во ViewModel и привязываю
        }
    }
}
