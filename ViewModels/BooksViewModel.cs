using System;
using System.Collections.Generic;
using System.Text;
using Library.Infrastructure;
using Library.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Library.ViewModels
{
    public class BooksViewModel : ViewModelBase
    {
        public ObservableCollection<Book> Books { get; set; }                                                                                                   //коллекция книг


        private Book _selectedBook;                                                                                                                             //выбранная книга
        public Book SelectedBook
        {
            get => _selectedBook;
            set { _selectedBook = value; OnPropertyChanged(); }
        }

        
        private string _searchText;                                                                                                                             //текст для поиска
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                LoadBooks();                                    //при каждом вводе символа перезагружаю список с фильтром
            }
        }

        //команды для кнопок
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public BooksViewModel()
        {
            Books = new ObservableCollection<Book>();
            AddCommand = new RelayCommand(Add);
            //редакт и delete доступны только если книга выбрана
            EditCommand = new RelayCommand(Edit, o => SelectedBook != null);
            DeleteCommand = new RelayCommand(Delete, o => SelectedBook != null);
            LoadBooks();                                                                                                                        //загрузить книги при открытии экрана
        }

        //метод загрузки книг из БД
        private void LoadBooks()
        {
            using (var db = new LibraryContext()) //подключение к БД
            {
                var list = db.Books.ToList();                                                                                                                   //все книги

                //если есть текст в поиске - фильтрую по названию или автору
                if (!string.IsNullOrEmpty(SearchText))
                    list = list.Where(b => b.Title.Contains(SearchText) || b.Author.Contains(SearchText)).ToList();

                Books.Clear();                                                                                                                          //очистить старую коллекцию
                foreach (var b in list) Books.Add(b);                                                                                                   //добавить новые данные
            }
        }

        private void Add(object obj)
        {
            //передаем null в окно формы (значит добавление)
            var window = new Views.BookFormWindow(null);
            //ShowDialog() открывает окно и ждет, пока оно закроется. Если вернет true (нажали Сохранить) - обновляем список
            if (window.ShowDialog() == true) LoadBooks();
        }

        private void Edit(object obj)
        {
            //передать выбранную книгу для редактирования
            var window = new Views.BookFormWindow(SelectedBook);
            if (window.ShowDialog() == true) LoadBooks();
        }

        private void Delete(object obj)
        {
            //подтверждение
            if (MessageBox.Show("Удалить книгу?", "Вопрос", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new LibraryContext())
                {
                    db.Books.Remove(db.Books.Find(SelectedBook.Id));                                                                                        //найти книгу по ID и удалить
                    db.SaveChanges(); 
                }
                LoadBooks();                                                                                                                                //обнова таблицы
            }
        }
    }
}