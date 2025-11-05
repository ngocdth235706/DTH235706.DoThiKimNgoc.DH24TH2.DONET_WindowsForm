namespace Buoi02_Chuong03_Bai_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblThang;
        private System.Windows.Forms.TextBox txtThang;
        private System.Windows.Forms.Button btnThongBao;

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
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblThang = new System.Windows.Forms.Label();
            this.txtThang = new System.Windows.Forms.TextBox();
            this.btnThongBao = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Text = "MUA TRONG NAM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(360, 36);
            this.lblTitle.TabIndex = 0;
            // 
            // lblThang
            // 
            this.lblThang.AutoSize = true;
            this.lblThang.Location = new System.Drawing.Point(48, 72);
            this.lblThang.Name = "lblThang";
            this.lblThang.Size = new System.Drawing.Size(44, 15);
            this.lblThang.TabIndex = 1;
            this.lblThang.Text = "Thang:";
            // 
            // txtThang
            // 
            this.txtThang.Location = new System.Drawing.Point(112, 68);
            this.txtThang.Name = "txtThang";
            this.txtThang.Size = new System.Drawing.Size(120, 23);
            this.txtThang.TabIndex = 2;
            this.txtThang.Text = "2";
            // 
            // btnThongBao
            // 
            this.btnThongBao.Location = new System.Drawing.Point(136, 116);
            this.btnThongBao.Name = "btnThongBao";
            this.btnThongBao.Size = new System.Drawing.Size(112, 40);
            this.btnThongBao.TabIndex = 3;
            this.btnThongBao.Text = "Thong Bao";
            this.btnThongBao.UseVisualStyleBackColor = true;
            this.btnThongBao.Click += new System.EventHandler(this.btnThongBao_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(408, 180);
            this.Controls.Add(this.btnThongBao);
            this.Controls.Add(this.txtThang);
            this.Controls.Add(this.lblThang);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Bai 3.2";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}