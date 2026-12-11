# YuaYoPOS — DBML edition: complete source and tutorial

# YuaYoPOS — setup and tutorial

C# • Windows Forms • .NET Framework 4.8 • SQL Server • LINQ to SQL

## 1. Scope and architecture

Three modules: database login, dashboard, inventory. The solution and project are both `YuaYoPOS`, and the database is `Yongco`. The Domain, Data, Services and Forms folders retain the tutorial's layered structure within one project. The UI is created in C# using layout panels (no Designer files required). A visual LINQ-to-SQL model, Data/Yongco.dbml, and matching companion C# are provided. Do not add a second DBML with the same entity names. No NuGet packages are needed.

Reference decisions: SQL.docx uses Roles, Users, Categories, Products, InventoryLog, and soft deletion. Those names and sample products are retained. The tutorial recommends PBKDF2; this build uses PBKDF2-SHA256 with separate hex hash/salt columns and 600,000 iterations instead of the original SHA-256 seed or the tutorial's 120,000 iterations. RowVersion is an additional concurrency column. Checkout, sales, images, user administration and receipt printing are outside scope. The optional SQL image column remains unused for compatibility.

## 2. Prerequisites

- Windows 10 or 11
- Visual Studio 2019 or 2022 with .NET desktop development workload
- .NET Framework 4.8 Developer/Targeting Pack (not just the runtime)
- SQL Server 2019/2022 or Express, plus SSMS
- Permission to create the database and tables on your SQL Server instance

## 3. Create/open the solution

Recommended: extract the ZIP, open `YuaYoPOS.sln`, and set the `YuaYoPOS` project as startup project if necessary. All files and references are included.

Manual alternative:
1. Visual Studio > Create a new project > Windows Forms App (.NET Framework). Do not pick Windows Forms App for modern .NET.
2. Set project and solution name to `YuaYoPOS`; select .NET Framework 4.8.
3. Remove template Form1.cs (including its Designer/resx). Replace Program.cs and App.config with the supplied files.
4. Add folders Domain, Data, Services and Forms. Add the corresponding `.cs` files via Add > Existing Item. Use the same namespaces and file names. Do not create additional blank forms with the same names.
5. Under References > Add Reference > Assemblies > Framework, add System.Data.Linq and System.Configuration. Ensure System, System.Core, System.Data, System.Drawing and System.Windows.Forms are referenced. Use C# 7.3 or later.

## 4. SQL Server database setup

1. Start SSMS and connect using Windows Authentication. Try `localhost` for a default instance or the exact instance name shown in SSMS.
2. Open Database/01_CreateDatabase.sql, then Execute (F5). Run the entire script, not a highlighted fragment. It creates `Yongco` and all five tables, indexes, the metrics view and demonstration data.
3. Refresh Databases > Yongco > Tables and Views. There should be Roles, Users, Categories, Products and InventoryLog, plus vw_DashboardMetrics.
4. Run Database/02_VerifyDatabase.sql. It shows users (without password hashes), products, metrics and stock log rows.

The script does not drop existing data. It is intended for a fresh database or the exact schema supplied here. It will not migrate a different schema already named Yongco. Re-running it inserts missing demo SKUs, so do not run the seed script again after deliberately deleting sample products. The reference's sample prices are kept as demo PHP amounts, not researched prices.

## 5. Configure the connection string

Open `YuaYoPOS/App.config` and change only `Data Source` to the server name you successfully used in SSMS. Examples:

- Default instance: `localhost`
- SQL Express: `localhost\SQLEXPRESS`
- LocalDB: `(localdb)\MSSQLLocalDB`

The supplied connection string uses Windows Authentication, so the Windows identity running the app must have database permissions. App username/password are separate from SQL Server authentication. `TrustServerCertificate=True` is a development setting; for production use a trusted SQL Server certificate and set it to False. Keep the `Yongco` connection-string name and Initial Catalog unchanged.

## 6. Source build order

All files are complete and already included in the solution. Add them in this order for manual implementation; build after adding all dependencies.

| File | Responsibility |
|---|---|
| Domain/Models.cs | User session, product model, categories and dashboard model |
| Data/Yongco.dbml | Visual LINQ-to-SQL model: five tables, four associations and metrics view |
| Data/Yongco.designer.cs | Companion entity classes and YongcoDataContext |
| Data/Db.cs | Context factory reading App.config |
| Data/PasswordHasher.cs | Salted PBKDF2 password verification |
| Data/Repositories.cs | LINQ queries, insert/update/delete, stock logs, transaction boundaries |
| Services/Services.cs | Authentication, inventory validation, dashboard service |
| Forms/Ui.cs | Shared theme, grid styling, error handling |
| Forms/LoginForm.cs | Login form and authentication event |
| Forms/MainForm.cs | Main navigation, dashboard cards, low-stock list |
| Forms/ProductForm.cs | Embedded inventory screen; search and CRUD actions |
| Forms/ProductEditorForm.cs | Product creation and edit dialog |
| Program.cs | Starts LoginForm and handles unexpected UI errors |

## DBML designer setup

1. In Visual Studio Installer > Modify > Individual components, install **LINQ to SQL tools** (Code tools).
2. Open `Data/Yongco.dbml` in Solution Explorer. The five tables, their foreign-key associations and the dashboard view are already mapped. A layout file and matching C# companion are included. If the designer is not visible, right-click > Open With > LINQ to SQL Designer.
3. Right-click `Yongco.dbml` > Run Custom Tool to regenerate `Yongco.designer.cs` using Microsoft's generator. Its Custom Tool property should be `MSLinqToSQLGenerator` and Custom Tool Namespace `YuaYoPOS.Data`. Save, then rebuild. The supplied companion code was produced from the same schema here, not by running the Windows generator; regeneration and build must be verified on Windows.
4. To browse the existing database, View > Server Explorer > Data Connections > Add Connection > Microsoft SQL Server; enter the SSMS server name, Windows Authentication, and select Yongco. Do not drag the same tables again. For schema changes, update the existing DBML or reimport the relevant entity, keeping its class/property names compatible with the repositories.
5. The database runtime connection is always supplied explicitly by `Db.Create()` from `App.config` (name `Yongco`), independent of the design-time connection.

**Already ran 01_CreateDatabase.sql?** Skip database creation. Extract this updated solution to a new folder and open it. Your SQL Server database is separate and unchanged. If manually patching the old solution, remove `Data/YongcoDataContext.cs` before adding the DBML and companion or you will have duplicate classes. Use the updated `Repositories.cs`, `Db.cs`, and project file.

## 7. Build and test Login

Build > Rebuild Solution, then F5. Sign in with `admin` / `Admin@123`. Invalid credentials must show an error and must not open the dashboard. Test blank input and a wrong password. The correct login updates LastLoginAt in SQL Server. Logging out returns to the login form.

To test inactive account rejection (SSMS, on a test database only):

```sql
USE Yongco;
UPDATE dbo.Users SET IsActive=0 WHERE Username=N'admin';
-- Attempt login, then restore the account:
UPDATE dbo.Users SET IsActive=1 WHERE Username=N'admin';
```

The Admin and Manager roles can manage products. Only Admin can permanently delete. Cashier has dashboard access only in this three-module version; checkout is not implemented. Only the demo Admin account is seeded.

## 8. Test Dashboard

On the untouched demo database, the dashboard should show 13 total products, 13 active products, 908 stock units and 2 low-stock products. Inventory cost value is total Cost × StockQty, not selling revenue. Total product count, units, and cost value include archived rows because archive retains physical stock. Active product and low-stock counts exclude archived rows. Low-stock condition is StockQty <= ReorderLevel for active products. Low-stock list and metrics are separate reads; minor discrepancies can occur if a second terminal is editing stock concurrently. Refresh re-queries the database.

## 9. Test Inventory

1. Click Inventory in the sidebar. Search by name, SKU or barcode. Use Active, Archived, All products or Low stock filter.
2. Add product: SKU `TEST-001`, name `Test Notebook`, category Household, blank barcode, price 50.00, cost 30.00, quantity 10, reorder level 5. Save. It should appear in the grid and SQL Server. The dashboard should show 14 products and 918 units.
3. Select the row and click Edit (or double-click). Change quantity from 10 to 12. Save. Total stock should now be 920 and the log should show +2 for Stock edited.
4. Try a duplicate SKU or barcode. The save is rejected; blank barcode is stored as NULL, so multiple blank barcodes are allowed.
5. Select Delete / archive and confirm. It disappears from Active but remains in Archived. Stock quantity/history are not removed. Select Archived, then Restore to return it to the Active list.
6. To test physical deletion, create `TEST-EMPTY` with 0 stock and a valid category. Archive it, select Archived, then choose Delete permanently. Admin only; the row must have zero stock and no stock history. A product with inventory history cannot be physically deleted. The database FK protects stock history.
7. Run Database/02_VerifyDatabase.sql. Changes should persist after closing and restarting the application.
8. Test two app instances: open the same product for editing in both, save one, then save the other. The stale save should be rejected. Refresh/reopen the product before trying again.

## 10. Build release and troubleshoot

Choose Release > Build > Rebuild Solution. The expected output is `YuaYoPOS/bin/Release/YuaYoPOS.exe` and `YuaYoPOS.exe.config`. Keep them together. SQL Server/database are separate prerequisites.

- Login connection error: verify SQL Server is running, exact instance name, Windows permissions, and Yongco database.
- Missing System.Data.Linq: ensure .NET Framework 4.8 and add the framework reference.
- Invalid column name: the application must use the SQL schema included here, not the original PosDB script.
- Missing view: execute the entire 01_CreateDatabase.sql file and confirm Yongco is selected.
- Missing Form1: remove template startup code and use the supplied Program.cs.
- Buttons or columns: resize/maximize the main window or scroll horizontally in the inventory grid. Controls use table layout and separate action rows.
- Developer diagnostics: `%LocalAppData%\YuaYoPOS\errors.log` contains sanitized exception type and timestamp (no credentials or SQL text).

## 11. Before production

Demo credentials and sample prices are for testing only. Replace the seed password using a trusted account-management process that generates a new salt and matching PBKDF2 hash (the PasswordHasher class supplies these methods). Add account lockout, rate limiting, password changes, comprehensive audit logging, secure database permissions and backups before production. The application role checks are not a security boundary against direct SQL access by the workstation's Windows identity. Use least-privilege database permissions and a trusted certificate. Do not store SQL passwords in Git. Direct SQL updates bypass application stock-history logic; use the application for normal changes.

## 12. Verification status

The deliverable has been statically checked for source-file inclusion, SQL/config naming, seed password derivation and seed totals. Windows Forms compilation, UI rendering, and live SQL Server integration require a Windows/SQL Server environment and have not been executed here. Use the above smoke tests before deployment.


# Source files


## Database/01_CreateDatabase.sql

