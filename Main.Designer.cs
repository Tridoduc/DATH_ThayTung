namespace DATH_ThayTung
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnDiaDiem = new System.Windows.Forms.Button();
            this.btnSanBong = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnnv = new System.Windows.Forms.Button();
            this.btnkh = new System.Windows.Forms.Button();
            this.btnphieuthue = new System.Windows.Forms.Button();
            this.btndongia = new System.Windows.Forms.Button();
            this.btnhoadon = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDiaDiem
            // 
            this.btnDiaDiem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDiaDiem.Location = new System.Drawing.Point(106, 78);
            this.btnDiaDiem.Name = "btnDiaDiem";
            this.btnDiaDiem.Size = new System.Drawing.Size(160, 48);
            this.btnDiaDiem.TabIndex = 0;
            this.btnDiaDiem.Text = "Địa điểm";
            this.btnDiaDiem.UseVisualStyleBackColor = true;
            this.btnDiaDiem.Click += new System.EventHandler(this.btnDiaDiem_Click);
            // 
            // btnSanBong
            // 
            this.btnSanBong.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSanBong.Location = new System.Drawing.Point(355, 78);
            this.btnSanBong.Name = "btnSanBong";
            this.btnSanBong.Size = new System.Drawing.Size(160, 48);
            this.btnSanBong.TabIndex = 1;
            this.btnSanBong.Text = "Sân bóng";
            this.btnSanBong.UseVisualStyleBackColor = true;
            this.btnSanBong.Click += new System.EventHandler(this.btnSanBong_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(105, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(406, 45);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ứng dụng thuê sân bóng";
            // 
            // btnnv
            // 
            this.btnnv.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnnv.Location = new System.Drawing.Point(355, 161);
            this.btnnv.Name = "btnnv";
            this.btnnv.Size = new System.Drawing.Size(160, 48);
            this.btnnv.TabIndex = 4;
            this.btnnv.Text = "Nhân viên";
            this.btnnv.UseVisualStyleBackColor = true;
            this.btnnv.Click += new System.EventHandler(this.btnnv_Click);
            // 
            // btnkh
            // 
            this.btnkh.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnkh.Location = new System.Drawing.Point(106, 161);
            this.btnkh.Name = "btnkh";
            this.btnkh.Size = new System.Drawing.Size(160, 48);
            this.btnkh.TabIndex = 3;
            this.btnkh.Text = "Khách hàng";
            this.btnkh.UseVisualStyleBackColor = true;
            this.btnkh.Click += new System.EventHandler(this.btnkh_Click);
            // 
            // btnphieuthue
            // 
            this.btnphieuthue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnphieuthue.Location = new System.Drawing.Point(355, 239);
            this.btnphieuthue.Name = "btnphieuthue";
            this.btnphieuthue.Size = new System.Drawing.Size(160, 48);
            this.btnphieuthue.TabIndex = 6;
            this.btnphieuthue.Text = "Phiếu thuê";
            this.btnphieuthue.UseVisualStyleBackColor = true;
            this.btnphieuthue.Click += new System.EventHandler(this.btnphieuthue_Click);
            // 
            // btndongia
            // 
            this.btndongia.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndongia.Location = new System.Drawing.Point(106, 239);
            this.btndongia.Name = "btndongia";
            this.btndongia.Size = new System.Drawing.Size(160, 48);
            this.btndongia.TabIndex = 5;
            this.btndongia.Text = "Đơn giá";
            this.btndongia.UseVisualStyleBackColor = true;
            this.btndongia.Click += new System.EventHandler(this.btndongia_Click);
            // 
            // btnhoadon
            // 
            this.btnhoadon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhoadon.Location = new System.Drawing.Point(235, 310);
            this.btnhoadon.Name = "btnhoadon";
            this.btnhoadon.Size = new System.Drawing.Size(160, 48);
            this.btnhoadon.TabIndex = 7;
            this.btnhoadon.Text = "Hoá đơn";
            this.btnhoadon.UseVisualStyleBackColor = true;
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 400);
            this.Controls.Add(this.btnhoadon);
            this.Controls.Add(this.btnphieuthue);
            this.Controls.Add(this.btndongia);
            this.Controls.Add(this.btnnv);
            this.Controls.Add(this.btnkh);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSanBong);
            this.Controls.Add(this.btnDiaDiem);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ứng dụng thuê sân bóng";
            this.Load += new System.EventHandler(this.Main_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDiaDiem;
        private System.Windows.Forms.Button btnSanBong;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnnv;
        private System.Windows.Forms.Button btnkh;
        private System.Windows.Forms.Button btnphieuthue;
        private System.Windows.Forms.Button btndongia;
        private System.Windows.Forms.Button btnhoadon;
    }
}

