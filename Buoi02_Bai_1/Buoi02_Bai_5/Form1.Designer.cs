namespace Buoi02_Bai_5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Button btnTong;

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
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.btnTong = new System.Windows.Forms.Button();
            this.groupBoxInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Text = "PHEP TOAN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(40, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 36);
            this.lblTitle.TabIndex = 0;
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.lblA);
            this.groupBoxInfo.Controls.Add(this.lblB);
            this.groupBoxInfo.Controls.Add(this.txtA);
            this.groupBoxInfo.Controls.Add(this.txtB);
            this.groupBoxInfo.Location = new System.Drawing.Point(40, 64);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(280, 120);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Thong tin";
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(24, 30);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(18, 15);
            this.lblA.TabIndex = 0;
            this.lblA.Text = "a:";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(24, 70);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(17, 15);
            this.lblB.TabIndex = 1;
            this.lblB.Text = "b:";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(64, 26);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(192, 23);
            this.txtA.TabIndex = 2;
            this.txtA.Text = "6";
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(64, 66);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(192, 23);
            this.txtB.TabIndex = 3;
            this.txtB.Text = "4";
            // 
            // btnTong
            // 
            this.btnTong.Location = new System.Drawing.Point(120, 200);
            this.btnTong.Name = "btnTong";
            this.btnTong.Size = new System.Drawing.Size(100, 44);
            this.btnTong.TabIndex = 4;
            this.btnTong.Text = "Tong";
            this.btnTong.UseVisualStyleBackColor = true;
            this.btnTong.Click += new System.EventHandler(this.btnTong_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 280);
            this.Controls.Add(this.btnTong);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Bai 2.5";
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}