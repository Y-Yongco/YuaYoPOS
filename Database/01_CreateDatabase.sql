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
