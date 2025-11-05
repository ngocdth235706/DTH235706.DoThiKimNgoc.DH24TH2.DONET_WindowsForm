using System;
using System.Windows.Forms;

namespace Buoi02_Chuong03_Bai_1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Manual initialization compatible with .NET 6/8 WinForms
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1());
        }
    }
}