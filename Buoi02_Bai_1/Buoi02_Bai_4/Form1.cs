using System;
using System.Windows.Forms;

namespace Buoi02_Bai_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            var hoTen = txtHoTen.Text.Trim();
            if (string.IsNullOrEmpty(hoTen))
                hoTen = "ban";
            MessageBox.Show($"Chao {hoTen}", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
