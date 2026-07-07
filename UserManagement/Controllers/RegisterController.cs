using System;
using System.Windows.Forms;
using UserManagement.Models;
using UserManagement.Services;

namespace UserManagement.Controllers
{
    /// <summary>
    /// Controller implementation for registration operations
    /// Follows Single Responsibility Principle - handles registration logic and navigation
    /// Uses Dependency Injection for services
    /// </summary>
    public class RegisterController : IRegisterController
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly Form _parentForm;

        public RegisterController(IAuthenticationService authenticationService, Form parentForm)
        {
            _authenticationService = authenticationService ?? throw new ArgumentNullException(nameof(authenticationService));
            _parentForm = parentForm ?? throw new ArgumentNullException(nameof(parentForm));
        }

        public RegisterResult Register(string username, string email, string password, string confirmPassword)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(username))
                return new RegisterResult { Success = false, Message = "Username is required." };

            if (string.IsNullOrWhiteSpace(email))
                return new RegisterResult { Success = false, Message = "Email is required." };

            if (!IsValidEmail(email))
                return new RegisterResult { Success = false, Message = "Please enter a valid email address." };

            if (string.IsNullOrWhiteSpace(password))
                return new RegisterResult { Success = false, Message = "Password is required." };

            if (password.Length < 8)
                return new RegisterResult { Success = false, Message = "Password must be at least 8 characters long." };

            if (string.IsNullOrWhiteSpace(confirmPassword))
                return new RegisterResult { Success = false, Message = "Please confirm your password." };

            if (password != confirmPassword)
                return new RegisterResult { Success = false, Message = "Passwords do not match." };

            var result = _authenticationService.Register(username, email, password);

            if (result.Success)
            {
                return new RegisterResult
                {
                    Success = true,
                    Message = result.Message,
                    User = result.User
                };
            }

            return new RegisterResult
            {
                Success = false,
                Message = result.Message
            };
        }

        public void NavigateToLogin()
        {
            try
            {
                var loginForm = new Form1();
                loginForm.Show();
                _parentForm.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to navigate to login: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
