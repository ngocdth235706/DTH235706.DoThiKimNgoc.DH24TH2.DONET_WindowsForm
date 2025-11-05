namespace Buoi02_Bai_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Button btnHienThi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            btnHienThi = new Button();
            SuspendLayout();
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(40, 40);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(70, 25);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Ho ten:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(110, 36);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(260, 31);
            txtHoTen.TabIndex = 1;
            txtHoTen.Text = "Nguyen Van A";
            // 
            // btnHienThi
            // 
            btnHienThi.Location = new Point(140, 110);
            btnHienThi.Name = "btnHienThi";
            btnHienThi.Size = new Size(160, 48);
            btnHienThi.TabIndex = 2;
            btnHienThi.Text = "Hien Thi";
            btnHienThi.UseVisualStyleBackColor = true;
            btnHienThi.Click += btnHienThi_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 200);
            Controls.Add(btnHienThi);
            Controls.Add(txtHoTen);
            Controls.Add(lblHoTen);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Bai 2.4";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}