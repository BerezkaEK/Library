using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace Library.Infrastructure
{
    public class ViewModelBase : INotifyPropertyChanged    //для уведомления интерфейса
    {
        public event PropertyChangedEventHandler PropertyChanged;                                                                               //событие, на которое подписывается XAML
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)   //метод для оповещения интерфейса, что св-во изменилось 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}