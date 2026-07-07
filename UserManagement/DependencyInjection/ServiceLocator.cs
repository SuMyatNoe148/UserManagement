using System;
using System.Configuration;
using UserManagement.Controllers;
using UserManagement.Repositories;
using UserManagement.Services;

namespace UserManagement.DependencyInjection
{
    /// <summary>
    /// Service Locator for dependency injection
    /// Follows Service Locator pattern to manage dependencies
    /// In a production application, consider using a proper DI container like Unity or Autofac
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly string _connectionString;
        private static readonly string _jwtSecretKey;

        private static IUserRepository _userRepository;
        private static IPasswordService _passwordService;
        private static IAuthenticationService _authenticationService;

        static ServiceLocator()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["UserManagementDB"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("Database connection string 'UserManagementDB' not found in App.config");
            }

            // In production, store this securely (e.g., in Azure Key Vault or environment variables)
            _jwtSecretKey = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
        }

        public static IUserRepository UserRepository
        {
            get
            {
                if (_userRepository == null)
                {
                    _userRepository = new UserRepository(_connectionString);
                }
                return _userRepository;
            }
        }


        public static IPasswordService PasswordService
        {
            get
            {
                if (_passwordService == null)
                {
                    _passwordService = new PasswordService();
                }
                return _passwordService;
            }
        }

        public static IAuthenticationService AuthenticationService
        {
            get
            {
                if (_authenticationService == null)
                {
                    _authenticationService = new AuthenticationService(
                        UserRepository,
                        PasswordService);
                }
                return _authenticationService;
            }
        }

        public static ILoginController GetLoginController(System.Windows.Forms.Form parentForm)
        {
            return new LoginController(AuthenticationService, parentForm);
        }

        public static IRegisterController GetRegisterController(System.Windows.Forms.Form parentForm)
        {
            return new RegisterController(AuthenticationService, parentForm);
        }

        /// <summary>
        /// Resets all services (useful for testing)
        /// </summary>
        public static void Reset()
        {
            _userRepository = null;
            _passwordService = null;
            _authenticationService = null;
        }
    }
}
