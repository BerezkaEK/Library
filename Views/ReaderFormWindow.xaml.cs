using System.Windows;
using Library.Models;
using Library.ViewModels;

namespace Library.Views
{
    public partial class ReaderFormWindow : Window
    {
        public ReaderFormWindow(Reader reader)
        {
            InitializeComponent();
            DataContext = new ReaderFormViewModel(reader, () =>
            {
                this.DialogResult = true;
            });
        }
    }
}



//и тут теперь ниичеегооооо