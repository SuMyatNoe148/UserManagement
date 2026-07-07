using System;
using System.Windows.Forms;
using UserManagement.DependencyInjection;
using UserManagement.Models;
using UserManagement.Services;

namespace UserManagement.Controllers
{
    /// <summary>
    /// Controller implementation for login operations
    /// Follows Single Responsibility Principle - handles login logic and navigation
    /// Uses Dependency Injection for services
    /// </summary>
    public class LoginController : ILoginController
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly Form _parentForm;

        public LoginController(IAuthenticationService authenticationService, Form parentForm)
        {
            _authenticationService = authenticationService ?? throw new ArgumentNullException(nameof(authenticationService));
            _parentForm = parentForm ?? throw new ArgumentNullException(nameof(parentForm));
        }

        public LoginResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                return new LoginResult { Success = false, Message = "EMail is required." };

            if (string.IsNullOrWhiteSpace(password))
                return new LoginResult { Success = false, Message = "Password is required." };

            var result = _authenticationService.Login(email, password);

            if (result.Success)
            {
                return new LoginResult
                {
                    Success = true,
                    Message = result.Message,
                    User = result.User
                };
            }

            return new LoginResult
            {
                Success = false,
                Message = result.Message
            };
        }

        public void NavigateToRegister()
        {
            try
            {
                var registerForm = new Form2();
                registerForm.Show();
                _parentForm.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to navigate to registration: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void NavigateToWelcome(User user)
        {
            try
            {
                var welcomeForm = new Forms.welcome(user);

                welcomeForm.Show();

                _parentForm.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to navigate to welcome page: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
