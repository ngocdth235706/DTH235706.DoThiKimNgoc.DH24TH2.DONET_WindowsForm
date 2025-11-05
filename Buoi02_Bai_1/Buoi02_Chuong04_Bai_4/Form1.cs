using System;
using System.Windows.Forms;

namespace Buoi04_Bai_4_4
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text.Trim(), out int n) || n < 0)
            {
                MessageBox.Show("Nhập n (số nguyên >= 0).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtN.Focus();
                return;
            }

            long s = (long)(n + 1) * (n + 1); // (n+1)^2
            txtS.Text = s.ToString();
        }
    }
}