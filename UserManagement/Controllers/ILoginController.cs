using UserManagement.Models;

namespace UserManagement.Controllers
{
    /// <summary>
    /// Controller interface for login operations
    /// Follows Interface Segregation Principle
    /// </summary>
    public interface ILoginController
    {
        /// <summary>
        /// Attempts to login a user with the provided credentials
        /// </summary>
        LoginResult Login(string username, string password);

        /// <summary>
        /// Navigates to the registration form
        /// </summary>
        void NavigateToRegister();

        /// <summary>
        /// Navigates to the main dashboard after successful login
        /// </summary>
        void NavigateToWelcome(User user);
    }

    /// <summary>
    /// Result object for login operations
    /// </summary>
    public class LoginResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
    }
}
