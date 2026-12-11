# YuaYoPOS: GitHub and standalone installer

This kit retains the existing DBML solution, database schema and development connection string. It adds a database backup script, Inno Setup definition, database initializer and build script. It does not contain your live database backup, Microsoft's runtime MSI or a compiled setup executable. Build and test on Windows 10/11 x64. The standalone copy uses a private LocalDB instance named YuaYoPOS for each Windows account; it does not synchronize with the original server.

## 1. Prepare your demonstration data

Use SSMS to confirm the database has only data and credentials approved for submission. Never distribute a production database or an installer containing confidential records/password hashes. If necessary create a sanitized demo copy on a separate instance before exporting. Confirm the demo account works. Execute Database/03_BackupForInstaller.sql on the SQL Server hosting Yongco. Copy the backup path returned by SSMS to Installer/Payload/Yongco.bak. SQL Server writes the backup on the server, not necessarily the SSMS client machine. The dedicated backup filename is overwritten when you rerun the script. The backup includes schema, views and existing data. It does not include SQL Server logins; the app uses Windows authentication for SQL Server and its own Users table for app login.

## 2. Obtain the runtime

Install Inno Setup 6.3 or later in the 6.x series from https://jrsoftware.org/isdl.php. Obtain the official x64 SqlLocalDB.msi from Microsoft SQL Server Express installation media (https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb). Select Download Media > LocalDB when available. Copy the MSI to Installer/Payload/SqlLocalDB.msi. Check the Microsoft license/redistribution terms before distributing it, and agree to the terms for installation. The initializer verifies the Microsoft digital signature before elevating the MSI installer. Only the MSI installation needs administrator consent. The application runs under the installing Windows user, so do not run the main setup as administrator or a different user. A supported .NET Framework 4.8 or later must already be installed; the installer checks for it.

The LocalDB runtime must be the same SQL Server major version as the backup or newer. SQL Server 2019 = 15; 2022 = 16; 2025 = 17. The script checks the actual running engine before restoring. The default build parameter assumes a 2022 MSI. Install the same or newer version and supply the matching build parameter. LocalDB limitations apply (including Express database size and unsupported features). The supplied Yongco schema is intended for a small demo database.

## 3. Compile

Open YuaYoPOS.sln, select Release, then Build > Rebuild Solution. Confirm zero errors and test the existing application before creating an installer. Open Windows PowerShell at the folder containing the solution and run:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Installer\Build-Installer.ps1 -LocalDbMajor 16
```

Use 17 instead for a SQL Server 2025 runtime, or 15 for 2019. The script copies the Release output into Installer/Staging, changes only the staged configuration to `(localdb)\YuaYoPOS`, and compiles the Inno script. The development project keeps localhost. The result is Installer/Output/YuaYoPOS_Setup.exe. If Inno Setup is installed in a nonstandard location, put its ISCC.exe on PATH before running the command. No database credentials are passed in the command.

## 4. Test the installer

Test on a clean Windows x64 computer/VM with .NET Framework 4.8+ under a standard user (administrator approval may be needed for the MSI). Double-click setup normally. Allow the runtime installation if prompted; if a restart is required, restart and rerun setup. The setup creates the per-user LocalDB instance and restores the full backup if Yongco does not already exist. The app is installed under %LOCALAPPDATA%\Programs\YuaYoPOS by default, while the database files are stored separately under %LOCALAPPDATA%\YuaYoPOS\Database. On repeat setup, the existing database is not overwritten. Uninstall leaves the database and runtime intact. To troubleshoot, read %LOCALAPPDATA%\YuaYoPOS\DatabaseSetup.log. Do not delete database files to fix an error; back up first. Test login (original demo credentials if unchanged: admin / Admin@123), compare counts and products to source, create a new test item, restart, and reinstall to confirm the item remains. Test an uninstall and reinstall as well. No Windows compilation, MSI execution or SQL restore was performed while preparing this kit.

## 5. Submit to GitHub

Create a new empty repository called YuaYoPOS (private if allowed; invite your instructor). Do not initialize it with a README if you are pushing an existing folder. From the solution folder in a Git terminal or Windows PowerShell:

```powershell
git init
git add .
git status
git commit -m "Initial YuaYoPOS DBML and installer project"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YuaYoPOS.git
git push -u origin main
```

If an existing repository already has an origin, inspect `git remote -v` and use your existing correct URL rather than adding a second origin. Review git status before committing: the .gitignore excludes backups, MSI, installer output, staging and build folders, but cannot untrack files already committed. Ensure App.config has no real credentials. Publish a release from GitHub > Releases > Draft a new release, tag v1.0.0, title YuaYoPOS v1.0.0, and attach Installer/Output/YuaYoPOS_Setup.exe. Release assets are downloadable by repository viewers; a private repository requires instructor access. The setup contains your backup even though the backup itself is ignored in Git, so publish only a sanitized demo snapshot. GitHub automatically links source archives. Submit the repository and release URLs to your instructor.
