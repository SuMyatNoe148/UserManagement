# User Management System - Secure Authentication

A secure Windows Forms application with user registration and login functionality using BCrypt password hashing and JWT token authentication. Built following **SOLID principles**, **OOP best practices**, and **MVC pattern**.

## Features

- **Secure Password Storage**: Passwords are hashed using BCrypt (work factor 12) - never stored in plain text
- **JWT Token Authentication**: Generates and validates JWT tokens for secure session management
- **Database Integration**: SQL Server database with proper indexing and foreign key constraints
- **Input Validation**: Client-side validation for username, email, and password
- **Account Management**: Track user creation date, last login, and account status
- **Clean Architecture**: Follows SOLID principles, OOP, and MVC pattern
- **Dependency Injection**: Service Locator pattern for managing dependencies

## Architecture

### SOLID Principles Applied

- **Single Responsibility Principle (SRP)**: Each class has one reason to change
  - `UserRepository` - only handles user data operations
  - `PasswordService` - only handles password hashing
  - `LoginController` - only handles login logic and navigation

- **Open/Closed Principle (OCP)**: Open for extension, closed for modification
  - Interfaces allow for multiple implementations
  - New authentication methods can be added without modifying existing code

- **Liskov Substitution Principle (LSP)**: Derived classes can substitute base classes
  - All repository implementations can be used interchangeably via interfaces

- **Interface Segregation Principle (ISP)**: Clients don't depend on unused interfaces
  - Separate interfaces for `IUserRepository` and `ITokenRepository`
  - Separate interfaces for `IPasswordService` and `ITokenService`

- **Dependency Inversion Principle (DIP)**: Depend on abstractions, not concretions
  - Controllers depend on interfaces, not concrete implementations
  - Services are injected via Service Locator

### MVC Pattern

- **Model**: `User` class and data models
- **View**: `Form1` (Login), `Form2` (Register), `MainForm` (Dashboard)
- **Controller**: `LoginController`, `RegisterController` handle business logic

### Layered Architecture

```
┌─────────────────────────────────────┐
│         Presentation Layer          │
│  (Forms: Form1, Form2, MainForm)    │
└─────────────────────────────────────┘
                ↓
┌─────────────────────────────────────┐
│          Controller Layer           │
│  (LoginController, RegisterController) │
└─────────────────────────────────────┘
                ↓
┌─────────────────────────────────────┐
│           Service Layer             │
│  (AuthenticationService, etc.)      │
└─────────────────────────────────────┘
                ↓
┌─────────────────────────────────────┐
│         Repository Layer            │
│  (UserRepository, TokenRepository)  │
└─────────────────────────────────────┘
                ↓
┌─────────────────────────────────────┐
│           Database Layer            │
│         (SQL Server)                │
└─────────────────────────────────────┘
```

## Setup Instructions

### 1. Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Open the file `UserManagement/Database/Script_CreateTables.sql`
3. Replace `YOUR_SERVER_NAME` in the connection string if needed (see step 2)
4. Execute the script to create:
   - `UserManagementDB` database
   - `Users` table with indexes
   - `UserTokens` table for token management

### 2. Configure Database Connection

1. Open `UserManagement/App.config`
2. Replace `YOUR_SERVER_NAME` with your actual SQL Server instance name:
   - For local SQL Server Express: `Server=.\SQLEXPRESS;Database=UserManagementDB;Integrated Security=True;`
   - For named instance: `Server=YOUR_SERVER_NAME\SQLEXPRESS;Database=UserManagementDB;Integrated Security=True;`
   - For default instance: `Server=.;Database=UserManagementDB;Integrated Security=True;`

### 3. Restore NuGet Packages

Open the project in Visual Studio and restore NuGet packages:
- Right-click on the solution → "Restore NuGet Packages"
- Or run: `dotnet restore` (if using .NET CLI)

### 4. Build and Run

