using System;
using System.Net.Mail;
using System.Text.RegularExpressions;
using UserManagement.Models;
using UserManagement.Repositories;

namespace UserManagement.Services
{
    /// <summary>
    /// Service implementation for authentication operations
    /// Follows Single Responsibility Principle - orchestrates authentication logic
    /// Uses Dependency Injection for repositories and services
    /// </summary>
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;

        public AuthenticationService(
            IUserRepository userRepository,
            IPasswordService passwordService)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _passwordService = passwordService ?? throw new ArgumentNullException(nameof(passwordService));
        }

        public AuthenticationResult Register(string username, string email, string password)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(username))
                return new AuthenticationResult { Success = false, Message = "Username is required." };

            if (string.IsNullOrWhiteSpace(email))
                return new AuthenticationResult { Success = false, Message = "Email is required." };
            if (!IsValidEmail(email))
                return new AuthenticationResult
                {
                    Success = false,
                    Message = "Please enter a valid email address."
                };
            if (string.IsNullOrWhiteSpace(password))
                return new AuthenticationResult { Success = false, Message = "Password is required." };

            if (password.Length < 8)
                return new AuthenticationResult { Success = false, Message = "Password must be at least 8 characters long." };

            // Check if user already exists
            if (_userRepository.UsernameExists(username))
                return new AuthenticationResult { Success = false, Message = "Username already exists." };

            if (_userRepository.EmailExists(email))
                return new AuthenticationResult { Success = false, Message = "Email already exists." };

            try
            {
                // Hash the password
                string hashedPassword = _passwordService.HashPassword(password);

                // Create user
                var user = new User
                {
                    Username = username,
                    Email = email,
                    PasswordHash = hashedPassword,
                    Salt = "", // BCrypt includes salt in hash
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                int userId = _userRepository.Add(user);
                user.Id = userId;

                return new AuthenticationResult
                {
                    Success = true,
                    Message = "Registration successful.",
                    User = user
                };
            }
            catch (Exception ex)
            {
                return new AuthenticationResult
                {
                    Success = false,
                    Message = $"Registration failed: {ex.Message}"
                };
            }
        }

        public AuthenticationResult Login(string email, string password)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(email))
                return new AuthenticationResult { Success = false, Message = "EMail is required." };

            if (!IsValidEmail(email))
                return new AuthenticationResult
                {
                    Success = false,
                    Message = "Please enter a valid email address."
                };

            if (string.IsNullOrWhiteSpace(password))
                return new AuthenticationResult { Success = false, Message = "Password is required." };

            try
            {
                // Get user by username
                var user = _userRepository.GetByEmail(email);

                if (user == null)
                    return new AuthenticationResult { Success = false, Message = "Invalid EMail or password." };

                // Check if user is active
                if (!user.IsActive)
                    return new AuthenticationResult { Success = false, Message = "Account has been deactivated." };

                // Verify password
                if (!_passwordService.VerifyPassword(password, user.PasswordHash))
                    return new AuthenticationResult { Success = false, Message = "Invalid username or password." };


                // Update last login
                _userRepository.UpdateLastLogin(user.Id);

                return new AuthenticationResult
                {
                    Success = true,
                    Message = "Login successful.",
                    User = user,
                };
            }
            catch (Exception ex)
            {
                return new AuthenticationResult
                {
                    Success = false,
                    Message = $"Login failed: {ex.Message}"
                };
            }
        }

        
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);

                // Additional check: domain must contain a dot
                string domain = addr.Host;

                return addr.Address == email &&
                       domain.Contains(".") &&
                       !domain.StartsWith(".") &&
                       !domain.EndsWith(".");
            }
            catch
            {
                return false;
            }
        }
    }

}
