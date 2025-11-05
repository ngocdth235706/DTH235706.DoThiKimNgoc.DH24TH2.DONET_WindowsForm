using System;
using System.Windows.Forms;

namespace Buoi02_Bai_9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryGetInputs(out double a, out double b)
        {
            a = 0; b = 0;
            if (!double.TryParse(txtA.Text.Trim(), out a))
            {
                MessageBox.Show("Giá trị a không hợp lệ. Vui lòng nhập số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtA.Focus();
                return false;
            }

            if (!double.TryParse(txtB.Text.Trim(), out b))
            {
                MessageBox.Show("Giá trị b không hợp lệ. Vui lòng nhập số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtB.Focus();
                return false;
            }

            return true;
        }

        private string FormatResult(double value)
        {
            // Show integer without decimals when possible
            if (Math.Abs(value - Math.Round(value)) < 1e-12)
                return ((long)Math.Round(value)).ToString();
            return value.ToString("0.####");
        }

        private void btnChuVi_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double chuVi = 2 * (a + b);
            txtKetQua.Text = FormatResult(chuVi);
        }

        private void btnDienTich_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double dienTich = a * b;
            txtKetQua.Text = FormatResult(dienTich);
        }

        private void btnDuongCheo_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double duongCheo = Math.Sqrt(a * a + b * b);
            txtKetQua.Text = FormatResult(duongCheo);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}