```sql
-- YuaYoPOS | SQL Server 2019/2022 | fresh Yongco database
-- Run the complete file in SSMS. Existing unrelated schemas are not migrated.
USE master;
GO
IF DB_ID(N'Yongco') IS NULL CREATE DATABASE Yongco;
GO
USE Yongco;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
GO
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
CREATE TABLE dbo.Roles (
 RoleId INT IDENTITY(1,1) PRIMARY KEY,
 RoleName NVARCHAR(50) NOT NULL UNIQUE,
 Description NVARCHAR(200) NULL
);
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
 UserId INT IDENTITY(1,1) PRIMARY KEY,
 Username NVARCHAR(50) NOT NULL UNIQUE,
 PasswordHash VARCHAR(64) NOT NULL,
 Salt VARCHAR(32) NOT NULL,
 PasswordIterations INT NOT NULL CHECK (PasswordIterations BETWEEN 120000 AND 2000000),
 FullName NVARCHAR(100) NOT NULL,
 RoleId INT NOT NULL REFERENCES dbo.Roles(RoleId),
 IsActive BIT NOT NULL DEFAULT 1,
 CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
 LastLoginAt DATETIME NULL
);
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
CREATE TABLE dbo.Categories (
 CategoryId INT IDENTITY(1,1) PRIMARY KEY,
 Name NVARCHAR(100) NOT NULL UNIQUE,
 Description NVARCHAR(200) NULL
);
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products (
 ProductId INT IDENTITY(1,1) PRIMARY KEY,
 Sku NVARCHAR(30) NOT NULL UNIQUE,
 Barcode NVARCHAR(50) NULL,
 Name NVARCHAR(150) NOT NULL,
 CategoryId INT NOT NULL REFERENCES dbo.Categories(CategoryId),
 Price DECIMAL(18,2) NOT NULL CHECK (Price >= 0),
 Cost DECIMAL(18,2) NOT NULL CHECK (Cost >= 0),
 StockQty INT NOT NULL DEFAULT 0 CHECK (StockQty >= 0),
 ReorderLevel INT NOT NULL DEFAULT 5 CHECK (ReorderLevel >= 0),
 Image VARBINARY(MAX) NULL,
 IsActive BIT NOT NULL DEFAULT 1,
 CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
 UpdatedAt DATETIME NOT NULL DEFAULT GETDATE(),
 RowVersion ROWVERSION NOT NULL
);
IF OBJECT_ID(N'dbo.InventoryLog', N'U') IS NULL
CREATE TABLE dbo.InventoryLog (
 LogId INT IDENTITY(1,1) PRIMARY KEY,
 ProductId INT NOT NULL REFERENCES dbo.Products(ProductId),
 ChangeQty INT NOT NULL CHECK (ChangeQty <> 0),
 Reason NVARCHAR(200) NOT NULL,
 UserId INT NOT NULL REFERENCES dbo.Users(UserId),
 CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Products') AND name='UX_Products_Barcode')
 CREATE UNIQUE INDEX UX_Products_Barcode ON dbo.Products(Barcode) WHERE Barcode IS NOT NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Products') AND name='IX_Products_Name')
 CREATE INDEX IX_Products_Name ON dbo.Products(Name);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.InventoryLog') AND name='IX_InventoryLog_Product')
 CREATE INDEX IX_InventoryLog_Product ON dbo.InventoryLog(ProductId, CreatedAt DESC);
GO
CREATE OR ALTER VIEW dbo.vw_DashboardMetrics AS
 SELECT COUNT(*) AS TotalProducts,
        COUNT(CASE WHEN IsActive=1 THEN 1 END) AS ActiveProducts,
        COALESCE(SUM(CONVERT(BIGINT, StockQty)), CONVERT(BIGINT,0)) AS TotalStock,
        COUNT(CASE WHEN IsActive=1 AND StockQty<=ReorderLevel THEN 1 END) AS LowStockCount,
        COALESCE(SUM(CONVERT(DECIMAL(28,2), Cost * StockQty)), CONVERT(DECIMAL(38,2),0)) AS InventoryValue
 FROM dbo.Products;
GO
-- Seeds; existing users/products are not overwritten.
SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRAN;
 INSERT dbo.Roles(RoleName,Description)
 SELECT v.RoleName,v.Description FROM (VALUES
 (N'Admin',N'Full access to implemented modules'),
 (N'Manager',N'Dashboard and inventory'),
 (N'Cashier',N'Dashboard only in this version')) v(RoleName,Description)
 WHERE NOT EXISTS(SELECT 1 FROM dbo.Roles r WHERE r.RoleName=v.RoleName);
 -- Demo account: admin / Admin@123. Precomputed PBKDF2-SHA256, 600000 rounds.
 IF NOT EXISTS(SELECT 1 FROM dbo.Users WHERE Username=N'admin')
 INSERT dbo.Users(Username,PasswordHash,Salt,PasswordIterations,FullName,RoleId)
 SELECT N'admin','C93B93BBB8336BA3EEE7442C367EF14E4855FCE0C35AE6FAFA156CDF6F3D925E','0D4C5E79108F9818F93E55912C6107D6',600000,N'System Administrator',RoleId
 FROM dbo.Roles WHERE RoleName=N'Admin';
 INSERT dbo.Categories(Name,Description)
 SELECT v.Name,v.Description FROM (VALUES
 (N'Beverages',N'Drinks'),(N'Snacks',N'Chips, biscuits and sweets'),
 (N'Groceries',N'Pantry staples'),(N'Household',N'Cleaning and home'),
 (N'Personal Care',N'Hygiene and beauty')) v(Name,Description)
 WHERE NOT EXISTS(SELECT 1 FROM dbo.Categories c WHERE c.Name=v.Name);
 DECLARE @Added TABLE(ProductId INT, StockQty INT);
 INSERT dbo.Products(Sku,Barcode,Name,CategoryId,Price,Cost,StockQty,ReorderLevel)
 OUTPUT inserted.ProductId,inserted.StockQty INTO @Added
 SELECT v.Sku,v.Barcode,v.Name,c.CategoryId,v.Price,v.Cost,v.StockQty,v.ReorderLevel
 FROM (VALUES
 (N'BEV-001',N'8901000000011',N'Mineral Water 500ml',N'Beverages',1.00,0.45,200,40),
 (N'BEV-002',N'8901000000028',N'Cola 330ml Can',N'Beverages',1.50,0.80,150,30),
 (N'BEV-003',N'8901000000035',N'Orange Juice 1L',N'Beverages',3.20,1.90,60,15),
 (N'SNK-001',N'8902000000014',N'Potato Chips 150g',N'Snacks',2.50,1.30,90,20),
 (N'SNK-002',N'8902000000021',N'Chocolate Bar 50g',N'Snacks',1.80,0.95,120,25),
 (N'SNK-003',N'8902000000038',N'Salted Peanuts 200g',N'Snacks',2.90,1.60,8,10),
 (N'GRO-001',N'8903000000017',N'Basmati Rice 5kg',N'Groceries',12.50,8.90,40,10),
 (N'GRO-002',N'8903000000024',N'Olive Oil 500ml',N'Groceries',7.80,5.20,35,8),
 (N'GRO-003',N'8903000000031',N'Spaghetti 500g',N'Groceries',2.10,1.10,70,15),
 (N'HOU-001',N'8904000000010',N'Dish Soap 750ml',N'Household',3.60,2.00,45,10),
 (N'HOU-002',N'8904000000027',N'Paper Towels 2-pack',N'Household',4.20,2.60,5,10),
 (N'PER-001',N'8905000000013',N'Shampoo 400ml',N'Personal Care',6.90,4.10,30,8),
 (N'PER-002',N'8905000000020',N'Toothpaste 120g',N'Personal Care',3.40,1.70,55,12)
 ) v(Sku,Barcode,Name,Category,Price,Cost,StockQty,ReorderLevel)
 JOIN dbo.Categories c ON c.Name=v.Category
 WHERE NOT EXISTS(SELECT 1 FROM dbo.Products p WHERE p.Sku=v.Sku);
 INSERT dbo.InventoryLog(ProductId,ChangeQty,Reason,UserId)
 SELECT a.ProductId,a.StockQty,N'Initial stock',u.UserId FROM @Added a
 CROSS JOIN dbo.Users u WHERE u.Username=N'admin' AND a.StockQty>0;
 COMMIT;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK;
 THROW;
END CATCH;
GO
SELECT * FROM dbo.vw_DashboardMetrics;
GO
```


## Database/02_VerifyDatabase.sql

```sql
USE Yongco;
GO
SELECT DB_NAME() AS CurrentDatabase;
SELECT u.UserId,u.Username,u.FullName,r.RoleName,u.IsActive,u.LastLoginAt
FROM dbo.Users u JOIN dbo.Roles r ON r.RoleId=u.RoleId;
SELECT p.ProductId,p.Sku,p.Barcode,p.Name,c.Name AS Category,p.Price,p.Cost,p.StockQty,p.ReorderLevel,p.IsActive
FROM dbo.Products p JOIN dbo.Categories c ON c.CategoryId=p.CategoryId ORDER BY p.Name;
SELECT * FROM dbo.vw_DashboardMetrics;
SELECT l.LogId,p.Sku,l.ChangeQty,l.Reason,u.Username,l.CreatedAt
FROM dbo.InventoryLog l JOIN dbo.Products p ON p.ProductId=l.ProductId JOIN dbo.Users u ON u.UserId=l.UserId ORDER BY l.LogId DESC;
-- Expected on an untouched fresh install: 13 products, 13 active, 908 units, 2 low-stock.
```


## YuaYoPOS/App.config

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <connectionStrings>
    <add name="Yongco" connectionString="Data Source=localhost;Initial Catalog=Yongco;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;" providerName="System.Data.SqlClient" />
  </connectionStrings>
  <startup><supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" /></startup>
</configuration>
```


## YuaYoPOS/Data/Db.cs

```csharp
using System.Configuration;

namespace YuaYoPOS.Data
{
    internal static class Db
    {
        public static YongcoDataContext Create()
        {
            var db = new YongcoDataContext(ConfigurationManager.ConnectionStrings["Yongco"].ConnectionString);
            db.DeferredLoadingEnabled = false;
            return db;
        }
    }
}
```


## YuaYoPOS/Data/PasswordHasher.cs

```csharp
using System;
using System.Security.Cryptography;

namespace YuaYoPOS.Data
{
    public static class PasswordHasher
    {
        public const int Iterations = 600000;
        public static string Hash(string password, byte[] salt, int iterations)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return BitConverter.ToString(kdf.GetBytes(32)).Replace("-", "");
        }
        public static string NewSalt()
        {
            var bytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "");
        }
        public static byte[] DecodeHex(string hex)
        {
            if (hex == null || hex.Length % 2 != 0) throw new FormatException();
            var bytes = new byte[hex.Length / 2];
            for (int i = 0; i < bytes.Length; i++) bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            return bytes;
        }
        public static bool Verify(string password, string salt, string expected, int iterations)
        {
            if (iterations < 120000 || iterations > 2000000 || salt == null || salt.Length != 32 || expected == null || expected.Length != 64) return false;
            try
            {
                byte[] a = DecodeHex(Hash(password, DecodeHex(salt), iterations)), b = DecodeHex(expected);
                int difference = 0;
                for (int i = 0; i < a.Length; i++) difference |= a[i] ^ b[i];
                return difference == 0;
            }
            catch (FormatException) { return false; }
            catch (OverflowException) { return false; }
        }
    }
}
```


## YuaYoPOS/Data/Repositories.cs

```csharp
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using YuaYoPOS.Domain;

