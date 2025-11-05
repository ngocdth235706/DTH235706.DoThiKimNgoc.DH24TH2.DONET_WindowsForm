using System;
using System.Windows.Forms;

namespace Buoi02_Chuong03_Bai_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private static bool IsLeapYear(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtNgay.Text.Trim(), out int day))
            {
                MessageBox.Show("Giá trị ngày không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNgay.Focus();
                return;
            }

            if (!int.TryParse(txtThang.Text.Trim(), out int month))
            {
                MessageBox.Show("Giá trị tháng không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtThang.Focus();
                return;
            }

            if (!int.TryParse(txtNam.Text.Trim(), out int year))
            {
                MessageBox.Show("Giá trị năm không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNam.Focus();
                return;
            }

            if (month < 1 || month > 12 || year < 1)
            {
                MessageBox.Show("Ngay KHONG hop le!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int daysInMonth;
            switch (month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    daysInMonth = 31;
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    daysInMonth = 30;
                    break;
                case 2:
                    daysInMonth = IsLeapYear(year) ? 29 : 28;
                    break;
                default:
                    daysInMonth = 0;
                    break;
            }

            if (day >= 1 && day <= daysInMonth)
                MessageBox.Show("Ngay hop le!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Ngay KHONG hop le!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}