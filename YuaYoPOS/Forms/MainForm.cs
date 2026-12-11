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