namespace YuaYoPOS.Data
{
    internal static class Access
    {
        public static void Require(YongcoDataContext db, UserSession session, bool inventory, bool admin = false)
        {
            if (session == null) throw new InvalidOperationException("Sign in first.");
            var role = (from u in db.Users join r in db.Roles on u.RoleId equals r.RoleId
                        where u.UserId == session.UserId && u.IsActive select r.RoleName).SingleOrDefault();
            if (role == null || (inventory && role != "Admin" && role != "Manager") || (admin && role != "Admin"))
                throw new InvalidOperationException("Your account does not have permission for this action. Sign in again if your access changed.");
        }
    }
    internal sealed class UserRepository
    {
        public UserSession Login(string username, string password)
        {
            using (var db = Db.Create())
            {
                var user = db.Users.SingleOrDefault(u => u.Username == username && u.IsActive);
                if (user == null || !PasswordHasher.Verify(password, user.Salt, user.PasswordHash, user.PasswordIterations)) return null;
                var role = db.Roles.Single(r => r.RoleId == user.RoleId).RoleName;
                user.LastLoginAt = DateTime.Now;
                db.SubmitChanges();
                return new UserSession(user.UserId, user.FullName, role);
            }
        }
    }
    internal sealed class ProductRepository
    {
        private readonly UserSession session;
        public ProductRepository(UserSession user) { session = user; }
        internal static IQueryable<ProductModel> Query(YongcoDataContext db)
        {
            return from p in db.Products join c in db.Categories on p.CategoryId equals c.CategoryId
                   select new ProductModel { ProductId=p.ProductId, Sku=p.Sku, Barcode=p.Barcode, Name=p.Name,
                       CategoryId=p.CategoryId, Category=c.Name, Price=p.Price, Cost=p.Cost, StockQty=p.StockQty,
                       ReorderLevel=p.ReorderLevel, IsActive=p.IsActive, RowVersion=p.RowVersion };
        }
        public List<ProductModel> Search(string search, ProductFilter filter)
        {
            using (var db = Db.Create())
            {
                Access.Require(db, session, true);
                var q = Query(db);
                if (filter == ProductFilter.Active) q = q.Where(p => p.IsActive);
                if (filter == ProductFilter.Archived) q = q.Where(p => !p.IsActive);
                if (filter == ProductFilter.LowStock) q = q.Where(p => p.IsActive && p.StockQty <= p.ReorderLevel);
                if (search.Length > 0) q = q.Where(p => p.Sku.Contains(search) || p.Name.Contains(search) || (p.Barcode != null && p.Barcode.Contains(search)));
                return q.OrderBy(p => p.Name).ThenBy(p => p.ProductId).ToList();
            }
        }
        public List<CategoryOption> Categories()
        {
            using (var db = Db.Create())
            {
                Access.Require(db, session, true);
                return db.Categories.OrderBy(c => c.Name).Select(c => new CategoryOption { CategoryId=c.CategoryId, Name=c.Name }).ToList();
            }
        }
        private void Write(Action<YongcoDataContext> action, bool admin = false)
        {
            using (var db = Db.Create())
            {
                db.Connection.Open();
                db.ExecuteCommand("SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET QUOTED_IDENTIFIER ON; SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;");
                using (var tx = db.Connection.BeginTransaction())
                {
                    db.Transaction = tx;
                    Access.Require(db, session, true, admin);
                    action(db);
                    tx.Commit();
                }
            }
        }
        private static ProductRow Current(YongcoDataContext db, ProductModel selected)
        {
            var row = db.Products.SingleOrDefault(p => p.ProductId == selected.ProductId);
            if (row == null || selected.RowVersion == null || !selected.RowVersion.Equals(row.RowVersion))
                throw new ChangeConflictException("Product changed. Refresh the list and try again.");
            return row;
        }
        public void Save(ProductModel model)
        {
            Write(db =>
            {
                if (!db.Categories.Any(c => c.CategoryId == model.CategoryId)) throw new InvalidOperationException("Select a valid category.");
                if (db.Products.Any(p => p.Sku == model.Sku && p.ProductId != model.ProductId)) throw new InvalidOperationException("This SKU already exists.");
                if (model.Barcode != null && db.Products.Any(p => p.Barcode == model.Barcode && p.ProductId != model.ProductId)) throw new InvalidOperationException("This barcode already exists.");
                bool isNew = model.ProductId == 0;
                var row = isNew ? new ProductRow { CreatedAt = DateTime.Now } : Current(db, model);
                int change = model.StockQty - row.StockQty;
                row.Sku=model.Sku; row.Barcode=model.Barcode; row.Name=model.Name; row.CategoryId=model.CategoryId;
                row.Price=model.Price; row.Cost=model.Cost; row.StockQty=model.StockQty; row.ReorderLevel=model.ReorderLevel;
                if (isNew) row.IsActive = true;
                row.UpdatedAt=DateTime.Now;
                if (isNew) db.Products.InsertOnSubmit(row);
                db.SubmitChanges();
                if (change != 0)
                {
                    db.InventoryLogs.InsertOnSubmit(new InventoryLogRow { ProductId=row.ProductId, ChangeQty=change,
                        Reason=isNew ? "Initial stock" : "Stock edited", UserId=session.UserId, CreatedAt=DateTime.Now });
                    db.SubmitChanges();
                }
            });
        }
        public void SetActive(ProductModel selected, bool active)
        {
            Write(db => { var p=Current(db, selected); p.IsActive=active; p.UpdatedAt=DateTime.Now; db.SubmitChanges(); });
        }
        public void DeletePermanently(ProductModel selected)
        {
            Write(db =>
            {
                var p = Current(db, selected);
                if (p.IsActive || p.StockQty != 0 || db.InventoryLogs.Any(l => l.ProductId == p.ProductId))
                    throw new InvalidOperationException("Only archived products with zero stock and no stock history can be permanently deleted.");
                db.Products.DeleteOnSubmit(p);
                db.SubmitChanges();
            }, true);
        }
    }
    internal sealed class DashboardRepository
    {
        public DashboardModel Metrics(UserSession user)
        {
            using (var db = Db.Create())
            {
                Access.Require(db, user, false);
                return db.DashboardMetrics.Select(m => new DashboardModel
                {
                    TotalProducts = m.TotalProducts ?? 0,
                    ActiveProducts = m.ActiveProducts ?? 0,
                    TotalStock = m.TotalStock ?? 0L,
                    LowStockCount = m.LowStockCount ?? 0,
                    InventoryValue = m.InventoryValue ?? 0m
                }).Single();
            }
        }
        public List<ProductModel> LowStock(UserSession user)
        {
            using (var db = Db.Create())
            {
                Access.Require(db, user, false);
                return ProductRepository.Query(db).Where(p => p.IsActive && p.StockQty <= p.ReorderLevel).OrderBy(p => p.StockQty).ThenBy(p => p.Name).ToList();
            }
        }
    }
}
```


## YuaYoPOS/Data/Yongco.dbml

```xml
<?xml version='1.0' encoding='utf-8'?>
<Database xmlns="http://schemas.microsoft.com/linqtosql/dbml/2007" Name="Yongco" Class="YongcoDataContext" EntityNamespace="YuaYoPOS.Data" ContextNamespace="YuaYoPOS.Data">
  <Table Name="dbo.Roles" Member="Roles">
    <Type Name="RoleRow">
      <Column Name="RoleId" Type="System.Int32" DbType="Int IDENTITY NOT NULL" CanBeNull="false" IsPrimaryKey="true" IsDbGenerated="true" AutoSync="OnInsert" Member="RoleId" Storage="_RoleId" />
      <Column Name="RoleName" Type="System.String" DbType="NVarChar(50) NOT NULL" CanBeNull="false" Member="RoleName" Storage="_RoleName" />
      <Column Name="Description" Type="System.String" DbType="NVarChar(200)" CanBeNull="true" Member="Description" Storage="_Description" />
      <Association Name="Roles_Users" Member="Users" Storage="_Users" Type="UserRow" ThisKey="RoleId" OtherKey="RoleId" Cardinality="Many" />
    </Type>
  </Table>
  <Table Name="dbo.Users" Member="Users">
    <Type Name="UserRow">
      <Column Name="UserId" Type="System.Int32" DbType="Int IDENTITY NOT NULL" CanBeNull="false" IsPrimaryKey="true" IsDbGenerated="true" AutoSync="OnInsert" Member="UserId" Storage="_UserId" />
      <Column Name="Username" Type="System.String" DbType="NVarChar(50) NOT NULL" CanBeNull="false" Member="Username" Storage="_Username" />
      <Column Name="PasswordHash" Type="System.String" DbType="VarChar(64) NOT NULL" CanBeNull="false" Member="PasswordHash" Storage="_PasswordHash" />
      <Column Name="Salt" Type="System.String" DbType="VarChar(32) NOT NULL" CanBeNull="false" Member="Salt" Storage="_Salt" />
      <Column Name="PasswordIterations" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="PasswordIterations" Storage="_PasswordIterations" />
      <Column Name="FullName" Type="System.String" DbType="NVarChar(100) NOT NULL" CanBeNull="false" Member="FullName" Storage="_FullName" />
      <Column Name="RoleId" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="RoleId" Storage="_RoleId" />
      <Column Name="IsActive" Type="System.Boolean" DbType="Bit NOT NULL" CanBeNull="false" Member="IsActive" Storage="_IsActive" />
      <Column Name="CreatedAt" Type="System.DateTime" DbType="DateTime NOT NULL" CanBeNull="false" Member="CreatedAt" Storage="_CreatedAt" />
      <Column Name="LastLoginAt" Type="System.DateTime" DbType="DateTime" CanBeNull="true" UpdateCheck="Never" Member="LastLoginAt" Storage="_LastLoginAt" />
      <Association Name="Roles_Users" Member="Role" Storage="_Role" Type="RoleRow" ThisKey="RoleId" OtherKey="RoleId" IsForeignKey="true" Cardinality="One" />
      <Association Name="Users_InventoryLog" Member="InventoryLogs" Storage="_InventoryLogs" Type="InventoryLogRow" ThisKey="UserId" OtherKey="UserId" Cardinality="Many" />
    </Type>
  </Table>
  <Table Name="dbo.Categories" Member="Categories">
    <Type Name="CategoryRow">
      <Column Name="CategoryId" Type="System.Int32" DbType="Int IDENTITY NOT NULL" CanBeNull="false" IsPrimaryKey="true" IsDbGenerated="true" AutoSync="OnInsert" Member="CategoryId" Storage="_CategoryId" />
      <Column Name="Name" Type="System.String" DbType="NVarChar(100) NOT NULL" CanBeNull="false" Member="Name" Storage="_Name" />
      <Column Name="Description" Type="System.String" DbType="NVarChar(200)" CanBeNull="true" Member="Description" Storage="_Description" />
      <Association Name="Categories_Products" Member="Products" Storage="_Products" Type="ProductRow" ThisKey="CategoryId" OtherKey="CategoryId" Cardinality="Many" />
    </Type>
  </Table>
  <Table Name="dbo.Products" Member="Products">
    <Type Name="ProductRow">
      <Column Name="ProductId" Type="System.Int32" DbType="Int IDENTITY NOT NULL" CanBeNull="false" IsPrimaryKey="true" IsDbGenerated="true" AutoSync="OnInsert" Member="ProductId" Storage="_ProductId" />
      <Column Name="Sku" Type="System.String" DbType="NVarChar(30) NOT NULL" CanBeNull="false" Member="Sku" Storage="_Sku" />
      <Column Name="Barcode" Type="System.String" DbType="NVarChar(50)" CanBeNull="true" Member="Barcode" Storage="_Barcode" />
      <Column Name="Name" Type="System.String" DbType="NVarChar(150) NOT NULL" CanBeNull="false" Member="Name" Storage="_Name" />
      <Column Name="CategoryId" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="CategoryId" Storage="_CategoryId" />
      <Column Name="Price" Type="System.Decimal" DbType="Decimal(18,2) NOT NULL" CanBeNull="false" Member="Price" Storage="_Price" />
      <Column Name="Cost" Type="System.Decimal" DbType="Decimal(18,2) NOT NULL" CanBeNull="false" Member="Cost" Storage="_Cost" />
      <Column Name="StockQty" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="StockQty" Storage="_StockQty" />
      <Column Name="ReorderLevel" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="ReorderLevel" Storage="_ReorderLevel" />
      <Column Name="Image" Type="System.Data.Linq.Binary" DbType="VarBinary(MAX)" CanBeNull="true" UpdateCheck="Never" Member="Image" Storage="_Image" />
      <Column Name="IsActive" Type="System.Boolean" DbType="Bit NOT NULL" CanBeNull="false" Member="IsActive" Storage="_IsActive" />
      <Column Name="CreatedAt" Type="System.DateTime" DbType="DateTime NOT NULL" CanBeNull="false" Member="CreatedAt" Storage="_CreatedAt" />
      <Column Name="UpdatedAt" Type="System.DateTime" DbType="DateTime NOT NULL" CanBeNull="false" Member="UpdatedAt" Storage="_UpdatedAt" />
      <Column Name="RowVersion" Type="System.Data.Linq.Binary" DbType="Timestamp NOT NULL" CanBeNull="false" IsVersion="true" IsDbGenerated="true" AutoSync="Always" Member="RowVersion" Storage="_RowVersion" />
      <Association Name="Categories_Products" Member="Category" Storage="_Category" Type="CategoryRow" ThisKey="CategoryId" OtherKey="CategoryId" IsForeignKey="true" Cardinality="One" />
      <Association Name="Products_InventoryLog" Member="InventoryLogs" Storage="_InventoryLogs" Type="InventoryLogRow" ThisKey="ProductId" OtherKey="ProductId" Cardinality="Many" />
    </Type>
  </Table>
  <Table Name="dbo.InventoryLog" Member="InventoryLogs">
    <Type Name="InventoryLogRow">
      <Column Name="LogId" Type="System.Int32" DbType="Int IDENTITY NOT NULL" CanBeNull="false" IsPrimaryKey="true" IsDbGenerated="true" AutoSync="OnInsert" Member="LogId" Storage="_LogId" />
      <Column Name="ProductId" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="ProductId" Storage="_ProductId" />
      <Column Name="ChangeQty" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="ChangeQty" Storage="_ChangeQty" />
      <Column Name="Reason" Type="System.String" DbType="NVarChar(200) NOT NULL" CanBeNull="false" Member="Reason" Storage="_Reason" />
      <Column Name="UserId" Type="System.Int32" DbType="Int NOT NULL" CanBeNull="false" Member="UserId" Storage="_UserId" />
      <Column Name="CreatedAt" Type="System.DateTime" DbType="DateTime NOT NULL" CanBeNull="false" Member="CreatedAt" Storage="_CreatedAt" />
      <Association Name="Products_InventoryLog" Member="Product" Storage="_Product" Type="ProductRow" ThisKey="ProductId" OtherKey="ProductId" IsForeignKey="true" Cardinality="One" />
      <Association Name="Users_InventoryLog" Member="User" Storage="_User" Type="UserRow" ThisKey="UserId" OtherKey="UserId" IsForeignKey="true" Cardinality="One" />
    </Type>
  </Table>
  <Table Name="dbo.vw_DashboardMetrics" Member="DashboardMetrics">
    <Type Name="DashboardMetricsRow">
      <Column Name="TotalProducts" Type="System.Int32" DbType="Int" CanBeNull="true" Member="TotalProducts" Storage="_TotalProducts" />
      <Column Name="ActiveProducts" Type="System.Int32" DbType="Int" CanBeNull="true" Member="ActiveProducts" Storage="_ActiveProducts" />
      <Column Name="TotalStock" Type="System.Int64" DbType="BigInt" CanBeNull="true" Member="TotalStock" Storage="_TotalStock" />
      <Column Name="LowStockCount" Type="System.Int32" DbType="Int" CanBeNull="true" Member="LowStockCount" Storage="_LowStockCount" />
      <Column Name="InventoryValue" Type="System.Decimal" DbType="Decimal(38,2)" CanBeNull="true" Member="InventoryValue" Storage="_InventoryValue" />
    </Type>
  </Table>
