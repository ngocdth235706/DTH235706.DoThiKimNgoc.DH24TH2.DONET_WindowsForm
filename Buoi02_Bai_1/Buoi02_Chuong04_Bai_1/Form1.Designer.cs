namespace Buoi04_Bai_4_1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.TextBox txtN;
        private System.Windows.Forms.Label lblS;
        private System.Windows.Forms.TextBox txtS;
        private System.Windows.Forms.Button btnTinh;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblN = new System.Windows.Forms.Label();
            this.txtN = new System.Windows.Forms.TextBox();
            this.lblS = new System.Windows.Forms.Label();
            this.txtS = new System.Windows.Forms.TextBox();
            this.btnTinh = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblN
            // 
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(24, 24);
            this.lblN.Name = "lblN";
            this.lblN.Size = new System.Drawing.Size(18, 15);
            this.lblN.Text = "n:";
            // 
            // txtN
            // 
            this.txtN.Location = new System.Drawing.Point(72, 20);
            this.txtN.Name = "txtN";
            this.txtN.Size = new System.Drawing.Size(120, 23);
            this.txtN.Text = "5";
            // 
            // lblS
            // 
            this.lblS.AutoSize = true;
            this.lblS.Location = new System.Drawing.Point(24, 60);
            this.lblS.Name = "lblS";
            this.lblS.Size = new System.Drawing.Size(20, 15);
            this.lblS.Text = "S:";
            // 
            // txtS
            // 
            this.txtS.Location = new System.Drawing.Point(72, 56);
            this.txtS.Name = "txtS";
            this.txtS.ReadOnly = true;
            this.txtS.Size = new System.Drawing.Size(200, 23);
            // 
            // btnTinh
            // 
            this.btnTinh.Location = new System.Drawing.Point(72, 96);
            this.btnTinh.Name = "btnTinh";
            this.btnTinh.Size = new System.Drawing.Size(120, 36);
            this.btnTinh.Text = "Tính";
            this.btnTinh.UseVisualStyleBackColor = true;
            this.btnTinh.Click += new System.EventHandler(this.btnTinh_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(300, 150);
            this.Controls.Add(this.btnTinh);
            this.Controls.Add(this.txtS);
            this.Controls.Add(this.lblS);
            this.Controls.Add(this.txtN);
            this.Controls.Add(this.lblN);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Bài 4.1";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}