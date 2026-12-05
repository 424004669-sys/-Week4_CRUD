IF DB_ID('Week4_CRUD_DB') IS NULL
    CREATE DATABASE Week4_CRUD_DB;
GO

USE Week4_CRUD_DB;
GO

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

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (FullName, Course, YearLevel)
    VALUES
        ('Chrissy Mae Luna', 'BSIT', 1),
        ('Kathryn Bernardo', 'BSCS', 2),
        ('Nathan Garcia', 'BSIT', 3),
        ('Daniel Caesar', 'BSIS', 4);
END;
GO

SELECT * FROM dbo.Students;