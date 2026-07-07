using System;
using System.Collections.Generic;
using UserManagement.Models;

namespace UserManagement.Repositories
{
    /// <summary>
    /// Repository interface for User data access operations
    /// Follows Interface Segregation and Dependency Inversion principles
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Adds a new user to the database
        /// </summary>
        int Add(User user);

        /// <summary>
        /// Gets a user by their username
        /// </summary>
        User GetByUsername(string username);

        /// <summary>
        /// Gets a user by their email
        /// </summary>
        User GetByEmail(string email);

        /// <summary>
        /// Gets a user by their ID
        /// </summary>
        User GetById(int id);

        /// <summary>
        /// Checks if a username already exists
        /// </summary>
        bool UsernameExists(string username);

        /// <summary>
        /// Checks if an email already exists
        /// </summary>
        bool EmailExists(string email);

        /// <summary>
        /// Updates the last login timestamp for a user
        /// </summary>
        void UpdateLastLogin(int userId);

        /// <summary>
        /// Gets all users (for admin purposes)
        /// </summary>
        /// 
        void Update(User user);

        void Delete(int id);
        IEnumerable<User> GetAll();
    }
}
