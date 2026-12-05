using System;
using System.Collections.Generic;
using System.Text;

namespace Library.Models
{
    public class User   
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int TotalCopies { get; set; }            //всего книг в наличии
        public int AvailableCopies { get; set; }        //сколько есть на полках (типо не выданы еще)
    }

    public class Reader    //читатель
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
    }

    public class Loan    //выдачи    кто, что и когда взял
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }                                                                                                                          //связь с книгой
        public int ReaderId { get; set; }
        public Reader Reader { get; set; }                                                                                                                      //связь с читателем
        public DateTime IssueDate { get; set; }             //дата выдачи 
        public DateTime? ReturnDate { get; set; }                                                                                                           //null, если еще не вернули
    }

    public class Reservation //бронирование
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; }
        public int ReaderId { get; set; }
        public Reader Reader { get; set; }
        public DateTime ReservationDate { get; set; }   //когда забронировали
    }
}