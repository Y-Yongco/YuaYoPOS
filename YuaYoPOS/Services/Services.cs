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
