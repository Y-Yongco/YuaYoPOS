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
