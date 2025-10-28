using BookStoreApp.Models;
using System.Collections.Generic;

namespace BookStoreApp.Services
{
    public interface IUserService
    {
        // Returns created user, or null if username exists
        User? CreateUser(string username, string password);

        // Returns the user if credentials are valid, otherwise null
        User? ValidateCredentials(string username, string password);

        User? GetByUsername(string username);
    }
}
