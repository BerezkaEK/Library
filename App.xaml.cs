using Library.Models;
using System;
using System.Linq;
using System.Windows;

namespace Library
{
    public partial class App : Application
    {
        //этот метод при запуске приложения
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new LibraryContext())
            {
                //создаю бд, если ее еще нет
                db.Database.EnsureCreated();

                //проверяю и создаю пользователя, а конкретно админа
                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Login = "admin", Password = "admin", FullName = "Администратор" });
                    db.SaveChanges();
                }

                //книги, если таблица пуста
                if (!db.Books.Any())
                {
                    db.Books.AddRange(
                        new Book { Title = "Война и мир", Author = "Толстой", TotalCopies = 1, AvailableCopies = 1 },
                        new Book { Title = "Преступление и наказание", Author = "Достоевский", TotalCopies = 3, AvailableCopies = 3 },
                        new Book { Title = "Мастер и Маргарита", Author = "Булгаков", TotalCopies = 4, AvailableCopies = 4 },
                        new Book { Title = "Гарри Поттер и философский камень", Author = "Роулинг", TotalCopies = 10, AvailableCopies = 10 },
                        new Book { Title = "Властелин колец", Author = "Толкин", TotalCopies = 2, AvailableCopies = 2 }
                    );
                    db.SaveChanges();
                }

                //читателей
                if (!db.Readers.Any())
                {
                    db.Readers.AddRange(
                        new Reader { FullName = "Архиреев Дмитрий Валентинович", Phone = "+7 (913) 111-22-33" },
                        new Reader { FullName = "Зимин Илья Александрович", Phone = "+7 (999) 444-55-66" },
                        new Reader { FullName = "Иванов Иван Иванович", Phone = "+7 (913) 111-22-33" },
                        new Reader { FullName = "Рассошин Роман Алексеевич", Phone = "+7 (999) 444-55-66" },
                        new Reader { FullName = "Сидоров Алексей Владимирович", Phone = "+7 (999) 777-88-99" }
                    );
                    db.SaveChanges();
                }

                //создать тестовую выдачу (короче чтобы журнал не был пустым
                if (!db.Loans.Any())
                {
                    //беру первую книгу и первого читателя из только что созданных
                    var firstBook = db.Books.First();
                    var firstReader = db.Readers.First();

                    //создать выдачу
                    db.Loans.Add(new Loan
                    {
                        BookId = firstBook.Id,
                        ReaderId = firstReader.Id,
                        IssueDate = DateTime.Now.AddDays(-5) //выдали 5 дней назад
                    });

                    //уменьшаем доступное количество этой книги
                    firstBook.AvailableCopies -= 1;

                    db.SaveChanges();
                }
            }

            //после заполнения бд открывает окно логина
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
        }
    }
}