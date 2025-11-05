using System;
using System.Windows.Forms;

namespace Buoi02_Bai_7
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

            txtKetQua.Text = (a + b).ToString();
        }
    }
}