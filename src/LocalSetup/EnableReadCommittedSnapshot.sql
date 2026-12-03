/*
    Enables READ_COMMITTED_SNAPSHOT on all local databases used by the system acceptance tests.

    Why: Azure SQL Database has READ_COMMITTED_SNAPSHOT ON by default, so readers never block writers.
    A locally published database has it OFF. Without it, services such as Earnings can block each other
    (and with long command timeouts the tests then time out in setup).

    Run this after every database publish - a publish can switch it back off
    (unless "Deploy database properties" is unticked / ScriptDatabaseOptions=False).

    Edit the list below if your local database names differ. Missing databases are skipped.
    WITH ROLLBACK IMMEDIATE disconnects any open sessions on each database while the setting is applied.
*/
SET NOCOUNT ON;

DECLARE @Databases TABLE (Name SYSNAME);
INSERT INTO @Databases (Name) VALUES
    (N'SFA.DAS.Funding.ApprenticeshipEarnings.Database'),
    (N'SFA.DAS.Learning.Database'),
    (N'SFA.DAS.Apprenticeships.Database'),
    (N'SFA.DAS.LearnerData.Database'),
    (N'SFA.DAS.Courses.Database');

DECLARE @Name SYSNAME, @Sql NVARCHAR(MAX);

DECLARE db_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT Name FROM @Databases;
OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @Name;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF DB_ID(@Name) IS NULL
        PRINT N'SKIPPED (not found): ' + @Name;
    ELSE IF EXISTS (SELECT 1 FROM sys.databases WHERE name COLLATE DATABASE_DEFAULT = @Name COLLATE DATABASE_DEFAULT AND is_read_committed_snapshot_on = 1)
        PRINT N'ALREADY ON:          ' + @Name;
    ELSE
    BEGIN
        SET @Sql = N'ALTER DATABASE ' + QUOTENAME(@Name) + N' SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;';
        EXEC sys.sp_executesql @Sql;
        PRINT N'ENABLED:             ' + @Name;
    END

    FETCH NEXT FROM db_cursor INTO @Name;
END

CLOSE db_cursor;
DEALLOCATE db_cursor;

SELECT d.name, d.is_read_committed_snapshot_on
FROM sys.databases d
JOIN @Databases l ON l.Name COLLATE DATABASE_DEFAULT = d.name COLLATE DATABASE_DEFAULT
ORDER BY d.name;
