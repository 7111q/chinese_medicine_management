using System;
using System.Windows.Forms;
using ChineseMedicineManagement.WinForms.Auth;

namespace ChineseMedicineManagement.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var login = new LoginForm())
            {
                var dr = login.ShowDialog();
                if (dr == DialogResult.OK)
                {
                    // pass the logged-in role and display name to MainForm so UI can adapt
                    Application.Run(new MainForm(login.LoggedInRole, login.DisplayName));
                }
            }
        }
    }
}
