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
    public partial class ReaderFormWindow : Window
    {
        private Reader _reader;                                                                                                         //если null - добавление, иначе - редачим

        public ReaderFormWindow(Reader reader)
        {
            InitializeComponent();
            _reader = reader;

            if (_reader != null) //заполнить поля для редактирования
            {
                NameBox.Text = _reader.FullName;
                PhoneBox.Text = _reader.Phone;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text)) //валидация
            {
                MessageBox.Show("Введите ФИО"); return;
            }

            using (var db = new LibraryContext())
            {
                if (_reader == null) //добавление
                {
                    var newReader = new Reader { FullName = NameBox.Text, Phone = PhoneBox.Text };
                    db.Readers.Add(newReader);
                }
                else //редактирование
                {
                    var r = db.Readers.Find(_reader.Id);
                    r.FullName = NameBox.Text;
                    r.Phone = PhoneBox.Text;
                }
                db.SaveChanges();
            }
            DialogResult = true;
        }
    }
}