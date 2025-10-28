using BookStoreApp.Models;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Linq;

namespace BookStoreApp.Services
{
    public class UserService : IUserService
    {
        private readonly List<User> _users = new List<User>();
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();
        private int _nextId = 1;

        public User? CreateUser(string username, string password)
        {
            if (_users.Any(u => u.Username == username))
                return null; // username taken

            var user = new User
            {
                Id = _nextId++,
                Username = username
            };

            user.PasswordHash = _hasher.HashPassword(user, password);
            _users.Add(user);
            return user;
        }

        public User? ValidateCredentials(string username, string password)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            if (user == null)
                return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result == PasswordVerificationResult.Success ? user : null;
        }

        public User? GetByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }
    }
}