</Database>
```


## YuaYoPOS/Data/Yongco.dbml.layout

```xml
<?xml version='1.0' encoding='utf-8'?>
<ordesignerObjectsDiagram dslVersion="1.0.0.0" absoluteBounds="0, 0, 11, 8.5" name="Yongco">
  <DataContextMoniker Name="/YongcoDataContext" />
  <nestedChildShapes>
    <classShape Id="b4b1dfb9-1544-4393-8b36-a8675834b85c" absoluteBounds="0.5, 0.5, 2.8, 1.4100000000000001">
      <DataClassMoniker Name="/YongcoDataContext/RoleRow" />
      <nestedChildShapes>
        <elementListCompartment Id="b8f355f3-093c-4e27-9327-d85a810f76c1" absoluteBounds="0.515, 0.96, 2.77, 0.8500000000000001" name="DataPropertiesCompartment" titleTextColor="Black" itemTextColor="Black" />
      </nestedChildShapes>
    </classShape>
    <classShape Id="c820faec-16e6-49b0-bb28-9c50e7ddfdb9" absoluteBounds="0.5, 2.1, 2.8, 2.93">
      <DataClassMoniker Name="/YongcoDataContext/UserRow" />
      <nestedChildShapes>
        <elementListCompartment Id="9634f5e0-4690-41d4-92f9-bf840545a052" absoluteBounds="0.515, 2.56, 2.77, 2.37" name="DataPropertiesCompartment" titleTextColor="Black" itemTextColor="Black" />
      </nestedChildShapes>
    </classShape>
    <classShape Id="633d4f71-b92f-4e82-a01e-f077a7281eaa" absoluteBounds="4, 0.5, 2.8, 1.4100000000000001">
      <DataClassMoniker Name="/YongcoDataContext/CategoryRow" />
      <nestedChildShapes>
        <elementListCompartment Id="47bda235-9685-48bf-9f5e-c65350ed66bd" absoluteBounds="4.015, 0.96, 2.77, 0.8500000000000001" name="DataPropertiesCompartment" titleTextColor="Black" itemTextColor="Black" />
      </nestedChildShapes>
    </classShape>
    <classShape Id="6bdc4b3c-fe3d-49cc-a536-1a2f00a0c318" absoluteBounds="4, 2.1, 2.8, 3.69">
      <DataClassMoniker Name="/YongcoDataContext/ProductRow" />
      <nestedChildShapes>
        <elementListCompartment Id="02086bec-5a28-4ae9-916c-14a2ff376367" absoluteBounds="4.015, 2.56, 2.77, 3.13" name="DataPropertiesCompartment" titleTextColor="Black" itemTextColor="Black" />
      </nestedChildShapes>
    </classShape>
    <classShape Id="c09634c7-3a49-4279-8500-3a5d49dbad68" absoluteBounds="7.5, 2.8, 2.8, 2.17">
      <DataClassMoniker Name="/YongcoDataContext/InventoryLogRow" />
      <nestedChildShapes>
        <elementListCompartment Id="25a95d72-fe08-44cc-a0bd-c8e1c349dcec" absoluteBounds="7.515, 3.26, 2.77, 1.6099999999999999" name="DataPropertiesCompartment" titleTextColor="Black" itemTextColor="Black" />
      </nestedChildShapes>
    </classShape>
    <classShape Id="e7b28da4-9c98-415e-ba12-e3b61242cbed" absoluteBounds="7.5, 0.5, 2.8, 1.6">
      <DataClassMoniker Name="/YongcoDataContext/DashboardMetricsRow" />
      <nestedChildShapes>
        <elementListCompartment Id="5facdef9-e15f-420e-aa3e-1ac686379c7e" absoluteBounds="7.515, 0.96, 2.77, 1.04" name="DataPropertiesCompartment" titleTextColor="Black" itemTextColor="Black" />
      </nestedChildShapes>
    </classShape>
    <associationConnector edgePoints="[(1.9 : 1.9100000000000001); (1.9 : 2.1)]" fixedFrom="Algorithm" fixedTo="Algorithm">
      <AssociationMoniker Name="/YongcoDataContext/RoleRow/Roles_Users" />
      <nodes>
        <classShapeMoniker Id="b4b1dfb9-1544-4393-8b36-a8675834b85c" />
        <classShapeMoniker Id="c820faec-16e6-49b0-bb28-9c50e7ddfdb9" />
      </nodes>
    </associationConnector>
    <associationConnector edgePoints="[(5.4 : 1.9100000000000001); (5.4 : 2.1)]" fixedFrom="Algorithm" fixedTo="Algorithm">
      <AssociationMoniker Name="/YongcoDataContext/CategoryRow/Categories_Products" />
      <nodes>
        <classShapeMoniker Id="633d4f71-b92f-4e82-a01e-f077a7281eaa" />
        <classShapeMoniker Id="6bdc4b3c-fe3d-49cc-a536-1a2f00a0c318" />
      </nodes>
    </associationConnector>
    <associationConnector edgePoints="[(6.8 : 3.9450000000000003); (7.35 : 3.9450000000000003); (7.35 : 3.885); (7.5 : 3.885)]" fixedFrom="Algorithm" fixedTo="Algorithm">
      <AssociationMoniker Name="/YongcoDataContext/ProductRow/Products_InventoryLog" />
      <nodes>
        <classShapeMoniker Id="6bdc4b3c-fe3d-49cc-a536-1a2f00a0c318" />
        <classShapeMoniker Id="c09634c7-3a49-4279-8500-3a5d49dbad68" />
      </nodes>
    </associationConnector>
    <associationConnector edgePoints="[(3.3 : 3.5650000000000004); (7.35 : 3.5650000000000004); (7.35 : 3.885); (7.5 : 3.885)]" fixedFrom="Algorithm" fixedTo="Algorithm">
      <AssociationMoniker Name="/YongcoDataContext/UserRow/Users_InventoryLog" />
      <nodes>
        <classShapeMoniker Id="c820faec-16e6-49b0-bb28-9c50e7ddfdb9" />
        <classShapeMoniker Id="c09634c7-3a49-4279-8500-3a5d49dbad68" />
      </nodes>
    </associationConnector>
  </nestedChildShapes>
</ordesignerObjectsDiagram>
```


## YuaYoPOS/Data/Yongco.designer.cs

```csharp
// Companion code for Yongco.dbml. Regenerate using MSLinqToSQLGenerator in Visual Studio.
using System;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Collections.Generic;

namespace YuaYoPOS.Data
{
    [Database(Name = "Yongco")]
    public partial class YongcoDataContext : DataContext
    {
        private static readonly MappingSource mappingSource = new AttributeMappingSource();
        public YongcoDataContext(string connection) : base(connection, mappingSource) { OnCreated(); }
        public YongcoDataContext(IDbConnection connection) : base(connection, mappingSource) { OnCreated(); }
        public YongcoDataContext(string connection, MappingSource mapping) : base(connection, mapping) { OnCreated(); }
        public YongcoDataContext(IDbConnection connection, MappingSource mapping) : base(connection, mapping) { OnCreated(); }
        partial void OnCreated();
        public Table<RoleRow> Roles { get { return GetTable<RoleRow>(); } }
        public Table<UserRow> Users { get { return GetTable<UserRow>(); } }
        public Table<CategoryRow> Categories { get { return GetTable<CategoryRow>(); } }
        public Table<ProductRow> Products { get { return GetTable<ProductRow>(); } }
        public Table<InventoryLogRow> InventoryLogs { get { return GetTable<InventoryLogRow>(); } }
        public Table<DashboardMetricsRow> DashboardMetrics { get { return GetTable<DashboardMetricsRow>(); } }
    }

