using Library.Infrastructure;                                                              
using Library.Models;                                                                       
using Microsoft.EntityFrameworkCore;                                                       
using System;                                                                              
using System.Collections.ObjectModel;                                                       
using System.Linq;                                                                          
using System.Windows;                                                                       
using System.Windows.Input;                                                                 

namespace Library.ViewModels                                                               
{
    //лоогика экрана выдач
    public class LoansViewModel : ViewModelBase    
    {
        //книги, которые есть в наличии
        public ObservableCollection<Book> AvailableBooks { get; set; }                                                                                          //коллекция для ComboBox (книги)
        public ObservableCollection<Reader> AllReaders { get; set; }                                                                                            //все читатели
        public ObservableCollection<Loan> Loans { get; set; }                                                                                                   //история выдач

        public Book SelectedBook { get; set; }                                                                                                          //выбранная книга и читатель для выдачи
        public Reader SelectedReader { get; set; }          //читатель из ComboBox

        //выбранная запись в таблице выдач (чтобы вернуть)
        private Loan _selectedLoan;                                                                                                                             //храним выбранную выдачу
        public Loan SelectedLoan             //свойство для DataGrid
        {
            get => _selectedLoan;                                                           //возвращаем
            set { _selectedLoan = value; OnPropertyChanged(); }                             
        }

        //команды
        public ICommand IssueCommand { get; set; }                                                                                                              //кнопка "Выдать"
        public ICommand ReturnCommand { get; set; }                                                                                                             //кнопка "Вернуть"

        //конструктор
        public LoansViewModel()
        {
            AvailableBooks = new ObservableCollection<Book>();                            
            AllReaders = new ObservableCollection<Reader>();                                
            Loans = new ObservableCollection<Loan>();                                     

            IssueCommand = new RelayCommand(Issue);                 //привязка команды выдачи
            //возврат доступен если выбрана невозвращенная книга
            ReturnCommand = new RelayCommand(Return, o => SelectedLoan != null && SelectedLoan.ReturnDate == null);                                             //условие: книга не возвращена

            LoadData(); 
        }

        //загрузка данных из бд
        private void LoadData()
        {
            using (var db = new LibraryContext())                                           //открываем БД
            {
                //только доступные книги
                var books = db.Books.Where(b => b.AvailableCopies > 0).ToList();                                                                                //берем только те, что есть на полке
                AvailableBooks.Clear();                                                                                                                         //очищаем ComboBox
                foreach (var b in books) AvailableBooks.Add(b);                                                                                                 //заполняем ComboBox

                //все читатели
                var readers = db.Readers.ToList();  //берем всех
                AllReaders.Clear();                                                                                                                             //очищаем ComboBox
                foreach (var r in readers) AllReaders.Add(r);                                                                                                   //заполняем ComboBox

                //история выдач (по дате)
                var loans = db.Loans.Include("Book").Include("Reader").OrderByDescending(l => l.IssueDate).ToList(); //загружаем выдачи вместе с книгами и читателями
                Loans.Clear();                                                                                                                                  //очищаем таблицу
                foreach (var l in loans) Loans.Add(l);                                                                                                          //заполняем
            }
        }

        //выдача книги
        private void Issue(object obj)
        {
            if (SelectedBook == null || SelectedReader == null) return;    //если не выбрана книга или читатель, выйти

            using (var db = new LibraryContext())                                                                                                               //подключаемся к бд
            {
                var book = db.Books.Find(SelectedBook.Id);                                                                                                      //находим книгу в бд по ID
                if (book.AvailableCopies > 0)              //если книга есть на "полке"
                {
                    db.Loans.Add(new Loan { BookId = book.Id, ReaderId = SelectedReader.Id, IssueDate = DateTime.Now });                                        //создаем запись о выдаче
                    book.AvailableCopies--;                                                
                    db.SaveChanges();                                                   
                    MessageBox.Show("Книга выдана!");                                       
                }
                else                                       //если нет экземпляров
                {
                    var result = MessageBox.Show("Книг нет в наличии. Оформить бронь?", "Внимание", MessageBoxButton.YesNo);                                  
                    if (result == MessageBoxResult.Yes)                                     
                    {
                        db.Reservations.Add(new Reservation { BookId = book.Id, ReaderId = SelectedReader.Id, ReservationDate = DateTime.Now }); 
                        db.SaveChanges();                                               
                        MessageBox.Show("Бронь оформлена");                             
                    }
                }
            }
            LoadData();                                                                    
        }

        //возврат книги
        private void Return(object obj)
        {
            if (SelectedLoan == null) return;                //если ничего не выбрано, выходим

            using (var db = new LibraryContext())                                                                                                                   //подкл к бд
            {
                var loan = db.Loans.Find(SelectedLoan.Id);                                                                                                      //находим запись о выдаче
                loan.ReturnDate = DateTime.Now;                                                                                                                 //ставим дату возврата

                var book = db.Books.Find(loan.BookId);       //находим книгу по ID из выдачи
                book.AvailableCopies++;                                                                                                                         //увеличиваем количество

                var reservation = db.Reservations.FirstOrDefault(r => r.BookId == book.Id);         //поиск брони на эту книгу
                if (reservation != null)                                                                                                                        //если кто-то ждал
                {
                    MessageBox.Show($"Внимание! На книгу '{book.Title}' есть бронь от {reservation.Reader.FullName}."); 
                    db.Reservations.Remove(reservation);                                    
                }

                db.SaveChanges();                                                          
            }
            LoadData();                                                                   
        }
    }
}