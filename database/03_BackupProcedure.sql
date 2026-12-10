-- ============================================================================
-- SQL Server Backup Stored Procedure for TheatreAdsDb
-- Can be triggered from Admin Panel -> System Settings or SQL Server Agent
-- ============================================================================
USE [TheatreAdsDb];
GO

CREATE OR ALTER PROCEDURE dbo.usp_BackupTheatreAdsDatabase
    @BackupDirectory NVARCHAR(400)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FileName NVARCHAR(500);
    DECLARE @Timestamp NVARCHAR(32) = REPLACE(REPLACE(CONVERT(NVARCHAR(19), GETUTCDATE(), 120), ':', ''), ' ', '_');
    SET @Timestamp = REPLACE(@Timestamp, '-', '');

    IF RIGHT(@BackupDirectory, 1) <> '\'
        SET @BackupDirectory = @BackupDirectory + '\';

    SET @FileName = @BackupDirectory + N'TheatreAdsDb_' + @Timestamp + N'.bak';

    BACKUP DATABASE [TheatreAdsDb]
    TO DISK = @FileName
    WITH FORMAT, INIT, NAME = N'TheatreAdsDb-Full Database Backup';

    SELECT @FileName AS BackupFilePath;
END
GO