    [Table(Name = "dbo.Roles")]
    public partial class RoleRow : INotifyPropertyChanging, INotifyPropertyChanged
    {
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        private static readonly PropertyChangingEventArgs emptyChanging = new PropertyChangingEventArgs(String.Empty);
        protected virtual void SendPropertyChanging() { var h = PropertyChanging; if (h != null) h(this, emptyChanging); }
        protected virtual void SendPropertyChanged(string name) { var h = PropertyChanged; if (h != null) h(this, new PropertyChangedEventArgs(name)); }
        private int _RoleId;
        private string _RoleName;
        private string _Description;
        private EntitySet<UserRow> _Users;
        public RoleRow()
        {
            _Users = new EntitySet<UserRow>(attach_Users, detach_Users);
        }
        [Column(Name = "RoleId", Storage = "_RoleId", DbType = "Int IDENTITY NOT NULL", CanBeNull = false, IsPrimaryKey = true, IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
        public int RoleId
        {
            get { return _RoleId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_RoleId, value)) return;
                SendPropertyChanging();
                _RoleId = value;
                SendPropertyChanged("RoleId");
            }
        }
        [Column(Name = "RoleName", Storage = "_RoleName", DbType = "NVarChar(50) NOT NULL", CanBeNull = false)]
        public string RoleName
        {
            get { return _RoleName; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_RoleName, value)) return;
                SendPropertyChanging();
                _RoleName = value;
                SendPropertyChanged("RoleName");
            }
        }
        [Column(Name = "Description", Storage = "_Description", DbType = "NVarChar(200)", CanBeNull = true)]
        public string Description
        {
            get { return _Description; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Description, value)) return;
                SendPropertyChanging();
                _Description = value;
                SendPropertyChanged("Description");
            }
        }
        [Association(Name = "Roles_Users", Storage = "_Users", ThisKey = "RoleId", OtherKey = "RoleId")]
        public EntitySet<UserRow> Users { get { return _Users; } set { _Users.Assign(value); } }
        private void attach_Users(UserRow entity) { SendPropertyChanging(); entity.Role = this; }
        private void detach_Users(UserRow entity) { SendPropertyChanging(); entity.Role = null; }
    }

    [Table(Name = "dbo.Users")]
    public partial class UserRow : INotifyPropertyChanging, INotifyPropertyChanged
    {
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        private static readonly PropertyChangingEventArgs emptyChanging = new PropertyChangingEventArgs(String.Empty);
        protected virtual void SendPropertyChanging() { var h = PropertyChanging; if (h != null) h(this, emptyChanging); }
        protected virtual void SendPropertyChanged(string name) { var h = PropertyChanged; if (h != null) h(this, new PropertyChangedEventArgs(name)); }
        private int _UserId;
        private string _Username;
        private string _PasswordHash;
        private string _Salt;
        private int _PasswordIterations;
        private string _FullName;
        private int _RoleId;
        private bool _IsActive;
        private DateTime _CreatedAt;
        private DateTime? _LastLoginAt;
        private EntityRef<RoleRow> _Role;
        private EntitySet<InventoryLogRow> _InventoryLogs;
        public UserRow()
        {
            _InventoryLogs = new EntitySet<InventoryLogRow>(attach_InventoryLogs, detach_InventoryLogs);
        }
        [Column(Name = "UserId", Storage = "_UserId", DbType = "Int IDENTITY NOT NULL", CanBeNull = false, IsPrimaryKey = true, IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
        public int UserId
        {
            get { return _UserId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_UserId, value)) return;
                SendPropertyChanging();
                _UserId = value;
                SendPropertyChanged("UserId");
            }
        }
        [Column(Name = "Username", Storage = "_Username", DbType = "NVarChar(50) NOT NULL", CanBeNull = false)]
        public string Username
        {
            get { return _Username; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Username, value)) return;
                SendPropertyChanging();
                _Username = value;
                SendPropertyChanged("Username");
            }
        }
        [Column(Name = "PasswordHash", Storage = "_PasswordHash", DbType = "VarChar(64) NOT NULL", CanBeNull = false)]
        public string PasswordHash
        {
            get { return _PasswordHash; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_PasswordHash, value)) return;
                SendPropertyChanging();
                _PasswordHash = value;
                SendPropertyChanged("PasswordHash");
            }
        }
        [Column(Name = "Salt", Storage = "_Salt", DbType = "VarChar(32) NOT NULL", CanBeNull = false)]
        public string Salt
        {
            get { return _Salt; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Salt, value)) return;
                SendPropertyChanging();
                _Salt = value;
                SendPropertyChanged("Salt");
            }
        }
        [Column(Name = "PasswordIterations", Storage = "_PasswordIterations", DbType = "Int NOT NULL", CanBeNull = false)]
        public int PasswordIterations
        {
            get { return _PasswordIterations; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_PasswordIterations, value)) return;
                SendPropertyChanging();
                _PasswordIterations = value;
                SendPropertyChanged("PasswordIterations");
            }
        }
        [Column(Name = "FullName", Storage = "_FullName", DbType = "NVarChar(100) NOT NULL", CanBeNull = false)]
        public string FullName
        {
            get { return _FullName; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_FullName, value)) return;
                SendPropertyChanging();
                _FullName = value;
                SendPropertyChanged("FullName");
            }
        }
        [Column(Name = "RoleId", Storage = "_RoleId", DbType = "Int NOT NULL", CanBeNull = false)]
        public int RoleId
        {
            get { return _RoleId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_RoleId, value)) return;
                if (_Role.HasLoadedOrAssignedValue) throw new ForeignKeyReferenceAlreadyHasValueException();
                SendPropertyChanging();
                _RoleId = value;
                SendPropertyChanged("RoleId");
            }
        }
        [Column(Name = "IsActive", Storage = "_IsActive", DbType = "Bit NOT NULL", CanBeNull = false)]
        public bool IsActive
        {
            get { return _IsActive; }
            set
            {
                if (EqualityComparer<bool>.Default.Equals(_IsActive, value)) return;
                SendPropertyChanging();
                _IsActive = value;
                SendPropertyChanged("IsActive");
            }
        }
        [Column(Name = "CreatedAt", Storage = "_CreatedAt", DbType = "DateTime NOT NULL", CanBeNull = false)]
        public DateTime CreatedAt
        {
            get { return _CreatedAt; }
            set
            {
                if (EqualityComparer<DateTime>.Default.Equals(_CreatedAt, value)) return;
                SendPropertyChanging();
                _CreatedAt = value;
                SendPropertyChanged("CreatedAt");
            }
        }
        [Column(Name = "LastLoginAt", Storage = "_LastLoginAt", DbType = "DateTime", CanBeNull = true, UpdateCheck = UpdateCheck.Never)]
        public DateTime? LastLoginAt
        {
            get { return _LastLoginAt; }
            set
            {
                if (EqualityComparer<DateTime?>.Default.Equals(_LastLoginAt, value)) return;
                SendPropertyChanging();
                _LastLoginAt = value;
                SendPropertyChanged("LastLoginAt");
            }
        }
        [Association(Name = "Roles_Users", Storage = "_Role", ThisKey = "RoleId", OtherKey = "RoleId", IsForeignKey = true)]
        public RoleRow Role
        {
            get { return _Role.Entity; }
            set
            {
                var previous = _Role.Entity;
                if (previous == value && _Role.HasLoadedOrAssignedValue) return;
                SendPropertyChanging();
                if (previous != null) { _Role.Entity = null; previous.Users.Remove(this); }
                _Role.Entity = value;
                if (value != null) { value.Users.Add(this); _RoleId = value.RoleId; }
                else _RoleId = default(int);
                SendPropertyChanged("Role");
            }
        }
        [Association(Name = "Users_InventoryLog", Storage = "_InventoryLogs", ThisKey = "UserId", OtherKey = "UserId")]
        public EntitySet<InventoryLogRow> InventoryLogs { get { return _InventoryLogs; } set { _InventoryLogs.Assign(value); } }
        private void attach_InventoryLogs(InventoryLogRow entity) { SendPropertyChanging(); entity.User = this; }
        private void detach_InventoryLogs(InventoryLogRow entity) { SendPropertyChanging(); entity.User = null; }
    }

    [Table(Name = "dbo.Categories")]
    public partial class CategoryRow : INotifyPropertyChanging, INotifyPropertyChanged
    {
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        private static readonly PropertyChangingEventArgs emptyChanging = new PropertyChangingEventArgs(String.Empty);
        protected virtual void SendPropertyChanging() { var h = PropertyChanging; if (h != null) h(this, emptyChanging); }
        protected virtual void SendPropertyChanged(string name) { var h = PropertyChanged; if (h != null) h(this, new PropertyChangedEventArgs(name)); }
        private int _CategoryId;
        private string _Name;
        private string _Description;
        private EntitySet<ProductRow> _Products;
        public CategoryRow()
        {
            _Products = new EntitySet<ProductRow>(attach_Products, detach_Products);
        }
        [Column(Name = "CategoryId", Storage = "_CategoryId", DbType = "Int IDENTITY NOT NULL", CanBeNull = false, IsPrimaryKey = true, IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
        public int CategoryId
        {
            get { return _CategoryId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_CategoryId, value)) return;
                SendPropertyChanging();
                _CategoryId = value;
                SendPropertyChanged("CategoryId");
            }
        }
        [Column(Name = "Name", Storage = "_Name", DbType = "NVarChar(100) NOT NULL", CanBeNull = false)]
        public string Name
        {
            get { return _Name; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Name, value)) return;
                SendPropertyChanging();
                _Name = value;
                SendPropertyChanged("Name");
            }
        }
        [Column(Name = "Description", Storage = "_Description", DbType = "NVarChar(200)", CanBeNull = true)]
        public string Description
        {
            get { return _Description; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Description, value)) return;
                SendPropertyChanging();
                _Description = value;
                SendPropertyChanged("Description");
            }
        }
        [Association(Name = "Categories_Products", Storage = "_Products", ThisKey = "CategoryId", OtherKey = "CategoryId")]
        public EntitySet<ProductRow> Products { get { return _Products; } set { _Products.Assign(value); } }
        private void attach_Products(ProductRow entity) { SendPropertyChanging(); entity.Category = this; }
        private void detach_Products(ProductRow entity) { SendPropertyChanging(); entity.Category = null; }
    }

    [Table(Name = "dbo.Products")]
    public partial class ProductRow : INotifyPropertyChanging, INotifyPropertyChanged
    {
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        private static readonly PropertyChangingEventArgs emptyChanging = new PropertyChangingEventArgs(String.Empty);
        protected virtual void SendPropertyChanging() { var h = PropertyChanging; if (h != null) h(this, emptyChanging); }
        protected virtual void SendPropertyChanged(string name) { var h = PropertyChanged; if (h != null) h(this, new PropertyChangedEventArgs(name)); }
        private int _ProductId;
        private string _Sku;
        private string _Barcode;
        private string _Name;
        private int _CategoryId;
        private decimal _Price;
        private decimal _Cost;
        private int _StockQty;
        private int _ReorderLevel;
        private Binary _Image;
        private bool _IsActive;
        private DateTime _CreatedAt;
        private DateTime _UpdatedAt;
        private Binary _RowVersion;
        private EntityRef<CategoryRow> _Category;
        private EntitySet<InventoryLogRow> _InventoryLogs;
        public ProductRow()
        {
            _InventoryLogs = new EntitySet<InventoryLogRow>(attach_InventoryLogs, detach_InventoryLogs);
        }
        [Column(Name = "ProductId", Storage = "_ProductId", DbType = "Int IDENTITY NOT NULL", CanBeNull = false, IsPrimaryKey = true, IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
        public int ProductId
        {
            get { return _ProductId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_ProductId, value)) return;
                SendPropertyChanging();
                _ProductId = value;
                SendPropertyChanged("ProductId");
            }
        }
        [Column(Name = "Sku", Storage = "_Sku", DbType = "NVarChar(30) NOT NULL", CanBeNull = false)]
        public string Sku
        {
            get { return _Sku; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Sku, value)) return;
                SendPropertyChanging();
                _Sku = value;
                SendPropertyChanged("Sku");
            }
        }
        [Column(Name = "Barcode", Storage = "_Barcode", DbType = "NVarChar(50)", CanBeNull = true)]
        public string Barcode
        {
            get { return _Barcode; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Barcode, value)) return;
                SendPropertyChanging();
                _Barcode = value;
                SendPropertyChanged("Barcode");
            }
        }
        [Column(Name = "Name", Storage = "_Name", DbType = "NVarChar(150) NOT NULL", CanBeNull = false)]
        public string Name
        {
            get { return _Name; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Name, value)) return;
                SendPropertyChanging();
                _Name = value;
                SendPropertyChanged("Name");
            }
        }
        [Column(Name = "CategoryId", Storage = "_CategoryId", DbType = "Int NOT NULL", CanBeNull = false)]
        public int CategoryId
        {
            get { return _CategoryId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_CategoryId, value)) return;
                if (_Category.HasLoadedOrAssignedValue) throw new ForeignKeyReferenceAlreadyHasValueException();
                SendPropertyChanging();
                _CategoryId = value;
                SendPropertyChanged("CategoryId");
            }
        }
        [Column(Name = "Price", Storage = "_Price", DbType = "Decimal(18,2) NOT NULL", CanBeNull = false)]
        public decimal Price
        {
            get { return _Price; }
            set
            {
                if (EqualityComparer<decimal>.Default.Equals(_Price, value)) return;
                SendPropertyChanging();
                _Price = value;
                SendPropertyChanged("Price");
            }
        }
        [Column(Name = "Cost", Storage = "_Cost", DbType = "Decimal(18,2) NOT NULL", CanBeNull = false)]
        public decimal Cost
        {
            get { return _Cost; }
            set
            {
                if (EqualityComparer<decimal>.Default.Equals(_Cost, value)) return;
                SendPropertyChanging();
                _Cost = value;
                SendPropertyChanged("Cost");
            }
        }
        [Column(Name = "StockQty", Storage = "_StockQty", DbType = "Int NOT NULL", CanBeNull = false)]
        public int StockQty
        {
            get { return _StockQty; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_StockQty, value)) return;
                SendPropertyChanging();
                _StockQty = value;
                SendPropertyChanged("StockQty");
            }
        }
        [Column(Name = "ReorderLevel", Storage = "_ReorderLevel", DbType = "Int NOT NULL", CanBeNull = false)]
        public int ReorderLevel
        {
            get { return _ReorderLevel; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_ReorderLevel, value)) return;
                SendPropertyChanging();
                _ReorderLevel = value;
                SendPropertyChanged("ReorderLevel");
            }
        }
        [Column(Name = "Image", Storage = "_Image", DbType = "VarBinary(MAX)", CanBeNull = true, UpdateCheck = UpdateCheck.Never)]
        public Binary Image
        {
            get { return _Image; }
            set
            {
                if (EqualityComparer<Binary>.Default.Equals(_Image, value)) return;
                SendPropertyChanging();
                _Image = value;
                SendPropertyChanged("Image");
            }
        }
        [Column(Name = "IsActive", Storage = "_IsActive", DbType = "Bit NOT NULL", CanBeNull = false)]
        public bool IsActive
        {
            get { return _IsActive; }
            set
            {
                if (EqualityComparer<bool>.Default.Equals(_IsActive, value)) return;
                SendPropertyChanging();
                _IsActive = value;
                SendPropertyChanged("IsActive");
            }
        }
        [Column(Name = "CreatedAt", Storage = "_CreatedAt", DbType = "DateTime NOT NULL", CanBeNull = false)]
        public DateTime CreatedAt
        {
            get { return _CreatedAt; }
            set
            {
                if (EqualityComparer<DateTime>.Default.Equals(_CreatedAt, value)) return;
                SendPropertyChanging();
                _CreatedAt = value;
                SendPropertyChanged("CreatedAt");
            }
        }
        [Column(Name = "UpdatedAt", Storage = "_UpdatedAt", DbType = "DateTime NOT NULL", CanBeNull = false)]
        public DateTime UpdatedAt
        {
            get { return _UpdatedAt; }
            set
            {
                if (EqualityComparer<DateTime>.Default.Equals(_UpdatedAt, value)) return;
                SendPropertyChanging();
                _UpdatedAt = value;
                SendPropertyChanged("UpdatedAt");
            }
        }
        [Column(Name = "RowVersion", Storage = "_RowVersion", DbType = "Timestamp NOT NULL", CanBeNull = false, IsDbGenerated = true, IsVersion = true, AutoSync = AutoSync.Always)]
        public Binary RowVersion
        {
            get { return _RowVersion; }
            set
            {
                if (EqualityComparer<Binary>.Default.Equals(_RowVersion, value)) return;
                SendPropertyChanging();
                _RowVersion = value;
                SendPropertyChanged("RowVersion");
            }
        }
        [Association(Name = "Categories_Products", Storage = "_Category", ThisKey = "CategoryId", OtherKey = "CategoryId", IsForeignKey = true)]
        public CategoryRow Category
        {
            get { return _Category.Entity; }
            set
            {
                var previous = _Category.Entity;
                if (previous == value && _Category.HasLoadedOrAssignedValue) return;
                SendPropertyChanging();
                if (previous != null) { _Category.Entity = null; previous.Products.Remove(this); }
                _Category.Entity = value;
                if (value != null) { value.Products.Add(this); _CategoryId = value.CategoryId; }
                else _CategoryId = default(int);
                SendPropertyChanged("Category");
            }
        }
        [Association(Name = "Products_InventoryLog", Storage = "_InventoryLogs", ThisKey = "ProductId", OtherKey = "ProductId")]
        public EntitySet<InventoryLogRow> InventoryLogs { get { return _InventoryLogs; } set { _InventoryLogs.Assign(value); } }
        private void attach_InventoryLogs(InventoryLogRow entity) { SendPropertyChanging(); entity.Product = this; }
        private void detach_InventoryLogs(InventoryLogRow entity) { SendPropertyChanging(); entity.Product = null; }
    }

    [Table(Name = "dbo.InventoryLog")]
    public partial class InventoryLogRow : INotifyPropertyChanging, INotifyPropertyChanged
    {
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        private static readonly PropertyChangingEventArgs emptyChanging = new PropertyChangingEventArgs(String.Empty);
        protected virtual void SendPropertyChanging() { var h = PropertyChanging; if (h != null) h(this, emptyChanging); }
        protected virtual void SendPropertyChanged(string name) { var h = PropertyChanged; if (h != null) h(this, new PropertyChangedEventArgs(name)); }
        private int _LogId;
        private int _ProductId;
        private int _ChangeQty;
        private string _Reason;
        private int _UserId;
        private DateTime _CreatedAt;
        private EntityRef<ProductRow> _Product;
        private EntityRef<UserRow> _User;
        public InventoryLogRow()
        {
        }
        [Column(Name = "LogId", Storage = "_LogId", DbType = "Int IDENTITY NOT NULL", CanBeNull = false, IsPrimaryKey = true, IsDbGenerated = true, AutoSync = AutoSync.OnInsert)]
        public int LogId
        {
            get { return _LogId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_LogId, value)) return;
                SendPropertyChanging();
                _LogId = value;
                SendPropertyChanged("LogId");
            }
        }
        [Column(Name = "ProductId", Storage = "_ProductId", DbType = "Int NOT NULL", CanBeNull = false)]
        public int ProductId
        {
            get { return _ProductId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_ProductId, value)) return;
                if (_Product.HasLoadedOrAssignedValue) throw new ForeignKeyReferenceAlreadyHasValueException();
                SendPropertyChanging();
                _ProductId = value;
                SendPropertyChanged("ProductId");
            }
        }
        [Column(Name = "ChangeQty", Storage = "_ChangeQty", DbType = "Int NOT NULL", CanBeNull = false)]
        public int ChangeQty
        {
            get { return _ChangeQty; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_ChangeQty, value)) return;
                SendPropertyChanging();
                _ChangeQty = value;
                SendPropertyChanged("ChangeQty");
            }
        }
        [Column(Name = "Reason", Storage = "_Reason", DbType = "NVarChar(200) NOT NULL", CanBeNull = false)]
        public string Reason
        {
            get { return _Reason; }
            set
            {
                if (EqualityComparer<string>.Default.Equals(_Reason, value)) return;
                SendPropertyChanging();
                _Reason = value;
                SendPropertyChanged("Reason");
            }
        }
        [Column(Name = "UserId", Storage = "_UserId", DbType = "Int NOT NULL", CanBeNull = false)]
        public int UserId
        {
            get { return _UserId; }
            set
            {
                if (EqualityComparer<int>.Default.Equals(_UserId, value)) return;
                if (_User.HasLoadedOrAssignedValue) throw new ForeignKeyReferenceAlreadyHasValueException();
                SendPropertyChanging();
                _UserId = value;
                SendPropertyChanged("UserId");
            }
        }
        [Column(Name = "CreatedAt", Storage = "_CreatedAt", DbType = "DateTime NOT NULL", CanBeNull = false)]
        public DateTime CreatedAt
        {
            get { return _CreatedAt; }
            set
            {
                if (EqualityComparer<DateTime>.Default.Equals(_CreatedAt, value)) return;
                SendPropertyChanging();
                _CreatedAt = value;
                SendPropertyChanged("CreatedAt");
            }
        }
        [Association(Name = "Products_InventoryLog", Storage = "_Product", ThisKey = "ProductId", OtherKey = "ProductId", IsForeignKey = true)]
        public ProductRow Product
        {
            get { return _Product.Entity; }
            set
            {
                var previous = _Product.Entity;
                if (previous == value && _Product.HasLoadedOrAssignedValue) return;
                SendPropertyChanging();
                if (previous != null) { _Product.Entity = null; previous.InventoryLogs.Remove(this); }
                _Product.Entity = value;
                if (value != null) { value.InventoryLogs.Add(this); _ProductId = value.ProductId; }
                else _ProductId = default(int);
                SendPropertyChanged("Product");
            }
        }
        [Association(Name = "Users_InventoryLog", Storage = "_User", ThisKey = "UserId", OtherKey = "UserId", IsForeignKey = true)]
        public UserRow User
        {
            get { return _User.Entity; }
            set
            {
                var previous = _User.Entity;
                if (previous == value && _User.HasLoadedOrAssignedValue) return;
                SendPropertyChanging();
                if (previous != null) { _User.Entity = null; previous.InventoryLogs.Remove(this); }
                _User.Entity = value;
                if (value != null) { value.InventoryLogs.Add(this); _UserId = value.UserId; }
                else _UserId = default(int);
                SendPropertyChanged("User");
            }
        }
    }

    [Table(Name = "dbo.vw_DashboardMetrics")]
    public partial class DashboardMetricsRow : INotifyPropertyChanging, INotifyPropertyChanged
    {
        public event PropertyChangingEventHandler PropertyChanging;
        public event PropertyChangedEventHandler PropertyChanged;
        private static readonly PropertyChangingEventArgs emptyChanging = new PropertyChangingEventArgs(String.Empty);
        protected virtual void SendPropertyChanging() { var h = PropertyChanging; if (h != null) h(this, emptyChanging); }
        protected virtual void SendPropertyChanged(string name) { var h = PropertyChanged; if (h != null) h(this, new PropertyChangedEventArgs(name)); }
        private int? _TotalProducts;
        private int? _ActiveProducts;
        private long? _TotalStock;
        private int? _LowStockCount;
        private decimal? _InventoryValue;
        public DashboardMetricsRow()
        {
        }
        [Column(Name = "TotalProducts", Storage = "_TotalProducts", DbType = "Int", CanBeNull = true)]
        public int? TotalProducts
        {
            get { return _TotalProducts; }
            set
            {
                if (EqualityComparer<int?>.Default.Equals(_TotalProducts, value)) return;
                SendPropertyChanging();
                _TotalProducts = value;
                SendPropertyChanged("TotalProducts");
            }
        }
        [Column(Name = "ActiveProducts", Storage = "_ActiveProducts", DbType = "Int", CanBeNull = true)]
        public int? ActiveProducts
        {
            get { return _ActiveProducts; }
            set
            {
                if (EqualityComparer<int?>.Default.Equals(_ActiveProducts, value)) return;
                SendPropertyChanging();
                _ActiveProducts = value;
                SendPropertyChanged("ActiveProducts");
            }
        }
        [Column(Name = "TotalStock", Storage = "_TotalStock", DbType = "BigInt", CanBeNull = true)]
        public long? TotalStock
        {
            get { return _TotalStock; }
            set
            {
                if (EqualityComparer<long?>.Default.Equals(_TotalStock, value)) return;
                SendPropertyChanging();
                _TotalStock = value;
                SendPropertyChanged("TotalStock");
            }
        }
        [Column(Name = "LowStockCount", Storage = "_LowStockCount", DbType = "Int", CanBeNull = true)]
        public int? LowStockCount
        {
            get { return _LowStockCount; }
            set
            {
                if (EqualityComparer<int?>.Default.Equals(_LowStockCount, value)) return;
                SendPropertyChanging();
                _LowStockCount = value;
                SendPropertyChanged("LowStockCount");
            }
        }
        [Column(Name = "InventoryValue", Storage = "_InventoryValue", DbType = "Decimal(38,2)", CanBeNull = true)]
        public decimal? InventoryValue
        {
            get { return _InventoryValue; }
            set
            {
                if (EqualityComparer<decimal?>.Default.Equals(_InventoryValue, value)) return;
                SendPropertyChanging();
                _InventoryValue = value;
                SendPropertyChanged("InventoryValue");
            }
        }
    }
}
```


## YuaYoPOS/Domain/Models.cs

```csharp
using System.Data.Linq;

