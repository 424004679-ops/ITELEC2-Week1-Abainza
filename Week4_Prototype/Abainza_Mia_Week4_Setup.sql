
-- Week 4 Setup SQL
-- Student Records Management System

USE master;
GO

IF DB_ID('Week4DB') IS NULL
BEGIN
    CREATE DATABASE Week4DB;
END;
GO

USE Week4DB;
GO

-- Create Students table
IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL
            CHECK (YearLevel BETWEEN 1 AND 4)
    );
END;
GO

-- Insert sample records only if the table is empty
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (FullName, Course, YearLevel)
    VALUES
        ('Alex Rivera', 'BSIT', 3),
        ('Jamie Cruz', 'BSIT', 2),
        ('Taylor Santos', 'BSCS', 1);
END;
GO

-- Create Users table for secure login
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Salt VARBINARY(16) NOT NULL,
        Hash VARBINARY(32) NOT NULL
    );
END;
GO

-- Display student records
SELECT StudentId, FullName, Course, YearLevel
FROM dbo.Students;
GO

-- Display Users table structure
SELECT UserId, Username, Salt, Hash
FROM dbo.Users;
GO
