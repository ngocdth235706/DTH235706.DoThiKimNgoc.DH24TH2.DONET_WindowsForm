using System;
using System.Windows.Forms;

namespace Buoi04_Bai_4_3
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text.Trim(), out int n) || n < 1)
            {
                MessageBox.Show("Nhập n (số nguyên dương).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtN.Focus();
                return;
            }

            double s = 0.0;
            for (int i = 1; i <= n; i++) s += 1.0 / i;
            txtS.Text = s.ToString("G6");
        }
    }
}