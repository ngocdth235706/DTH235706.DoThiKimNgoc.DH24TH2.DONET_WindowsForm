using System;
using System.Windows.Forms;

namespace Buoi02_Chuong03_Bai_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtX.Text.Trim(), out double x))
            {
                MessageBox.Show("Giá trị x không hợp lệ. Vui lòng nhập số thực.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtX.Focus();
                return;
            }

            double f;
            if (x >= 2)
            {
                f = -8 * Math.Pow(x, 3) - 12 * x - 1;
            }
            else if (x > 1 && x < 2)
            {
                f = x * x - 6 * x - 19;
            }
            else // x <= 1
            {
                f = 7 * x;
            }

            // Display integer without decimal when appropriate
            txtF.Text = (Math.Abs(f - Math.Round(f)) < 1e-12) ? Math.Round(f).ToString() : f.ToString("G");
        }
    }
}