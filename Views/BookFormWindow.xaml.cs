using System.Windows;
using Library.Models;
using Library.ViewModels;

namespace Library.Views
{
    public partial class BookFormWindow : Window
    {
        public BookFormWindow(Book book)
        {
            InitializeComponent();
            //передаем книгу и делегат для закрытия окна
            DataContext = new BookFormViewModel(book, () =>
            {
                this.DialogResult = true;
            });
        }
    }
}



//теперь тут ничееегооо