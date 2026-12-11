using System;
using System.Drawing;
using System.Windows.Forms;
using YuaYoPOS.Services;

namespace YuaYoPOS.Forms
{
    public sealed class LoginForm : Form
    {
        private readonly TextBox username=new TextBox { MaxLength=50, Dock=DockStyle.Fill };
        private readonly TextBox password=new TextBox { MaxLength=256, Dock=DockStyle.Fill, UseSystemPasswordChar=true };
        private readonly Label status=Ui.Label("",10,false,Ui.Danger);
        private readonly Button signIn;
        public LoginForm()
        {
            Ui.Setup(this,"YuaYoPOS | Sign in",new Size(760,450));
            FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
            var root=Ui.Table(2,1); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,42)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,58));
            var brand=Ui.Table(1,4); brand.BackColor=Ui.Navy; brand.Padding=new Padding(28);
            brand.RowStyles.Add(new RowStyle(SizeType.Percent,28)); brand.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            brand.RowStyles.Add(new RowStyle(SizeType.AutoSize)); brand.RowStyles.Add(new RowStyle(SizeType.Percent,72));
            brand.Controls.Add(Ui.Label("YuaYoPOS",28,true,Color.White),0,1);
            brand.Controls.Add(Ui.Label("Inventory management\n\nA simpler way to manage\nyour products and stock.",12,false,Color.FromArgb(204,223,239)),0,2);
            var form=Ui.Table(1,10); form.BackColor=Color.White; form.Padding=new Padding(36,25,36,20);
            form.RowStyles.Add(new RowStyle(SizeType.AutoSize)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,35));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute,26)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,34));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute,26)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,34));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute,35)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,50));
            form.RowStyles.Add(new RowStyle(SizeType.Percent,100)); form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            form.Controls.Add(Ui.Label("Welcome back",23,true),0,0); form.Controls.Add(Ui.Label("Sign in to your account",11,false,Ui.Muted),0,1);
            form.Controls.Add(Ui.Label("Username",10,true),0,2); form.Controls.Add(username,0,3);
            form.Controls.Add(Ui.Label("Password",10,true),0,4); form.Controls.Add(password,0,5);
            var show=new CheckBox { Text="Show password", AutoSize=true, Margin=new Padding(0,4,0,4) };
            show.CheckedChanged+=(s,e)=>password.UseSystemPasswordChar=!show.Checked;
            form.Controls.Add(show,0,6);
            signIn=Ui.Button("Sign in",SignIn); signIn.Dock=DockStyle.Fill; form.Controls.Add(signIn,0,7);
            status.AutoSize=false; status.Dock=DockStyle.Fill; form.Controls.Add(status,0,8);
            form.Controls.Add(Ui.Label("Yongco database • Authorized access only",9,false,Ui.Muted),0,9);
            root.Controls.Add(brand,0,0); root.Controls.Add(form,1,0); Controls.Add(root);
            AcceptButton=signIn; Shown+=(s,e)=>username.Focus();
        }
        private void SignIn(object sender,EventArgs e)
        {
            status.Text="";
            if (username.Text.Trim().Length==0 || password.Text.Length==0) { status.Text="Enter your username and password."; return; }
            signIn.Enabled=false; UseWaitCursor=true;
            try
            {
                var session=new AuthService().Login(username.Text,password.Text);
                password.Clear();
                if (session==null) { status.Text="Invalid username or password, or account inactive."; password.Focus(); return; }
                UseWaitCursor=false;
                Hide();
                try { using (var dashboard=new MainForm(session)) dashboard.ShowDialog(); }
                finally { Show(); username.Focus(); }
            }
            catch (Exception ex) { password.Clear(); Ui.Log(ex); status.Text="Unable to sign in. Check the SQL Server connection and try again."; }
            finally { UseWaitCursor=false; signIn.Enabled=true; }
        }
    }
}