namespace YuaYoPOS.Domain
{
    public sealed class UserSession
    {
        public int UserId { get; private set; }
        public string FullName { get; private set; }
        public string Role { get; private set; }
        internal UserSession(int id, string name, string role)
        { UserId = id; FullName = name; Role = role; }
        public bool CanManageInventory { get { return Role == "Admin" || Role == "Manager"; } }
    }
    public sealed class CategoryOption
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
    }
    public sealed class ProductModel
    {
        public int ProductId { get; set; }
        public string Sku { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQty { get; set; }
        public int ReorderLevel { get; set; }
        public bool IsActive { get; set; }
        public Binary RowVersion { get; set; }
        public string Status { get { return !IsActive ? "Archived" : StockQty <= ReorderLevel ? "Low stock" : "In stock"; } }
    }
    public sealed class DashboardModel
    {
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public long TotalStock { get; set; }
        public int LowStockCount { get; set; }
        public decimal InventoryValue { get; set; }
    }
    public enum ProductFilter { Active, Archived, All, LowStock }
}
```


## YuaYoPOS/Forms/LoginForm.cs

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using YuaYoPOS.Services;

namespace YuaYoPOS.Forms
{
    public sealed class LoginForm : Form
    {
        private readonly TextBox username=new TextBox { MaxLength=50, Dock=DockStyle.Fill };
        private readonly TextBox password=new TextBox { MaxLength=256, Dock=DockStyle.Fill, UseSystemPasswordChar=true };
        private readonly Label status=Ui.Label("",10,false,Ui.Danger);
        private readonly Button signIn;
        public LoginForm()
        {
            Ui.Setup(this,"YuaYoPOS | Sign in",new Size(760,450));
            FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
            var root=Ui.Table(2,1); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,42)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,58));
            var brand=Ui.Table(1,4); brand.BackColor=Ui.Navy; brand.Padding=new Padding(28);
            brand.RowStyles.Add(new RowStyle(SizeType.Percent,28)); brand.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            brand.RowStyles.Add(new RowStyle(SizeType.AutoSize)); brand.RowStyles.Add(new RowStyle(SizeType.Percent,72));
            brand.Controls.Add(Ui.Label("YuaYoPOS",28,true,Color.White),0,1);
            brand.Controls.Add(Ui.Label("Inventory management\n\nA simpler way to manage\nyour products and stock.",12,false,Color.FromArgb(204,223,239)),0,2);
            var form=Ui.Table(1,10); form.BackColor=Color.White; form.Padding=new Padding(36,25,36,20);
            form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,35));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute,26)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,34));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute,26)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,34));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute,35)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
            form.RowStyles.Add(new RowStyle(SizeType.Percent,100)); form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            form.Controls.Add(Ui.Label("Welcome back",23,true),0,0); form.Controls.Add(Ui.Label("Sign in to your account",11,false,Ui.Muted),0,1);
            form.Controls.Add(Ui.Label("Username",10,true),0,2); form.Controls.Add(username,0,3);
            form.Controls.Add(Ui.Label("Password",10,true),0,4); form.Controls.Add(password,0,5);
            var show=new CheckBox { Text="Show password", AutoSize=true, Margin=new Padding(0,4,0,4) };
            show.CheckedChanged+=(s,e)=>password.UseSystemPasswordChar=!show.Checked;
            form.Controls.Add(show,0,6);
            signIn=Ui.Button("Sign in",SignIn); signIn.Dock=DockStyle.Fill; form.Controls.Add(signIn,0,7);
            status.AutoSize=false; status.Dock=DockStyle.Fill; form.Controls.Add(status,0,8);
            form.Controls.Add(Ui.Label("Yongco database • Authorized access only",9,false,Ui.Muted),0,9);
            root.Controls.Add(brand,0,0); root.Controls.Add(form,1,0); Controls.Add(root);
            AcceptButton=signIn; Shown+=(s,e)=>username.Focus();
        }
        private void SignIn(object sender,EventArgs e)
        {
            status.Text="";
            if (username.Text.Trim().Length==0 || password.Text.Length==0) { status.Text="Enter your username and password."; return; }
            signIn.Enabled=false; UseWaitCursor=true;
            try
            {
                var session=new AuthService().Login(username.Text,password.Text);
                password.Clear();
                if (session==null) { status.Text="Invalid username or password, or account inactive."; password.Focus(); return; }
                UseWaitCursor=false;
                Hide();
                try { using (var dashboard=new MainForm(session)) dashboard.ShowDialog(); }
                finally { Show(); username.Focus(); }
            }
            catch (Exception ex) { password.Clear(); Ui.Log(ex); status.Text="Unable to sign in. Check the SQL Server connection and try again."; }
            finally { UseWaitCursor=false; signIn.Enabled=true; }
        }
    }
}
```


## YuaYoPOS/Forms/MainForm.cs

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using YuaYoPOS.Domain;
using YuaYoPOS.Services;

