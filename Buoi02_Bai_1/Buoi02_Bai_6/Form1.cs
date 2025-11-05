using System;
using System.Windows.Forms;

namespace Buoi02_Bai_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryGetInputs(out int a, out int b)
        {
            a = 0; b = 0;
            if (!int.TryParse(txtA.Text.Trim(), out a))
            {
                MessageBox.Show("Giá trị a không hợp lệ. Vui lòng nhập số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtA.Focus();
                return false;
            }

            if (!int.TryParse(txtB.Text.Trim(), out b))
            {
                MessageBox.Show("Giá trị b không hợp lệ. Vui lòng nhập số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtB.Focus();
                return false;
            }

            return true;
        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out int a, out int b)) return;
            int result = a + b;
            MessageBox.Show(result.ToString(), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHieu_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out int a, out int b)) return;
            int result = a - b;
            MessageBox.Show(result.ToString(), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTich_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out int a, out int b)) return;
            int result = a * b;
            MessageBox.Show(result.ToString(), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThuong_Click(object sender, EventArgs e)
        {
            if (!TryGetInputs(out int a, out int b)) return;
            if (b == 0)
            {
                MessageBox.Show("Không thể chia cho 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtB.Focus();
                return;
            }

            double result = (double)a / b;
            MessageBox.Show(result.ToString("G"), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}