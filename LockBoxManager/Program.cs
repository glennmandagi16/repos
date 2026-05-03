using System;
using System.Windows.Forms;
using LockBoxManager.Forms;

namespace LockBoxManager
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            LoginForm loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm(loginForm.MasterPassword, loginForm.Data));
            }
        }
    }
}
