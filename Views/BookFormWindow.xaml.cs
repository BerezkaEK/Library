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
using Library.Models;

namespace Library.Views
{
    public partial class BookFormWindow : Window
    {
        private Book _book;                                                                                         //тут храню книгу (если редактируем) или null (если добавляем)

        public BookFormWindow(Book book)
        {
            InitializeComponent();
            _book = book;

            if (_book != null) //если книга передана, значит это редактирование
            {
                TitleBox.Text = _book.Title;
                AuthorBox.Text = _book.Author;
                CopiesBox.Text = _book.TotalCopies.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            //валидация
            if (string.IsNullOrWhiteSpace(TitleBox.Text) || !int.TryParse(CopiesBox.Text, out int copies))
            {
                MessageBox.Show("Заполните поля верно!"); return;
            }

            using (var db = new LibraryContext())
            {
                if (_book == null) //добавление
                {
                    //создаем новую книгу и сразу ставим доступные = общим
                    var newBook = new Book { Title = TitleBox.Text, Author = AuthorBox.Text, TotalCopies = copies, AvailableCopies = copies };
                    db.Books.Add(newBook);
                }
                else //редактирование
                {
                    var b = db.Books.Find(_book.Id);
                    b.Title = TitleBox.Text;
                    b.Author = AuthorBox.Text;

                    //корректирую доступные экземпляры (разница между новым и старым количеством)
                    b.AvailableCopies += (copies - _book.TotalCopies);
                    b.TotalCopies = copies;
                }
                db.SaveChanges(); //сохраняю в БД
            }
            DialogResult = true; 
        }
    }
}