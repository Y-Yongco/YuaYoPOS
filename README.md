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

The DBML and companion source have been checked for schema and project-file consistency. Windows Forms compilation, UI rendering, and live SQL Server integration require a Windows/SQL Server environment and have not been executed here. Use the above smoke tests before deployment.

## Standalone installer and GitHub submission

See [INSTALLER_GUIDE.md](INSTALLER_GUIDE.md) for creating a setup EXE with a snapshot of your existing database. Source builds continue using the configured development SQL Server; the installer stages a separate LocalDB configuration.