namespace YuaYoPOS.Forms
{
    public sealed class MainForm : Form
    {
        private readonly UserSession user;
        private readonly Panel workspace=new Panel { Dock=DockStyle.Fill, BackColor=Ui.Background };
        private readonly Button home, inventory;
        private Control currentPage;
        public MainForm(UserSession session)
        {
            user=session; Ui.Setup(this,"YuaYoPOS | Dashboard",new Size(1180,720)); MinimumSize=new Size(1000,620);
            var root=Ui.Table(2,1); root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,205)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            var side=Ui.Table(1,7); side.BackColor=Ui.Navy; side.Padding=new Padding(15,24,15,16);
            side.RowStyles.Add(new RowStyle(SizeType.Absolute,53)); side.RowStyles.Add(new RowStyle(SizeType.Absolute,34));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute,48)); side.RowStyles.Add(new RowStyle(SizeType.Absolute,48));
            side.RowStyles.Add(new RowStyle(SizeType.Percent,100)); side.RowStyles.Add(new RowStyle(SizeType.Absolute,72)); side.RowStyles.Add(new RowStyle(SizeType.Absolute,48));
            side.Controls.Add(Ui.Label("YuaYoPOS",20,true,Color.White),0,0);
            side.Controls.Add(Ui.Label("WORKSPACE",9,true,Color.FromArgb(171,197,221)),0,1);
            home=Nav("Dashboard",(s,e)=>ShowDashboard()); inventory=Nav("Inventory",(s,e)=>ShowInventory());
            inventory.Enabled=user.CanManageInventory; side.Controls.Add(home,0,2); side.Controls.Add(inventory,0,3);
            var who=Ui.Label(user.FullName+"\n"+user.Role,10,false,Color.White); who.AutoSize=false; who.Dock=DockStyle.Fill; who.AutoEllipsis=true; side.Controls.Add(who,0,5);
            side.Controls.Add(Nav("Log out",(s,e)=>{ if (MessageBox.Show(this,"Log out of your account?","YuaYoPOS",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes) Close(); }),0,6);
            root.Controls.Add(side,0,0); root.Controls.Add(workspace,1,0); Controls.Add(root);
            Load+=(s,e)=>ShowDashboard();
        }
        private Button Nav(string text, EventHandler click)
        { var b=Ui.Button(text,click,Ui.Navy); b.Dock=DockStyle.Fill; b.TextAlign=ContentAlignment.MiddleLeft; b.Margin=new Padding(0,2,0,2); return b; }
        private void ShowPage(Control page,Button active)
        {
            if (currentPage!=null) { workspace.Controls.Remove(currentPage); currentPage.Dispose(); }
            currentPage=page; page.Dock=DockStyle.Fill; workspace.Controls.Add(page);
            home.BackColor=active==home ? Ui.Teal : Ui.Navy; inventory.BackColor=active==inventory ? Ui.Teal : Ui.Navy;
        }
        private void ShowDashboard() { ShowPage(new DashboardPage(user),home); }
        private void ShowInventory() { if (user.CanManageInventory) ShowPage(new ProductForm(user),inventory); }
    }
    internal sealed class DashboardPage : UserControl
    {
        private readonly UserSession user;
        private readonly Label total=Ui.Label("—",24,true), active=Ui.Label("—",24,true), stock=Ui.Label("—",24,true), low=Ui.Label("—",24,true), value=Ui.Label("—",16,true);
        private readonly Label status=Ui.Label("",10,false,Ui.Muted);
        private readonly DataGridView grid=Ui.Grid();
        public DashboardPage(UserSession session)
        {
            user=session; BackColor=Ui.Background;
            var page=Ui.Table(1,6); page.Padding=new Padding(24);
            page.RowStyles.Add(new RowStyle(SizeType.Absolute,48)); page.RowStyles.Add(new RowStyle(SizeType.Absolute,38));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute,115)); page.RowStyles.Add(new RowStyle(SizeType.Absolute,48));
            page.RowStyles.Add(new RowStyle(SizeType.Percent,100)); page.RowStyles.Add(new RowStyle(SizeType.Absolute,30));
            var top=Ui.Table(2,1); top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            top.Controls.Add(Ui.Label("Dashboard",24,true),0,0); top.Controls.Add(Ui.Button("Refresh",(s,e)=>RefreshData(),Ui.Navy),1,0);
            page.Controls.Add(top,0,0); page.Controls.Add(Ui.Label("Welcome, "+user.FullName+". Here is your inventory overview.",11,false,Ui.Muted),0,1);
            var cards=Ui.Table(4,1); for(int i=0;i<4;i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,25));
            cards.Controls.Add(Card("Total products",total,Ui.Navy),0,0); cards.Controls.Add(Card("Active products",active,Ui.Teal),1,0);
            cards.Controls.Add(Card("Stock units",stock,Ui.Navy),2,0); cards.Controls.Add(Card("Low stock",low,Ui.Danger),3,0);
            page.Controls.Add(cards,0,2);
            var sub=Ui.Table(2,1); sub.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,45)); sub.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,55));
            sub.Controls.Add(Ui.Label("Low-stock products",15,true),0,0); value.Dock=DockStyle.Fill; value.TextAlign=ContentAlignment.MiddleRight; value.AutoSize=false; sub.Controls.Add(value,1,0); page.Controls.Add(sub,0,3);
            Ui.Column(grid,"Sku","SKU",110); Ui.Column(grid,"Name","Product",180,null,true); Ui.Column(grid,"Category","Category",115); Ui.Column(grid,"StockQty","Stock",75,"N0"); Ui.Column(grid,"ReorderLevel","Reorder",85,"N0");
            page.Controls.Add(grid,0,4); page.Controls.Add(status,0,5); Controls.Add(page); Load+=(s,e)=>RefreshData();
        }
        private Control Card(string caption,Label metric,Color accent)
        {
            var p=Ui.Table(1,2); p.BackColor=Color.White; p.Padding=new Padding(12); p.Margin=new Padding(0,2,10,8);
            p.RowStyles.Add(new RowStyle(SizeType.Absolute,28)); p.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var title=Ui.Label(caption,10,true,Ui.Muted); p.Controls.Add(title,0,0); metric.ForeColor=accent; metric.Dock=DockStyle.Fill; metric.AutoSize=false; metric.AutoEllipsis=true; p.Controls.Add(metric,0,1); return p;
        }
        private void RefreshData()
        {
            try
            {
                var svc=new DashboardService(); var m=svc.Metrics(user); var rows=svc.LowStock(user);
                total.Text=m.TotalProducts.ToString("N0"); active.Text=m.ActiveProducts.ToString("N0"); stock.Text=m.TotalStock.ToString("N0"); low.Text=m.LowStockCount.ToString("N0");
                value.Text="Cost value: PHP "+m.InventoryValue.ToString("N2"); grid.DataSource=rows;
                status.Text=(rows.Count==0 ? "No active products need restocking.  " : "Stock at or below reorder level.  ")+"Updated "+DateTime.Now.ToString("g");
            }
            catch(Exception ex) { total.Text=active.Text=stock.Text=low.Text="—"; value.Text="Cost value: unavailable"; grid.DataSource=null; status.Text=Ui.ErrorMessage(ex); }
        }
    }
}
```


## YuaYoPOS/Forms/ProductEditorForm.cs

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using YuaYoPOS.Domain;
using YuaYoPOS.Services;

namespace YuaYoPOS.Forms
{
    public sealed class ProductEditorForm : Form
    {
        private readonly InventoryService service;
        private readonly ProductModel original;
        private readonly TextBox sku=new TextBox { MaxLength=30 }, barcode=new TextBox { MaxLength=50 }, name=new TextBox { MaxLength=150 };
        private readonly ComboBox category=new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly NumericUpDown price=Money(),cost=Money(),stock=Quantity(),reorder=Quantity();
        private readonly Label error=Ui.Label("",10,false,Ui.Danger);
        private readonly Button save;
        private static NumericUpDown Money() { return new NumericUpDown { DecimalPlaces=2, Minimum=0, Maximum=9999999999999999.99m, ThousandsSeparator=true }; }
        private static NumericUpDown Quantity() { return new NumericUpDown { Minimum=0, Maximum=int.MaxValue, ThousandsSeparator=true }; }
        public ProductEditorForm(InventoryService svc, ProductModel product)
        {
            service=svc; original=product; Ui.Setup(this,product==null ? "Add product" : "Edit product",new Size(550,565));
            StartPosition=FormStartPosition.CenterParent; FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=false; MinimizeBox=false;
            var t=Ui.Table(2,12); t.Padding=new Padding(24); t.BackColor=Color.White;
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,155)); t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            t.RowStyles.Add(new RowStyle(SizeType.Absolute,45)); t.RowStyles.Add(new RowStyle(SizeType.Absolute,35));
            for(int i=0;i<8;i++) t.RowStyles.Add(new RowStyle(SizeType.Absolute,39));
            t.RowStyles.Add(new RowStyle(SizeType.Percent,100)); t.RowStyles.Add(new RowStyle(SizeType.Absolute,48));
            var heading=Ui.Label(product==null ? "New product" : "Edit product",21,true); t.Controls.Add(heading,0,0); t.SetColumnSpan(heading,2);
            var hint=Ui.Label("Fields marked * are required.",10,false,Ui.Muted); t.Controls.Add(hint,0,1); t.SetColumnSpan(hint,2);
            Add(t,"SKU *",sku,2); Add(t,"Barcode",barcode,3); Add(t,"Product name *",name,4); Add(t,"Category *",category,5);
            Add(t,"Selling price (PHP)",price,6); Add(t,"Cost price (PHP)",cost,7); Add(t,"Stock quantity",stock,8); Add(t,"Reorder level",reorder,9);
            error.AutoSize=false; error.Dock=DockStyle.Fill; t.Controls.Add(error,0,10); t.SetColumnSpan(error,2);
            var buttons=Ui.Bar(); buttons.FlowDirection=FlowDirection.RightToLeft; save=Ui.Button("Save product",SaveProduct); save.Enabled=false;
            var cancel=Ui.Button("Cancel",null,Ui.Navy); cancel.DialogResult=DialogResult.Cancel; buttons.Controls.Add(save); buttons.Controls.Add(cancel); t.Controls.Add(buttons,0,11); t.SetColumnSpan(buttons,2);
            Controls.Add(t); AcceptButton=save; CancelButton=cancel; Load+=(s,e)=>LoadFields();
        }
        private static void Add(TableLayoutPanel table,string caption,Control control,int row)
        { var label=Ui.Label(caption,10,true); label.Margin=new Padding(0,6,0,0); table.Controls.Add(label,0,row); control.Dock=DockStyle.Top; control.Margin=new Padding(0,3,0,0); table.Controls.Add(control,1,row); }
        private void LoadFields()
        {
            try
            {
                category.DisplayMember="Name"; category.ValueMember="CategoryId"; category.DataSource=service.Categories();
                if(original==null) { category.SelectedIndex=-1; reorder.Value=5; }
                else { sku.Text=original.Sku; barcode.Text=original.Barcode ?? ""; name.Text=original.Name; category.SelectedValue=original.CategoryId; price.Value=original.Price; cost.Value=original.Cost; stock.Value=original.StockQty; reorder.Value=original.ReorderLevel; }
                save.Enabled=true; sku.Focus();
            }
            catch(Exception ex) { error.Text=Ui.ErrorMessage(ex); }
        }
        private void SaveProduct(object sender,EventArgs e)
        {
            error.Text=""; save.Enabled=false;
            try
            {
                if(category.SelectedValue==null) throw new ArgumentException("Choose a category.");
                service.Save(new ProductModel { ProductId=original==null ? 0 : original.ProductId, RowVersion=original==null ? null : original.RowVersion,
                    Sku=sku.Text, Barcode=barcode.Text, Name=name.Text, CategoryId=(int)category.SelectedValue, Price=price.Value, Cost=cost.Value,
                    StockQty=(int)stock.Value, ReorderLevel=(int)reorder.Value, IsActive=original==null || original.IsActive });
                DialogResult=DialogResult.OK; Close();
            }
            catch(Exception ex) { error.Text=Ui.ErrorMessage(ex); }
            finally { if(!IsDisposed) save.Enabled=true; }
        }
    }
}
```


## YuaYoPOS/Forms/ProductForm.cs

```csharp
using System;
using System.Drawing;
using System.Windows.Forms;
using YuaYoPOS.Domain;
using YuaYoPOS.Services;

namespace YuaYoPOS.Forms
{
    // Embedded inventory screen, so navigation stays inside MainForm.
    public sealed class ProductForm : UserControl
    {
        private readonly UserSession user;
        private readonly InventoryService service;
        private readonly TextBox search=new TextBox { Width=220, MaxLength=150 };
        private readonly ComboBox filter=new ComboBox { Width=120, DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly DataGridView grid=Ui.Grid();
        private readonly Label status=Ui.Label("",10,false,Ui.Muted);
        private readonly Button edit,archive,restore,delete;
        private ProductModel Selected { get { return grid.CurrentRow==null ? null : grid.CurrentRow.DataBoundItem as ProductModel; } }
        public ProductForm(UserSession session)
        {
            user=session; service=new InventoryService(user); BackColor=Ui.Background;
            var page=Ui.Table(1,6); page.Padding=new Padding(24);
            page.RowStyles.Add(new RowStyle(SizeType.Absolute,48)); page.RowStyles.Add(new RowStyle(SizeType.Absolute,35));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute,55)); page.RowStyles.Add(new RowStyle(SizeType.Absolute,55));
            page.RowStyles.Add(new RowStyle(SizeType.Percent,100)); page.RowStyles.Add(new RowStyle(SizeType.Absolute,32));
            page.Controls.Add(Ui.Label("Inventory management",24,true),0,0);
            page.Controls.Add(Ui.Label("Search, create and maintain your product records.",11,false,Ui.Muted),0,1);
            var tools=Ui.Bar(); var searchLabel=Ui.Label("Search",10,true); searchLabel.Margin=new Padding(0,10,8,0); search.Margin=new Padding(0,9,10,0); filter.Margin=new Padding(0,9,10,0);
            filter.Items.AddRange(new object[]{"Active","Archived","All products","Low stock"}); filter.SelectedIndex=0;
            tools.Controls.Add(searchLabel); tools.Controls.Add(search); tools.Controls.Add(filter); tools.Controls.Add(Ui.Button("Search",(s,e)=>LoadRows(),Ui.Navy));
            tools.Controls.Add(Ui.Button("Refresh",(s,e)=>{ search.Clear(); LoadRows(); },Ui.Navy)); page.Controls.Add(tools,0,2);
            var actions=Ui.Bar(); actions.Controls.Add(Ui.Button("+ Add product",(s,e)=>OpenEditor(null)));
            edit=Ui.Button("Edit",(s,e)=>{ var p=Selected; if(p!=null) OpenEditor(p); },Ui.Navy);
            archive=Ui.Button("Delete / archive",(s,e)=>ChangeStatus(false),Ui.Danger); restore=Ui.Button("Restore",(s,e)=>ChangeStatus(true));
            delete=Ui.Button("Delete permanently",(s,e)=>PermanentDelete(),Ui.Danger);
            actions.Controls.Add(edit); actions.Controls.Add(archive); actions.Controls.Add(restore); if(user.Role=="Admin") actions.Controls.Add(delete); else delete.Dispose();
            page.Controls.Add(actions,0,3);
            Ui.Column(grid,"Sku","SKU",100); Ui.Column(grid,"Name","Product name",165,null,true); Ui.Column(grid,"Barcode","Barcode",130); Ui.Column(grid,"Category","Category",110);
            Ui.Column(grid,"Price","Price (PHP)",100,"N2"); Ui.Column(grid,"Cost","Cost (PHP)",100,"N2"); Ui.Column(grid,"StockQty","Stock",65,"N0"); Ui.Column(grid,"ReorderLevel","Reorder",75,"N0"); Ui.Column(grid,"Status","Status",100);
            page.Controls.Add(grid,0,4); page.Controls.Add(status,0,5); Controls.Add(page);
            grid.SelectionChanged+=(s,e)=>UpdateActions(); grid.CellDoubleClick+=(s,e)=>{ if(e.RowIndex>=0 && Selected!=null) OpenEditor(Selected); };
            grid.RowPrePaint+=(s,e)=>{ var row=grid.Rows[e.RowIndex]; var p=row.DataBoundItem as ProductModel; if(p!=null) row.DefaultCellStyle.ForeColor=!p.IsActive ? Ui.Muted : p.StockQty<=p.ReorderLevel ? Ui.Danger : Ui.Ink; };
            search.KeyDown+=(s,e)=>{ if(e.KeyCode==Keys.Enter) { e.SuppressKeyPress=true; LoadRows(); } }; filter.SelectedIndexChanged+=(s,e)=>LoadRows();
            Load+=(s,e)=>LoadRows(); UpdateActions();
        }
        private void LoadRows()
        {
            try { var rows=service.Search(search.Text,(ProductFilter)filter.SelectedIndex); grid.DataSource=rows; status.Text=rows.Count+" product(s) • Search by SKU, name or barcode. Red text indicates low stock."; }
            catch(Exception ex) { grid.DataSource=null; status.Text=Ui.ErrorMessage(ex); }
            UpdateActions();
        }
        private void UpdateActions()
        {
            var p=Selected; edit.Enabled=p!=null; archive.Enabled=p!=null && p.IsActive; restore.Enabled=p!=null && !p.IsActive;
            if(user.Role=="Admin") delete.Enabled=p!=null && !p.IsActive && p.StockQty==0;
        }
        private void OpenEditor(ProductModel p)
        {
            using(var editor=new ProductEditorForm(service,p))
                if(editor.ShowDialog(this)==DialogResult.OK) { search.Clear(); if(p==null) filter.SelectedIndex=0; LoadRows(); }
        }
        private void ChangeStatus(bool active)
        {
            var p=Selected; if(p==null) return;
            string question=active ? "Restore "+p.Name+" to active inventory?" : "Archive "+p.Name+"? Its quantity and history will be retained.";
            if(MessageBox.Show(this,question,"Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
            try { if(active) service.Restore(p); else service.Archive(p); LoadRows(); }
            catch(Exception ex) { Ui.Error(this,ex); }
        }
        private void PermanentDelete()
        {
            var p=Selected; if(p==null) return;
            if(MessageBox.Show(this,"Permanently delete "+p.Name+"? This cannot be undone.","Confirm permanent deletion",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            try { service.DeletePermanently(p); LoadRows(); } catch(Exception ex) { Ui.Error(this,ex); }
        }
    }
}
```


