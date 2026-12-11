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
