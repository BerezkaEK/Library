using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Library.Models
{
    //наследуется от DbContext
    public class LibraryContext : DbContext
    {
        public DbSet<User> Users { get; set; }                                                                                                              //DbSet - это таблицы в бд
        public DbSet<Book> Books { get; set; }                                                                         //каждое свойство DbSet<T> создаст таблицу с именем этого свойства 
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        //настройка подключения
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=library.db");
        }
    }
}