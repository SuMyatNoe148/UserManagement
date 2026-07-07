using UserManagement.Models;

namespace UserManagement.Services
{
    /// <summary>
    /// Service interface for authentication operations
    /// Follows Interface Segregation Principle
    /// </summary>
    public interface IAuthenticationService
    {
        /// <summary>
        /// Registers a new user with hashed password
        /// </summary>
        AuthenticationResult Register(string username, string email, string password);

        /// <summary>
        /// Authenticates a user and returns a token if successful
        /// </summary>
        AuthenticationResult Login(string username, string password);

       
    }

    /// <summary>
    /// Result object for authentication operations
    /// </summary>
    public class AuthenticationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
    }
}
