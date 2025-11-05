using System;
using System.Windows.Forms;

namespace Buoi02_Bai_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CenterButton();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Chao mung ban den voi mon hoc LAP TRINH .NET",
                "Thong bao",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void CenterButton()
        {
            // center button in client area and keep it centered on resize
            void DoCenter()
            {
                btnHienThi.Left = (ClientSize.Width - btnHienThi.Width) / 2;
                btnHienThi.Top = (ClientSize.Height - btnHienThi.Height) / 2;
            }

            DoCenter();
            this.Resize += (s, e) => DoCenter();
        }
    }
}
