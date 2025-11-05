using System;
using System.Windows.Forms;

namespace Buoi02_Chuong03_Bai_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThongBao_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtThang.Text.Trim(), out int thang) || thang < 1 || thang > 12)
            {
                MessageBox.Show("Giá trị tháng không hợp lệ. Vui lòng nhập số nguyên 1..12.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtThang.Focus();
                return;
            }

            // Mapping seasons so that month 2 -> "Mua xuan" (matches sample)
            // Spring: 2-4, Summer: 5-7, Autumn: 8-10, Winter: 11-12 & 1
            string mua;
            if (thang >= 2 && thang <= 4)
                mua = "Mua xuan";
            else if (thang >= 5 && thang <= 7)
                mua = "Mua he";
            else if (thang >= 8 && thang <= 10)
                mua = "Mua thu";
            else // 11,12,1
                mua = "Mua dong";

            MessageBox.Show(mua, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}