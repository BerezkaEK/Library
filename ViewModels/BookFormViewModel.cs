using Library.Infrastructure;
using Library.Models;
using System;
using System.Windows;
using System.Windows.Input;

namespace Library.ViewModels
{
    public class BookFormViewModel : ViewModelBase 
    {
        private Book _book;                                                                                     //тут храню книгу (если редактируем) или null (если добавляем)
        private Action _closeAction;                                                                            //действие для закрытия окна (передается из View)

        //свойства для привязки к TextBox
        public string Title { get; set; }
        public string Author { get; set; }
        public string Copies { get; set; }

        public ICommand SaveCommand { get; set; }                                                               //команда для кнопки сохранить

        //конструктор принимает книгу и метод для закрытия окна
        public BookFormViewModel(Book book, Action closeAction)
        {
            _book = book;
            _closeAction = closeAction;
            SaveCommand = new RelayCommand(Save);

            if (_book != null)                                      //если книга передана, значит это редактирование
            {
                Title = _book.Title;
                Author = _book.Author;
                Copies = _book.TotalCopies.ToString();
            }
        }

        private void Save(object obj)
        {
            //валидация (теперь она туууут (во ВьюМодели) )
            if (string.IsNullOrWhiteSpace(Title) || !int.TryParse(Copies, out int copies))
            {
                MessageBox.Show("Заполните поля верно!");
                return;
            }

            using (var db = new LibraryContext())
            {
                if (_book == null) //добавление
                {
                    //создаем новую книгу и сразу ставим доступные = общим
                    var newBook = new Book { Title = Title, Author = Author, TotalCopies = copies, AvailableCopies = copies };
                    db.Books.Add(newBook);
                }
                else //редактирование
                {
                    var b = db.Books.Find(_book.Id);
                    b.Title = Title;
                    b.Author = Author;
                    //корректирую доступные экземпляры (разница между новым и старым количеством)
                    b.AvailableCopies += (copies - _book.TotalCopies);
                    b.TotalCopies = copies;
                }
                db.SaveChanges();                                                                                           //сохраняю в бд
            }

            _closeAction?.Invoke();                                                                                         //вызываем закрытие окна (интерфейс закроется)
        }
    }
}