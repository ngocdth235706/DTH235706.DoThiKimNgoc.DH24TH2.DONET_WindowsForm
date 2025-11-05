using System;
using System.Windows.Forms;

namespace Buoi02_Chuong03_Bai_3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // .NET 6/8 WinForms initialization
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1());
        }
    }
}