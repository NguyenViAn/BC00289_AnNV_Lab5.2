using System;
using System.Collections.Generic;

namespace Lab5
{
    /// <summary>
    /// Manages user registration and login (in-memory, case-sensitive) for Lab 2 requirements.
    /// </summary>
    public class UserManager
    {
        private readonly List<User> _users = new List<User>();

        /// <summary>
        /// Registers a new user.
        /// - Throws ArgumentException if username/password is empty, null, or whitespace.
        /// - Duplicate username (case-sensitive) -> returns false (not added).
        /// - Success -> adds user and returns true.
        /// </summary>
        public bool Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Username or password cannot be empty.");

            if (_users.Exists(u => u.Username == username))
                return false;

            _users.Add(new User { Username = username, Password = password });
            return true;
        }

        /// <summary>
        /// Login (exact match for both Username & Password).
        /// </summary>
        public bool Login(string username, string password)
        {
            return _users.Exists(u => u.Username == username && u.Password == password);
        }
    }
}