1. Build the solution in Visual Studio (Ctrl+Shift+B)
2. Run the application (F5)
3. The application will start with Form1 (Login)

## Usage

### Registration (Form2)

1. Click "Register" on Form1 (Login)
2. Fill in:
   - Username (required, unique)
   - Email (required, unique, valid format)
   - Password (minimum 8 characters)
   - Confirm Password (must match)
3. Click "Register" to create account
4. Password is automatically hashed using BCrypt before storage

### Login (Form1)

1. Enter your username and password
2. Click "Login"
3. On successful authentication:
   - Password is verified against the stored hash
   - JWT token is generated (valid for 24 hours)
   - Token is stored in database
   - Last login timestamp is updated
   - User is redirected to dashboard

### Dashboard (MainForm)

- View user information (username, email, ID, creation date, last login)
- View your JWT token
- Validate token to check if it's still valid
- Logout to return to login screen

## Security Features

### Password Hashing
- Uses BCrypt.Net with work factor 12
- Automatically generates and includes salt in the hash
- No plain text passwords are ever stored

### JWT Tokens
- HMAC SHA256 signing algorithm
- 24-hour token expiration
- Includes user claims (ID, username, email)
- Tokens stored in database for revocation capability

### Database Security
- Parameterized queries to prevent SQL injection
- Unique constraints on username and email
- Foreign key constraints for data integrity
- Indexed columns for performance

## Project Structure

```
UserManagement/
├── Controllers/
│   ├── ILoginController.cs          # Login controller interface
│   ├── IRegisterController.cs       # Register controller interface
│   ├── LoginController.cs           # Login controller implementation
│   └── RegisterController.cs        # Register controller implementation
├── Database/
│   └── Script_CreateTables.sql     # SQL script to create database tables
├── DependencyInjection/
│   └── ServiceLocator.cs           # Service Locator for DI
├── Forms/
│   ├── MainForm.cs                  # Dashboard after successful login
│   └── MainForm.Designer.cs         # Dashboard UI designer
├── Models/
│   └── User.cs                      # User data model
├── Repositories/
│   ├── ITokenRepository.cs          # Token repository interface
│   ├── IUserRepository.cs           # User repository interface
│   ├── TokenRepository.cs           # Token repository implementation
│   └── UserRepository.cs            # User repository implementation
├── Services/
│   ├── AuthenticationService.cs      # Authentication service
│   ├── IAuthenticationService.cs    # Authentication service interface
│   ├── IPasswordService.cs          # Password service interface
│   ├── ITokenService.cs             # Token service interface
│   ├── PasswordService.cs           # BCrypt password hashing
│   └── TokenService.cs              # JWT token generation/validation
├── App.config                       # Database connection string
├── DatabaseHelper.cs                # Database connection helper
├── Form1.cs                         # Login form (View)
├── Form1.Designer.cs                # Login form UI designer
├── Form2.cs                         # Register form (View)
├── Form2.Designer.cs                # Register form UI designer
└── Program.cs                       # Application entry point
```

## Important Notes

- **Secret Key**: The JWT secret key in `ServiceLocator.cs` should be changed to a secure random key in production
- **Connection String**: Update the connection string in `App.config` with your SQL Server details
- **SQL Server**: Ensure SQL Server is running and you have permissions to create databases
- **Token Storage**: Tokens are stored in the database for revocation capability
- **DI Container**: Currently using Service Locator pattern; consider using a proper DI container (Unity, Autofac) for production

## Troubleshooting

### "Database connection failed"
- Check that SQL Server is running
- Verify the connection string in App.config
- Ensure you have permissions to create databases

### "Username or email already exists"
- The username or email is already registered
- Try logging in with existing credentials or use different credentials

### "Invalid username or password"
- Check your credentials
- Ensure the account is active (not deactivated)

### Build Errors
- Restore NuGet packages
- Ensure .NET Framework 4.7.2 is installed
- Check that all files are included in the project
