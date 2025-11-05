using System;
using System.Windows.Forms;

namespace Buoi02_Chuong03_Bai_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private static string FormatNumber(double v)
        {
            // Show integer without decimal when possible
            if (Math.Abs(v - Math.Round(v)) < 1e-12) return Math.Round(v).ToString();
            return v.ToString("G");
        }

        private void btnGiai_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtA.Text.Trim(), out double a))
            {
                MessageBox.Show("Giá trị a không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtA.Focus();
                return;
            }

            if (!double.TryParse(txtB.Text.Trim(), out double b))
            {
                MessageBox.Show("Giá trị b không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtB.Focus();
                return;
            }

            if (!double.TryParse(txtC.Text.Trim(), out double c))
            {
                MessageBox.Show("Giá trị c không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtC.Focus();
                return;
            }

            string result;

            // If a == 0 -> linear or inconsistent
            if (Math.Abs(a) < 1e-12)
            {
                if (Math.Abs(b) < 1e-12)
                {
                    result = Math.Abs(c) < 1e-12 ? "PT vo so nghiem" : "PT vo nghiem";
                }
                else
                {
                    double x = -c / b;
                    result = "PT bac 1: x=" + FormatNumber(x);
                }
            }
            else
            {
                double delta = b * b - 4 * a * c;
                if (delta < 0)
                {
                    result = "PT vo nghiem";
                }
                else if (Math.Abs(delta) < 1e-12)
                {
                    double x = -b / (2 * a);
                    result = "PT co 1 nghiem kep: x=" + FormatNumber(x);
                }
                else
                {
                    double sqrt = Math.Sqrt(delta);
                    double x1 = (-b + sqrt) / (2 * a);
                    double x2 = (-b - sqrt) / (2 * a);
                    result = $"PT co 2 nghiem: x1={FormatNumber(x1)}; x2={FormatNumber(x2)}";
                }
            }

            txtKetQua.Text = result;
        }
    }
}