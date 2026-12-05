USE Week4_CRUD_DB;
GO

DELETE FROM dbo.Students
WHERE StudentId > 4;

SELECT * FROM dbo.Students;