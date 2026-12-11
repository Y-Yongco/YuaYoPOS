using System;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YuaYoPOS.Forms
{
    internal static class Ui
    {
        public static readonly Color Navy=Color.FromArgb(25,52,82), Teal=Color.FromArgb(8,126,121), Ink=Color.FromArgb(30,41,59),
            Muted=Color.FromArgb(90,105,122), Background=Color.FromArgb(241,245,249), Danger=Color.FromArgb(172,45,54);
        public static Font Font(float size=10, bool bold=false) { return new Font("Segoe UI",size,bold ? FontStyle.Bold : FontStyle.Regular); }
        public static Label Label(string text, float size=10, bool bold=false, Color? color=null)
        { return new Label { Text=text, Font=Font(size,bold), ForeColor=color ?? Ink, AutoSize=true, Margin=new Padding(0,4,0,4) }; }
        public static Button Button(string text, EventHandler handler, Color? color=null)
        {
            var b=new Button { Text=text, AutoSize=true, AutoSizeMode=AutoSizeMode.GrowAndShrink, MinimumSize=new Size(90,36),
                Padding=new Padding(10,0,10,0), BackColor=color ?? Teal, ForeColor=Color.White, FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand, Margin=new Padding(0,3,8,3) };
            b.FlatAppearance.BorderSize=0; if (handler != null) b.Click+=handler; return b;
        }
        public static void Setup(Form f, string title, Size size)
        { f.Text=title; f.Font=Font(); f.AutoScaleMode=AutoScaleMode.Font; f.BackColor=Background; f.ForeColor=Ink; f.ClientSize=size; f.StartPosition=FormStartPosition.CenterScreen; }
        public static TableLayoutPanel Table(int cols, int rows)
        { return new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=cols, RowCount=rows, Margin=Padding.Empty, Padding=Padding.Empty }; }
        public static FlowLayoutPanel Bar()
        { return new FlowLayoutPanel { Dock=DockStyle.Fill, WrapContents=false, FlowDirection=FlowDirection.LeftToRight, AutoScroll=true, Margin=Padding.Empty }; }
        public static DataGridView Grid()
        {
            var g=new DataGridView { Dock=DockStyle.Fill, BackgroundColor=Color.White, BorderStyle=BorderStyle.FixedSingle, ReadOnly=true,
                AllowUserToAddRows=false, AllowUserToDeleteRows=false, AllowUserToResizeRows=false, AutoGenerateColumns=false,
                MultiSelect=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible=false,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None, EnableHeadersVisualStyles=false, RowTemplate={ Height=32 }, ColumnHeadersHeight=36 };
            g.ColumnHeadersDefaultCellStyle.BackColor=Navy; g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
            g.ColumnHeadersDefaultCellStyle.Font=Font(10,true); g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(220,238,245);
            g.DefaultCellStyle.SelectionForeColor=Ink; g.DefaultCellStyle.ForeColor=Ink; g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(248,250,252);
            return g;
        }
        public static void Column(DataGridView g,string property,string title,int width,string format=null,bool fill=false)
        {
            var c=new DataGridViewTextBoxColumn { DataPropertyName=property, Name=property, HeaderText=title, Width=width, MinimumWidth=width, SortMode=DataGridViewColumnSortMode.NotSortable };
            if (fill) c.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
            if (format != null) { c.DefaultCellStyle.Format=format; c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight; }
            g.Columns.Add(c);
        }
        public static string ErrorMessage(Exception ex)
        {
            if (ex is ChangeConflictException) return "Another change was saved. Refresh the list and try again.";
            var sql=ex as SqlException;
            if (sql != null)
            {
                if (sql.Number==2601 || sql.Number==2627) return "The SKU or barcode is already in use.";
                if (sql.Number==547) return "The record is referenced by history or violates a database rule.";
                if (sql.Number==1205) return "The database is busy. Please refresh and try again.";
                if (sql.Number==8115) return "A numeric value is too large.";
                Log(ex); return "Unable to complete the database operation. Check SQL Server and try again.";
            }
            if (ex is ArgumentException || ex is InvalidOperationException) return ex.Message;
            Log(ex); return "An unexpected error occurred. See the application log for support.";
        }
        public static void Log(Exception ex)
        {
            try { string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YuaYoPOS"); Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir,"errors.log"),DateTime.Now.ToString("s")+" "+ex.GetType().Name+Environment.NewLine); } catch { }
        }
        public static void Error(IWin32Window owner, Exception ex) { MessageBox.Show(owner,ErrorMessage(ex),"YuaYoPOS",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
    }
}
