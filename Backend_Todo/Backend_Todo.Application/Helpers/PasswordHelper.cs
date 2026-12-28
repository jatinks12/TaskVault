using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Backend_Todo.Application.Helpers
{
    public static class PasswordHelper
    {
        //Use when creating a user or changing a password
        public static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);

        // Use at login 
        public static bool Verify(string password, string storedHash) => BCrypt.Net.BCrypt.Verify(password, storedHash);
    }
}
