using BCrypt.Net;
using System;

namespace UserManagement.Services
{
    /// <summary>
    /// Service implementation for password hashing and verification using BCrypt
    /// Follows Single Responsibility Principle - only handles password operations
    /// </summary>
    public class PasswordService : IPasswordService
    {
        private const int WorkFactor = 12;

        /// <summary>
        /// Hashes a password using BCrypt
        /// </summary>
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be null or empty.", nameof(password));

            // BCrypt automatically handles salt generation and includes it in the hash
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: WorkFactor);
        }

        /// <summary>
        /// Verifies a password against a hashed password
        /// </summary>
        public bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (string.IsNullOrWhiteSpace(hashedPassword))
                return false;

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }
            catch
            {
                return false;
            }
        }
    }
}
