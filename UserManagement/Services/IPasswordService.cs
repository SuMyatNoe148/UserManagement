namespace UserManagement.Services
{
    /// <summary>
    /// Service interface for password hashing and verification
    /// Follows Interface Segregation Principle
    /// </summary>
    public interface IPasswordService
    {
        /// <summary>
        /// Hashes a password using a secure hashing algorithm
        /// </summary>
        string HashPassword(string password);

        /// <summary>
        /// Verifies a password against a hashed password
        /// </summary>
        bool VerifyPassword(string password, string hashedPassword);
    }
}
