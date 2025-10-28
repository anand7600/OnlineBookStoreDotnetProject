using BookStoreApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookStoreApp.Services
{
    public class BookService : IBookService
    {
        // In-memory list of books (moved from controller)
        private readonly List<Book> _books = new List<Book>
        {
            new Book{ Id=1, Title="The Midnight Library", Author=new Author{ Name="Matt Haig" }, Publisher=new Publisher{ Name="Canongate" }, Edition="Special Edition", Price=14.99m, ImageUrl="/images/covers/midnight-library.jpg" },
            new Book{ Id=2, Title="Project Hail Mary", Author=new Author{ Name="Andy Weir" }, Publisher=new Publisher{ Name="Ballantine Books" }, Price=16.99m, ImageUrl="/images/covers/project-hail-mary.jpg" },
            new Book{ Id=3, Title="Where the Crawdads Sing", Author=new Author{ Name="Delia Owens" }, Publisher=new Publisher{ Name="G.P. Putnam's Sons" }, Price=12.99m, ImageUrl="/images/covers/crawdads-sing.jpg" },
            new Book{ Id=4, Title="Educated", Author=new Author{ Name="Tara Westover" }, Publisher=new Publisher{ Name="Random House" }, Price=15.00m, ImageUrl="/images/covers/educated.jpg" },
            new Book{ Id=5, Title="The Silent Patient", Author=new Author{ Name="Alex Michaelides" }, Publisher=new Publisher{ Name="Celadon Books" }, Edition="International Edition", Price=13.50m, ImageUrl="/images/covers/silent-patient.jpg" },
            new Book{ Id=6, Title="A Gentleman in Moscow", Author=new Author{ Name="Amor Towles" }, Publisher=new Publisher{ Name="Viking Press" }, Price=17.00m, ImageUrl="/images/covers/gentleman-moscow.jpg" },
            new Book{ Id=7, Title="Circe", Author=new Author{ Name="Madeline Miller" }, Publisher=new Publisher{ Name="Little, Brown and Company" }, Edition="Collector’s Edition", Price=14.99m, ImageUrl="/images/covers/circe.jpg" },
            new Book{ Id=8, Title="The Night Circus", Author=new Author{ Name="Erin Morgenstern" }, Publisher=new Publisher{ Name="Doubleday" }, Price=16.00m, ImageUrl="/images/covers/night-circus.jpg" },
            new Book{ Id=9, Title="The Song of Achilles", Author=new Author{ Name="Madeline Miller" }, Publisher=new Publisher{ Name="Ecco Press" }, Price=11.99m, ImageUrl="/images/covers/song-of-achilles.jpg" },
            new Book{ Id=10, Title="Tomorrow, and Tomorrow, and Tomorrow", Author=new Author{ Name="Gabrielle Zevin" }, Publisher=new Publisher{ Name="Knopf" }, Edition="First Print", Price=18.50m, ImageUrl="/images/covers/tomorrow.jpg" }
        };

        public List<Book> GetAllBooks(string? search = null)
        {
            if (string.IsNullOrEmpty(search))
                return _books;

            return _books
                .Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                            b.Author.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Book? GetBookById(int id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }
    }
}
