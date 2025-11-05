
using System;
using System.Windows.Forms;

namespace Buoi02_Bai_3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Compatible initialization for .NET 6/8 WinForms projects
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}