using UserManagement.Models;

namespace UserManagement.Controllers
{
    /// <summary>
    /// Controller interface for registration operations
    /// Follows Interface Segregation Principle
    /// </summary>
    public interface IRegisterController
    {
        /// <summary>
        /// Attempts to register a new user
        /// </summary>
        RegisterResult Register(string username, string email, string password, string confirmPassword);

        /// <summary>
        /// Navigates to the login form
        /// </summary>
        void NavigateToLogin();
    }

    /// <summary>
    /// Result object for registration operations
    /// </summary>
    public class RegisterResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
    }
}
