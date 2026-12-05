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
        public ObservableCollection<Book> AvailableBooks { get; set; }
        public ObservableCollection<Reader> AllReaders { get; set; }                                                                                            //все читатели
        public ObservableCollection<Loan> Loans { get; set; }                                                                                                   //история выдач

        public Book SelectedBook { get; set; }                                                                                          //выбранная книга и читатель для выдачи
        public Reader SelectedReader { get; set; }

        //выбранная запись в таблице выдач (чтобы вернуть)
        private Loan _selectedLoan;
        public Loan SelectedLoan
        {
            get => _selectedLoan;
            set { _selectedLoan = value; OnPropertyChanged(); }
        }

        //команды
        public ICommand IssueCommand { get; set; }
        public ICommand ReturnCommand { get; set; }

        //конструктор
        public LoansViewModel()
        {
            AvailableBooks = new ObservableCollection<Book>();
            AllReaders = new ObservableCollection<Reader>();
            Loans = new ObservableCollection<Loan>();

            IssueCommand = new RelayCommand(Issue);
            //возврат доступен если выбрана невозвращенная книга
            ReturnCommand = new RelayCommand(Return, o => SelectedLoan != null && SelectedLoan.ReturnDate == null);

            LoadData(); //загружает данные при старте
        }

        //загрузка данных из бд
        private void LoadData()
        {
            using (var db = new LibraryContext())
            {
                //только доступные книги
                var books = db.Books.Where(b => b.AvailableCopies > 0).ToList();
                AvailableBooks.Clear();
                foreach (var b in books) AvailableBooks.Add(b);

                //все читатели
                var readers = db.Readers.ToList();
                AllReaders.Clear();
                foreach (var r in readers) AllReaders.Add(r);

                //история выдач (по дате)
                var loans = db.Loans.Include("Book").Include("Reader").OrderByDescending(l => l.IssueDate).ToList();
                Loans.Clear();
                foreach (var l in loans) Loans.Add(l);
            }
        }

        //выдача книги
        private void Issue(object obj)
        {
            if (SelectedBook == null || SelectedReader == null) return;

            using (var db = new LibraryContext())
            {
                var book = db.Books.Find(SelectedBook.Id);
                if (book.AvailableCopies > 0)
                {
                    db.Loans.Add(new Loan { BookId = book.Id, ReaderId = SelectedReader.Id, IssueDate = DateTime.Now });
                    book.AvailableCopies--;
                    db.SaveChanges();
                    MessageBox.Show("Книга выдана!");
                }
                else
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
            if (SelectedLoan == null) return;

            using (var db = new LibraryContext())
            {
                var loan = db.Loans.Find(SelectedLoan.Id);
                loan.ReturnDate = DateTime.Now;

                var book = db.Books.Find(loan.BookId);
                book.AvailableCopies++;

                var reservation = db.Reservations.FirstOrDefault(r => r.BookId == book.Id);
                if (reservation != null)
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