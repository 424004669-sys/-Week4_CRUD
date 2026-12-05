USE Week4_Audit_DB;
GO

TRUNCATE TABLE dbo.Students;
GO

INSERT INTO dbo.Students (FullName, Course, YearLevel)
VALUES
    ('Chrissy Mae Luna','BSIT', 1),
    ('Kathryn Bernardo','BSCS', 2),
    ('Nathan Garcia', 'BSIT', 3),
    ('Daniel Caesar', 'BSIS', 4);
GO

SELECT * FROM dbo.Students;