using BookStoreApp.Models;
using System.Collections.Generic;

namespace BookStoreApp.Services
{
    public interface IBookService
    {
        List<Book> GetAllBooks(string? search = null);
        Book? GetBookById(int id);
    }
}
