using System;
using System.Windows.Forms;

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
                    Application.Run(new MainForm());
                }
            }
        }
    }
}
