using System;
using System.Windows.Forms;

namespace Buoi02_Bai_1
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmChuongTrinhDonGian());
        }
    }
}