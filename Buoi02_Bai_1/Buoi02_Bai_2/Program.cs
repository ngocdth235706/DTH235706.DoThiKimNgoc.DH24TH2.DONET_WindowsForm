using System;
using System.Windows.Forms;

namespace Buoi02_Bai_2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // .NET 6+ WinForms app initialization
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}