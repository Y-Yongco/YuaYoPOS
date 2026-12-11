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
