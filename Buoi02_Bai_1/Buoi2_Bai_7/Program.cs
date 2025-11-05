using System;
using System.Windows.Forms;

namespace Buoi02_Bai_7
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Manual initialization compatible with .NET 6/8 WinForms templates
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1());
        }
    }
}