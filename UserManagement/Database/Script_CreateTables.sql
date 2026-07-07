-- Create UserManagementDB database if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'UserManagementDB')
BEGIN
    CREATE DATABASE UserManagementDB;
END
GO

USE UserManagementDB;
GO

-- Create Users table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) UNIQUE NOT NULL,
        Email NVARCHAR(100) UNIQUE NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        Salt NVARCHAR(255) NOT NULL,
        CreatedAt DATETIME DEFAULT GETDATE() NOT NULL,
        LastLoginAt DATETIME NULL,
        IsActive BIT DEFAULT 1 NOT NULL
    );
    
    -- Create index on Username for faster login lookups
    CREATE INDEX IX_Users_Username ON Users(Username);
    
    -- Create index on Email for faster registration lookups
    CREATE INDEX IX_Users_Email ON Users(Email);
END
GO

-- Create UserTokens table for storing JWT tokens
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserTokens')
BEGIN
    CREATE TABLE UserTokens (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Token NVARCHAR(500) NOT NULL,
        ExpiresAt DATETIME NOT NULL,
        CreatedAt DATETIME DEFAULT GETDATE() NOT NULL,
        IsRevoked BIT DEFAULT 0 NOT NULL,
        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
    );
    
    -- Create index on Token for faster token validation
    CREATE INDEX IX_UserTokens_Token ON UserTokens(Token);
    
    -- Create index on UserId for user token lookups
    CREATE INDEX IX_UserTokens_UserId ON UserTokens(UserId);
END
GO

PRINT 'Database tables created successfully!';
