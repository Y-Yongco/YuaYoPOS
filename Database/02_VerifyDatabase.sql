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
