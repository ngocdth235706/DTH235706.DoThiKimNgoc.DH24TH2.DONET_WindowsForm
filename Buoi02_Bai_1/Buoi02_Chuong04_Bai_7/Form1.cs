using System;
using System.Numerics;
using System.Windows.Forms;

namespace Buoi04_Bai_4_7
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text.Trim(), out int n) || n < 0)
            {
                MessageBox.Show("Nhập n (số nguyên không âm).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtN.Focus();
                return;
            }

            BigInteger fact = BigInteger.One;
            for (int i = 2; i <= n; i++) fact *= i;
            txtS.Text = fact.ToString();
        }
    }
}