## YuaYoPOS/Forms/Ui.cs

```csharp
using System;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YuaYoPOS.Forms
{
    internal static class Ui
    {
        public static readonly Color Navy=Color.FromArgb(25,52,82), Teal=Color.FromArgb(8,126,121), Ink=Color.FromArgb(30,41,59),
            Muted=Color.FromArgb(90,105,122), Background=Color.FromArgb(241,245,249), Danger=Color.FromArgb(172,45,54);
        public static Font Font(float size=10, bool bold=false) { return new Font("Segoe UI",size,bold ? FontStyle.Bold : FontStyle.Regular); }
        public static Label Label(string text, float size=10, bool bold=false, Color? color=null)
        { return new Label { Text=text, Font=Font(size,bold), ForeColor=color ?? Ink, AutoSize=true, Margin=new Padding(0,4,0,4) }; }
        public static Button Button(string text, EventHandler handler, Color? color=null)
        {
            var b=new Button { Text=text, AutoSize=true, AutoSizeMode=AutoSizeMode.GrowAndShrink, MinimumSize=new Size(90,36),
                Padding=new Padding(10,0,10,0), BackColor=color ?? Teal, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand, Margin=new Padding(0,3,8,3) };
            b.FlatAppearance.BorderSize=0; if (handler != null) b.Click+=handler; return b;
        }
        public static void Setup(Form f, string title, Size size)
        { f.Text=title; f.Font=Font(); f.AutoScaleMode=AutoScaleMode.Font; f.BackColor=Background; f.ForeColor=Ink; f.ClientSize=size; f.StartPosition=FormStartPosition.CenterScreen; }
        public static TableLayoutPanel Table(int cols, int rows)
        { return new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=cols, RowCount=rows, Margin=Padding.Empty, Padding=Padding.Empty }; }
        public static FlowLayoutPanel Bar()
        { return new FlowLayoutPanel { Dock=DockStyle.Fill, WrapContents=false, FlowDirection=FlowDirection.LeftToRight, AutoScroll=true, Margin=Padding.Empty }; }
        public static DataGridView Grid()
        {
            var g=new DataGridView { Dock=DockStyle.Fill, BackgroundColor=Color.White, BorderStyle=BorderStyle.FixedSingle, ReadOnly=true,
                AllowUserToAddRows=false, AllowUserToDeleteRows=false, AllowUserToResizeRows=false, AutoGenerateColumns=false,
                MultiSelect=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible=false,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None, EnableHeadersVisualStyles=false, RowTemplate={ Height=32 }, ColumnHeadersHeight=36 };
            g.ColumnHeadersDefaultCellStyle.BackColor=Navy; g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            g.ColumnHeadersDefaultCellStyle.Font=Font(10,true); g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(220,238,245);
            g.DefaultCellStyle.SelectionForeColor=Ink; g.DefaultCellStyle.ForeColor=Ink; g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(248,250,252);
            return g;
        }
        public static void Column(DataGridView g,string property,string title,int width,string format=null,bool fill=false)
        {
            var c=new DataGridViewTextBoxColumn { DataPropertyName=property, Name=property, HeaderText=title, Width=width, MinimumWidth=width, SortMode=DataGridViewColumnSortMode.NotSortable };
            if (fill) c.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
            if (format != null) { c.DefaultCellStyle.Format=format; c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight; }
            g.Columns.Add(c);
        }
        public static string ErrorMessage(Exception ex)
        {
            if (ex is ChangeConflictException) return "Another change was saved. Refresh the list and try again.";
            var sql=ex as SqlException;
            if (sql != null)
            {
                if (sql.Number==2601 || sql.Number==2627) return "The SKU or barcode is already in use.";
                if (sql.Number==547) return "The record is referenced by history or violates a database rule.";
                if (sql.Number==1205) return "The database is busy. Please refresh and try again.";
                if (sql.Number==8115) return "A numeric value is too large.";
                Log(ex); return "Unable to complete the database operation. Check SQL Server and try again.";
            }
            if (ex is ArgumentException || ex is InvalidOperationException) return ex.Message;
            Log(ex); return "An unexpected error occurred. See the application log for support.";
        }
        public static void Log(Exception ex)
        {
            try { string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YuaYoPOS"); Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir,"errors.log"),DateTime.Now.ToString("s")+" "+ex.GetType().Name+Environment.NewLine); } catch { }
        }
        public static void Error(IWin32Window owner, Exception ex) { MessageBox.Show(owner,ErrorMessage(ex),"YuaYoPOS",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
    }
}
```


## YuaYoPOS/Program.cs

```csharp
using System;
using System.Windows.Forms;
using YuaYoPOS.Forms;

namespace YuaYoPOS
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException+=(s,e)=>{ Ui.Log(e.Exception); MessageBox.Show("An unexpected error occurred. Please restart if necessary.","YuaYoPOS",MessageBoxButtons.OK,MessageBoxIcon.Error); };
            Application.Run(new LoginForm());
        }
    }
}
```


## YuaYoPOS/Services/Services.cs

```csharp
using System;
using System.Collections.Generic;
using YuaYoPOS.Data;
using YuaYoPOS.Domain;

namespace YuaYoPOS.Services
{
    public sealed class AuthService
    {
        public UserSession Login(string username, string password)
        {
            username = (username ?? "").Trim();
            if (username.Length == 0 || username.Length > 50 || string.IsNullOrEmpty(password) || password.Length > 256) return null;
            return new UserRepository().Login(username, password);
        }
    }
    public sealed class InventoryService
    {
        private readonly ProductRepository repository;
        public InventoryService(UserSession user) { repository = new ProductRepository(user); }
        public List<ProductModel> Search(string search, ProductFilter filter) { return repository.Search((search ?? "").Trim(), filter); }
        public List<CategoryOption> Categories() { return repository.Categories(); }
        public void Save(ProductModel p)
        {
            p.Sku=(p.Sku ?? "").Trim(); p.Name=(p.Name ?? "").Trim(); p.Barcode=(p.Barcode ?? "").Trim();
            if (p.Barcode.Length == 0) p.Barcode=null;
            if (p.Sku.Length == 0 || p.Sku.Length > 30 || p.Name.Length == 0 || p.Name.Length > 150)
                throw new ArgumentException("Enter a SKU (1–30 characters) and product name (1–150 characters).");
            if (p.Barcode != null && p.Barcode.Length > 50) throw new ArgumentException("Barcode must be at most 50 characters.");
            if (p.CategoryId <= 0) throw new ArgumentException("Choose a category.");
            if (p.Price < 0 || p.Cost < 0 || p.Price > 9999999999999999.99m || p.Cost > 9999999999999999.99m ||
                decimal.Round(p.Price,2) != p.Price || decimal.Round(p.Cost,2) != p.Cost || p.StockQty < 0 || p.ReorderLevel < 0)
                throw new ArgumentException("Use non-negative stock and reorder levels, and prices with at most two decimal places.");
            repository.Save(p);
        }
        public void Archive(ProductModel p) { repository.SetActive(p, false); }
        public void Restore(ProductModel p) { repository.SetActive(p, true); }
        public void DeletePermanently(ProductModel p) { repository.DeletePermanently(p); }
    }
    public sealed class DashboardService
    {
        public DashboardModel Metrics(UserSession user) { return new DashboardRepository().Metrics(user); }
        public List<ProductModel> LowStock(UserSession user) { return new DashboardRepository().LowStock(user); }
    }
}
```


## YuaYoPOS/YuaYoPOS.csproj

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="15.0" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
  <Import Project="$(MSBuildExtensionsPath)\$(MSBuildToolsVersion)\Microsoft.Common.props" Condition="Exists('$(MSBuildExtensionsPath)\$(MSBuildToolsVersion)\Microsoft.Common.props')" />
  <PropertyGroup>
    <Configuration Condition=" '$(Configuration)' == '' ">Debug</Configuration>
    <Platform Condition=" '$(Platform)' == '' ">AnyCPU</Platform>
    <ProjectGuid>{AA12703A-4E86-4F6D-9BC7-6F30D8E0906D}</ProjectGuid>
    <OutputType>WinExe</OutputType><RootNamespace>YuaYoPOS</RootNamespace><AssemblyName>YuaYoPOS</AssemblyName>
    <TargetFrameworkVersion>v4.8</TargetFrameworkVersion><AutoGenerateBindingRedirects>true</AutoGenerateBindingRedirects>
    <LangVersion>7.3</LangVersion><StartupObject>YuaYoPOS.Program</StartupObject>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Debug|AnyCPU' ">
    <DebugSymbols>true</DebugSymbols><DebugType>full</DebugType><Optimize>false</Optimize><OutputPath>bin\Debug\</OutputPath><DefineConstants>DEBUG;TRACE</DefineConstants><WarningLevel>4</WarningLevel>
  </PropertyGroup>
  <PropertyGroup Condition=" '$(Configuration)|$(Platform)' == 'Release|AnyCPU' ">
    <DebugType>pdbonly</DebugType><Optimize>true</Optimize><OutputPath>bin\Release\</OutputPath><DefineConstants>TRACE</DefineConstants><WarningLevel>4</WarningLevel>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="System" /><Reference Include="System.Core" /><Reference Include="System.Configuration" /><Reference Include="System.Data" />
    <Reference Include="System.Data.Linq" /><Reference Include="System.Drawing" /><Reference Include="System.Windows.Forms" /><Reference Include="System.Xml" /><Reference Include="System.Transactions" />
  </ItemGroup>
  <ItemGroup>
    <Compile Include="Data\PasswordHasher.cs" />
    <Compile Include="Data\Repositories.cs" />
    <Compile Include="Data\Db.cs" />
    <Compile Include="Data\Yongco.designer.cs">
      <AutoGen>True</AutoGen><DesignTime>True</DesignTime><DependentUpon>Yongco.dbml</DependentUpon>
    </Compile>
    <None Include="Data\Yongco.dbml">
      <Generator>MSLinqToSQLGenerator</Generator><LastGenOutput>Yongco.designer.cs</LastGenOutput><CustomToolNamespace>YuaYoPOS.Data</CustomToolNamespace><SubType>Designer</SubType>
    </None>
    <None Include="Data\Yongco.dbml.layout"><DependentUpon>Yongco.dbml</DependentUpon></None>
    <Compile Include="Domain\Models.cs" />
    <Compile Include="Forms\LoginForm.cs"><SubType>Form</SubType></Compile>
    <Compile Include="Forms\MainForm.cs"><SubType>Form</SubType></Compile>
    <Compile Include="Forms\ProductEditorForm.cs"><SubType>Form</SubType></Compile>
    <Compile Include="Forms\ProductForm.cs" />
    <Compile Include="Forms\Ui.cs" />
    <Compile Include="Program.cs" />
    <Compile Include="Services\Services.cs" />
    <None Include="App.config" />
  </ItemGroup>
  <Import Project="$(MSBuildToolsPath)\Microsoft.CSharp.targets" />
</Project>
```


## YuaYoPOS.sln

```text
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
VisualStudioVersion = 17.0.31903.59
MinimumVisualStudioVersion = 10.0.40219.1
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "YuaYoPOS", "YuaYoPOS\YuaYoPOS.csproj", "{AA12703A-4E86-4F6D-9BC7-6F30D8E0906D}"
EndProject
Global
    GlobalSection(SolutionConfigurationPlatforms) = preSolution
        Debug|Any CPU = Debug|Any CPU
        Release|Any CPU = Release|Any CPU
    EndGlobalSection
    GlobalSection(ProjectConfigurationPlatforms) = postSolution
        {AA12703A-4E86-4F6D-9BC7-6F30D8E0906D}.Debug|Any CPU.ActiveCfg = Debug|Any CPU
        {AA12703A-4E86-4F6D-9BC7-6F30D8E0906D}.Debug|Any CPU.Build.0 = Debug|Any CPU
        {AA12703A-4E86-4F6D-9BC7-6F30D8E0906D}.Release|Any CPU.ActiveCfg = Release|Any CPU
        {AA12703A-4E86-4F6D-9BC7-6F30D8E0906D}.Release|Any CPU.Build.0 = Release|Any CPU
    EndGlobalSection
EndGlobal
```
