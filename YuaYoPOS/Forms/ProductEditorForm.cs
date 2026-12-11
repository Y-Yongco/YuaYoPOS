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
