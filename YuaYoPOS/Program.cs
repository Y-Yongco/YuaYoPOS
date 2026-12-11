using System;
using System.Windows.Forms;
using YuaYoPOS.Forms;

namespace YuaYoPOS
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException+=(s,e)=>{ Ui.Log(e.Exception); MessageBox.Show("An unexpected error occurred. Please restart if necessary.","YuaYoPOS",MessageBoxButtons.OK,MessageBoxIcon.Error); };
            Application.Run(new LoginForm());
        }
    }
}
