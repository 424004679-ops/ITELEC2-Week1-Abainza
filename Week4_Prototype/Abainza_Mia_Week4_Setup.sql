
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

-- Display the student records
SELECT StudentId, FullName, Course, YearLevel
FROM dbo.Students;
GO
