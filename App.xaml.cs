using Library.Models;
using System.Linq;
using System.Windows;

namespace Library
{
    public partial class App : Application
    {
        //OnStartup выполняется при запуске проги
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var db = new LibraryContext())
            {
                //создаю файл бд, если его нет
                db.Database.EnsureCreated();

                //если нет пользователей, создаю админа
                if (!db.Users.Any())
                {
                    db.Users.Add(new User { Login = "admin", Password = "admin", FullName = "Администратор" });
                    db.SaveChanges();
                }
            }

            //открыть окно логина
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
        }
    }
}