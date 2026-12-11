-- Run in SSMS on the computer hosting the existing Yongco database.
-- This dedicated backup filename is overwritten on repeat runs.
USE master;
GO
SELECT SERVERPROPERTY('ProductVersion') AS SourceVersion,
       SERVERPROPERTY('ProductMajorVersion') AS SourceMajorVersion,
       SERVERPROPERTY('Edition') AS SourceEdition;
DECLARE @folder nvarchar(4000) = CONVERT(nvarchar(4000), SERVERPROPERTY('InstanceDefaultBackupPath'));
IF @folder IS NULL THROW 51000, 'Default backup directory not found. Set @folder to an existing SQL Server-writable folder.', 1;
DECLARE @file nvarchar(4000) = @folder + CASE WHEN RIGHT(@folder,1) = N'\' THEN N'' ELSE N'\' END + N'Yongco_Installer.bak';
BACKUP DATABASE [Yongco] TO DISK = @file WITH COPY_ONLY, INIT, CHECKSUM, STATS = 10;
RESTORE VERIFYONLY FROM DISK = @file WITH CHECKSUM;
SELECT @file AS BackupFileToCopy;
GO
