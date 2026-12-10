using System;
using System.Windows.Forms;

namespace Attractions
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ApplicationContext context = new ApplicationContext();

            Form1 loginForm = new Form1();
            loginForm.Show();

            Application.Run(context);
        }
    }
}