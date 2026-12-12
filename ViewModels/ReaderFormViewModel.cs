using Library.Infrastructure;
using Library.Models;
using System;
using System.Windows;
using System.Windows.Input;

namespace Library.ViewModels
{
    public class ReaderFormViewModel : ViewModelBase
    {
        private Reader _reader;                                                                                                     //если null - добавление, иначе - редачим
        private Action _closeAction;                                                                                                //действие для закрытия окна

        public string FullName { get; set; }
        public string Phone { get; set; }

        public ICommand SaveCommand { get; set; }

        public ReaderFormViewModel(Reader reader, Action closeAction)
        {
            _reader = reader;
            _closeAction = closeAction;
            SaveCommand = new RelayCommand(Save);

            if (_reader != null) //заполнить поля для редактирования
            {
                FullName = _reader.FullName;
                Phone = _reader.Phone;
            }
        }

        private void Save(object obj)
        {
            if (string.IsNullOrWhiteSpace(FullName))    //валидация
            {
                MessageBox.Show("Введите ФИО");
                return;
            }

            using (var db = new LibraryContext())
            {
                if (_reader == null) //добавление
                {
                    var newReader = new Reader { FullName = FullName, Phone = Phone };
                    db.Readers.Add(newReader);
                }
                else //редактирование
                {
                    var r = db.Readers.Find(_reader.Id);
                    r.FullName = FullName;
                    r.Phone = Phone;
                }
                db.SaveChanges();
            }

            _closeAction?.Invoke(); //закрываем окно
        }
    }
}