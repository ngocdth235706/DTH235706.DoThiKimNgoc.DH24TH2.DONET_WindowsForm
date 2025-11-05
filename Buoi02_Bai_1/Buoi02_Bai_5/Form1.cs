using System;
using System.Windows.Forms;

namespace Buoi02_Bai_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtA.Text.Trim(), out int a))
            {
                MessageBox.Show("Giá trị a không hợp lệ. Vui lòng nhập số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtA.Focus();
                return;
            }

            if (!int.TryParse(txtB.Text.Trim(), out int b))
            {
                MessageBox.Show("Giá trị b không hợp lệ. Vui lòng nhập số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtB.Focus();
                return;
            }

            int tong = a + b;
            // Hiển thị đúng như ảnh: chỉ hiện kết quả (ví dụ "10")
            MessageBox.Show(tong.ToString(), "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.None);
        }
    }
}