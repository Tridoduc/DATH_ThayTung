namespace DATH_ThayTung.DonGia
{
    partial class FormDongia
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
            this.lblMa = new System.Windows.Forms.Label();
            this.lblLoai = new System.Windows.Forms.Label();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblDiaDiem = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.cbLoai5 = new System.Windows.Forms.CheckBox();
            this.cbLoai7 = new System.Windows.Forms.CheckBox();
            this.cbLoai11 = new System.Windows.Forms.CheckBox();
            this.cbHoatDong = new System.Windows.Forms.CheckBox();
            this.cbTrong = new System.Windows.Forms.CheckBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dptngayapdung = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvdongia = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdongia)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMa.Location = new System.Drawing.Point(38, 35);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(34, 23);
            this.lblMa.TabIndex = 19;
            this.lblMa.Text = "Mã";
            // 
            // lblLoai
            // 
            this.lblLoai.AutoSize = true;
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLoai.Location = new System.Drawing.Point(38, 79);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(72, 23);
            this.lblLoai.TabIndex = 21;
            this.lblLoai.Text = "Loại sân";
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGia.Location = new System.Drawing.Point(38, 221);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(35, 23);
            this.lblGia.TabIndex = 22;
            this.lblGia.Text = "Giá";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTrangThai.Location = new System.Drawing.Point(38, 267);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(87, 23);
            this.lblTrangThai.TabIndex = 23;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblDiaDiem
            // 
            this.lblDiaDiem.AutoSize = true;
            this.lblDiaDiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiaDiem.Location = new System.Drawing.Point(38, 121);
            this.lblDiaDiem.Name = "lblDiaDiem";
            this.lblDiaDiem.Size = new System.Drawing.Size(89, 23);
            this.lblDiaDiem.TabIndex = 24;
            this.lblDiaDiem.Text = "Khung giờ";
            // 
            // txtMa
            // 
            this.txtMa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMa.Location = new System.Drawing.Point(169, 29);
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(285, 30);
            this.txtMa.TabIndex = 25;
            // 
            // txtGia
            // 
            this.txtGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGia.Location = new System.Drawing.Point(169, 215);
            this.txtGia.Name = "txtGia";
            this.txtGia.Size = new System.Drawing.Size(285, 30);
            this.txtGia.TabIndex = 27;
            // 
            // cbLoai5
            // 
            this.cbLoai5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbLoai5.Location = new System.Drawing.Point(169, 77);
            this.cbLoai5.Name = "cbLoai5";
            this.cbLoai5.Size = new System.Drawing.Size(82, 24);
            this.cbLoai5.TabIndex = 28;
            this.cbLoai5.Text = "5";
            this.cbLoai5.CheckedChanged += new System.EventHandler(this.cbLoai5_CheckedChanged);
            // 
            // cbLoai7
            // 
            this.cbLoai7.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbLoai7.Location = new System.Drawing.Point(269, 77);
            this.cbLoai7.Name = "cbLoai7";
            this.cbLoai7.Size = new System.Drawing.Size(75, 24);
            this.cbLoai7.TabIndex = 29;
            this.cbLoai7.Text = "7";
            this.cbLoai7.CheckedChanged += new System.EventHandler(this.cbLoai7_CheckedChanged);
            // 
            // cbLoai11
            // 
            this.cbLoai11.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbLoai11.Location = new System.Drawing.Point(369, 77);
            this.cbLoai11.Name = "cbLoai11";
            this.cbLoai11.Size = new System.Drawing.Size(104, 24);
            this.cbLoai11.TabIndex = 30;
            this.cbLoai11.Text = "11";
            this.cbLoai11.CheckedChanged += new System.EventHandler(this.cbLoai11_CheckedChanged);
            // 
            // cbHoatDong
            // 
            this.cbHoatDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbHoatDong.Location = new System.Drawing.Point(169, 267);
            this.cbHoatDong.Name = "cbHoatDong";
            this.cbHoatDong.Size = new System.Drawing.Size(133, 36);
            this.cbHoatDong.TabIndex = 31;
            this.cbHoatDong.Text = "Hoạt động";
            this.cbHoatDong.CheckedChanged += new System.EventHandler(this.cbHoatDong_CheckedChanged);
            // 
            // cbTrong
            // 
            this.cbTrong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbTrong.Location = new System.Drawing.Point(308, 267);
            this.cbTrong.Name = "cbTrong";
            this.cbTrong.Size = new System.Drawing.Size(104, 36);
            this.cbTrong.TabIndex = 32;
            this.cbTrong.Text = "Trống";
            this.cbTrong.CheckedChanged += new System.EventHandler(this.cbTrong_CheckedChanged);
            // 
            // btnThem
            // 
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnThem.Location = new System.Drawing.Point(489, 35);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(114, 47);
            this.btnThem.TabIndex = 34;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnXoa.Location = new System.Drawing.Point(489, 95);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(114, 47);
            this.btnXoa.TabIndex = 35;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSua.Location = new System.Drawing.Point(489, 155);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(114, 47);
            this.btnSua.TabIndex = 36;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLuu.Location = new System.Drawing.Point(489, 215);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(114, 47);
            this.btnLuu.TabIndex = 37;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(169, 121);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(285, 30);
            this.dateTimePicker1.TabIndex = 38;
            // 
            // dptngayapdung
            // 
            this.dptngayapdung.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dptngayapdung.Location = new System.Drawing.Point(169, 172);
            this.dptngayapdung.Name = "dptngayapdung";
            this.dptngayapdung.Size = new System.Drawing.Size(285, 30);
            this.dptngayapdung.TabIndex = 40;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label1.Location = new System.Drawing.Point(38, 172);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 23);
            this.label1.TabIndex = 39;
            this.label1.Text = "Ngày áp dụng";
            // 
            // dgvdongia
            // 
            this.dgvdongia.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvdongia.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            this.dgvdongia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvdongia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6});
            this.dgvdongia.Location = new System.Drawing.Point(42, 343);
            this.dgvdongia.Name = "dgvdongia";
            this.dgvdongia.RowHeadersWidth = 51;
            this.dgvdongia.RowTemplate.Height = 24;
            this.dgvdongia.Size = new System.Drawing.Size(849, 197);
            this.dgvdongia.TabIndex = 41;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "madongia";
            this.Column1.HeaderText = "Mã";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "loaisan";
            this.Column2.HeaderText = "Loại";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "khunggio";
            this.Column3.HeaderText = "Khung giờ";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "ngayapdung";
            this.Column4.HeaderText = "Ngày áp dụng";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "giathue";
            this.Column5.HeaderText = "Giá";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.DataPropertyName = "trangthai";
            this.Column6.HeaderText = "Trạng thái";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(626, 44);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(285, 30);
            this.txtTimKiem.TabIndex = 42;
            // 
            // btnTim
            // 
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTim.Location = new System.Drawing.Point(797, 80);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(114, 40);
            this.btnTim.TabIndex = 43;
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // FormDongia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(937, 545);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.dgvdongia);
            this.Controls.Add(this.dptngayapdung);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.lblLoai);
            this.Controls.Add(this.lblGia);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.lblDiaDiem);
            this.Controls.Add(this.txtMa);
            this.Controls.Add(this.txtGia);
            this.Controls.Add(this.cbLoai5);
            this.Controls.Add(this.cbLoai7);
            this.Controls.Add(this.cbLoai11);
            this.Controls.Add(this.cbHoatDong);
            this.Controls.Add(this.cbTrong);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnLuu);
            this.Name = "FormDongia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDongia";
            this.Load += new System.EventHandler(this.FormDongia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvdongia)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblDiaDiem;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.CheckBox cbLoai5;
        private System.Windows.Forms.CheckBox cbLoai7;
        private System.Windows.Forms.CheckBox cbLoai11;
        private System.Windows.Forms.CheckBox cbHoatDong;
        private System.Windows.Forms.CheckBox cbTrong;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dptngayapdung;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvdongia;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
    }
}