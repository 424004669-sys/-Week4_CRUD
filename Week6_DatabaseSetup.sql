
USE master;
GO

IF DB_ID('Week4_CRUD_DB') IS NULL
BEGIN
    CREATE DATABASE Week4_CRUD_DB;
END;
GO
USE Week4_CRUD_DB;
GO

-- Create Students table
IF OBJECT_ID('dbo.Students', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL,

        CONSTRAINT CK_Students_YearLevel
            CHECK (YearLevel BETWEEN 1 AND 4)
    );
END;
GO

-- Insert sample student records
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students
        (FullName, Course, YearLevel)
    VALUES
        ('Alex Reyes', 'BSIT', 1),
        ('Jamie Cruz', 'BSCS', 2),
        ('Nathan Garcia', 'BSIT', 3),
        ('Sam Santos', 'BSIS', 4);
END;
GO

-- Create Users table
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Salt VARBINARY(16) NOT NULL,
        Hash VARBINARY(32) NOT NULL
    );
END;
GO

-- Verify both tables
SELECT * FROM dbo.Students;
SELECT * FROM dbo.Users;
GO
