using System;
using System.Windows.Forms;

namespace Buoi04_Bai_4_2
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

            long s = (long)n * (n + 1) * (2L * n + 1) / 6;
            txtS.Text = s.ToString();
        }
    }
}