using System;
using System.Windows.Forms;

namespace Buoi02_Bai_10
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

        private string FormatNumber(double v)
        {
            if (Math.Abs(v - Math.Round(v)) < 1e-12)
                return ((long)Math.Round(v)).ToString();
            return v.ToString("0.####");
        }

        private void btnChuVi_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double chuVi = 2 * (a + b);
            MessageBox.Show("Chu vi: " + FormatNumber(chuVi), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDienTich_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double dienTich = a * b;
            MessageBox.Show("Dien tich: " + FormatNumber(dienTich), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDuongCheo_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out double a, out double b)) return;
            double duongCheo = Math.Sqrt(a * a + b * b);
            MessageBox.Show("Duong cheo: " + FormatNumber(duongCheo), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}