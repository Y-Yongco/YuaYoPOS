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
