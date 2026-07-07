using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using UserManagement.Models;

namespace UserManagement.Repositories
{
    /// <summary>
    /// Repository implementation for User data access
    /// Follows Single Responsibility Principle - only handles user data operations
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public int Add(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = @"INSERT INTO Users (Username, Email, PasswordHash, Salt, CreatedAt, IsActive) 
                                      VALUES (@Username, @Email, @PasswordHash, @Salt, @CreatedAt, @IsActive);
                                      SELECT CAST(scope_identity() AS int);";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    command.Parameters.AddWithValue("@Salt", user.Salt);
                    command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
                    command.Parameters.AddWithValue("@IsActive", user.IsActive);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public User GetByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = @"SELECT Id, Username, Email, PasswordHash, Salt, CreatedAt, LastLoginAt, IsActive 
                                      FROM Users WHERE Username = @Username";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapFromReader(reader);
                    }
                }
            }
            return null;
        }

        public User GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = @"SELECT Id, Username, Email, PasswordHash, Salt, CreatedAt, LastLoginAt, IsActive 
                                      FROM Users WHERE Email = @Email";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapFromReader(reader);
                    }
                }
            }
            return null;
        }

        public User GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = @"SELECT Id, Username, Email, PasswordHash, Salt, CreatedAt, LastLoginAt, IsActive 
                                      FROM Users WHERE Id = @Id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapFromReader(reader);
                    }
                }
            }
            return null;
        }

        public bool UsernameExists(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        public bool EmailExists(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);
                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }

        public void UpdateLastLogin(int userId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = "UPDATE Users SET LastLoginAt = GETDATE() WHERE Id = @UserId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public IEnumerable<User> GetAll()
        {
            var users = new List<User>();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                const string query = @"SELECT Id, Username, Email, PasswordHash, Salt, CreatedAt, LastLoginAt, IsActive 
                                      FROM Users 
                                        WHERE IsActive = 1
                                        ORDER BY CreatedAt DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(MapFromReader(reader));
                        }
                    }
                }
            }

            return users;
        }

        private User MapFromReader(SqlDataReader reader)
        {
            return new User
            {
                Id = Convert.ToInt32(reader["Id"]),
                Username = reader["Username"].ToString(),
                Email = reader["Email"].ToString(),
                PasswordHash = reader["PasswordHash"].ToString(),
                Salt = reader["Salt"].ToString(),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                LastLoginAt = reader["LastLoginAt"] as DateTime?,
                IsActive = Convert.ToBoolean(reader["IsActive"])
            };
        }

        public void Update(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                const string query = @"
                            UPDATE Users
                            SET Username = @Username,
                                Email = @Email
                            WHERE Id = @Id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", user.Id);
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Email", user.Email);

                    command.ExecuteNonQuery();
                }
            }
        }


        public void Delete(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                const string query =
                    "UPDATE Users SET IsActive = 0 WHERE Id = @Id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
