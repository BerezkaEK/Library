using System;                                                                   
using System.Collections.Generic;                                                    
using System.Text;                                                                        
using Library.Infrastructure;                                                              
using Library.Models;                                                                       
using System.Linq;                                                                          
using System.Windows;                                                                       
using System.Windows.Controls;                                                              
using System.Windows.Input;                                                                 

namespace Library.ViewModels                                                                
{
    //класс логики окна авторизации
    public class LoginViewModel : ViewModelBase                                             
    {
        public string Login { get; set; }                                                                                               //св-во для хранения введенного логина
        public ICommand LoginCommand { get; set; }                                                                                      //команда, при нажатии на кнопку "Войти"

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(DoLogin);       //связываем команду с методом DoLogin
        }

        private void DoLogin(object parameter)              //метод проверки логина и пароля
        {
            var passwordBox = parameter as PasswordBox;                                                                                 //получает PasswordBox
            string password = passwordBox?.Password;                                                                                    //достаю введенный пароль

            //подключаемся к бдшке 
            using (var db = new LibraryContext())                                           
            {
                //ищем пользователя с таким логином и паролем
                var user = db.Users.FirstOrDefault(u => u.Login == Login && u.Password == password);                                    //линк-запрос в базу

                if (user != null)                                                                                                                           //если найден
                {
                    var mainWindow = new Views.MainWindow(user.FullName);                                                               //создаем главное окно, передаем ФИО

                    mainWindow.Show();       //показываем его
                    Application.Current.Windows[0].Close();                                                                             //закрыть текущее окно авторизации
                }
                else                         //если не найден
                {
                    MessageBox.Show("Неверный логин или пароль");                           
                }
            }
        }
    }
}