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
        public ObservableCollection<Book> Books { get; set; }  //коллекция книг

        private Book _selectedBook;                            //выбранная книга
        public Book SelectedBook                                                                                                                         //свойство для выбранной строки
        {
            get => _selectedBook;                                                                                                                        //геттер                       
            set { _selectedBook = value; OnPropertyChanged(); }                                                                                          //сеттер с уведами UI                      
        }

        private string _searchText;                            //текст для поиска 
        public string SearchText                               //поле ввода поиска
        {
            get => _searchText;                                                             
            set                                                                             
            {
                _searchText = value;                                                                                                                     //сохраняем текст
                OnPropertyChanged();                                                                                                                     //обновляем UI
                LoadBooks();                                   
            }
        }

        //команды для кнопок
        public ICommand AddCommand { get; set; }                                        
        public ICommand EditCommand { get; set; }                                       
        public ICommand DeleteCommand { get; set; }                                       

        public BooksViewModel()                                                                                                                         //конструктор
        {
            Books = new ObservableCollection<Book>();                                                                                                   //создаем коллекцию
            AddCommand = new RelayCommand(Add);               //привязка
            //редакт и delete доступны только если книга выбрана
            EditCommand = new RelayCommand(Edit, o => SelectedBook != null);                                                                            //условие
            DeleteCommand = new RelayCommand(Delete, o => SelectedBook != null);                                                                        //условие
            LoadBooks();                                                                                                                                //загрузить книги при открытии экрана
        }

        //метод загрузки книг из бд
        private void LoadBooks()
        {
            using (var db = new LibraryContext()) //подключение к бд 
            {
                var list = db.Books.ToList();                                                                                                           //все книги

                //если есть текст в поиске - фильтрую по названию или автору 
                if (!string.IsNullOrEmpty(SearchText))                                      //если строка не пустая
                    list = list.Where(b => b.Title.Contains(SearchText) || b.Author.Contains(SearchText)).ToList(); //фильтрация

                Books.Clear();                                                                                                                          //очистить старую коллекцию 
                foreach (var b in list) Books.Add(b);                                                                                                   //добавить новые данные 
            }
        }

        private void Add(object obj)     //добавление
        {
            //передаем null в окно формы (добавление)
            var window = new Views.BookFormWindow(null);                                                                                                //создаем окно
            if (window.ShowDialog() == true) LoadBooks();                                   //обновляем, если сохранили  (шоу диалог ждет, пока окно закроют и там уже сохраняет или нет)
        }

        private void Edit(object obj)    //редактирование
        {
            //передать выбранную книгу для редактирования
            var window = new Views.BookFormWindow(SelectedBook);                                                                                        //передаем книгу
            if (window.ShowDialog() == true) LoadBooks();                                                                                               //обновляем
        }

        private void Delete(object obj)   //удаление
        {
            if (MessageBox.Show("Удалить книгу?", "Вопрос", MessageBoxButton.YesNo) == MessageBoxResult.Yes) 
            {
                using (var db = new LibraryContext())                                                                                                   //подкля к бд
                {
                    db.Books.Remove(db.Books.Find(SelectedBook.Id));                                                                                    //найти книгу по ID и удалить
                    db.SaveChanges();                                                  
                }
                LoadBooks();                                                                                                                            //обнова таблицы
            }
        }
    }
}