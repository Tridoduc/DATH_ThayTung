using DATH_ThayTung.DiaDiem;
using System.Drawing;
using System.Windows.Forms;

namespace DATH_ThayTung.SanBong
{
    partial class FormSanBong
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

        private void InitializeComponent()
        {
            this.lblMa = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblLoai = new System.Windows.Forms.Label();
            this.lblGia = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblDiaDiem = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.cbLoai5 = new System.Windows.Forms.CheckBox();
            this.cbLoai7 = new System.Windows.Forms.CheckBox();
            this.cbLoai11 = new System.Windows.Forms.CheckBox();
            this.cbHoatDong = new System.Windows.Forms.CheckBox();
            this.cbTrong = new System.Windows.Forms.CheckBox();
            this.cbDiaDiem = new System.Windows.Forms.ComboBox();
            this.dgvSanBong = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanBong)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMa.Location = new System.Drawing.Point(29, 27);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(34, 23);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã";
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTen.Location = new System.Drawing.Point(29, 73);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(36, 23);
            this.lblTen.TabIndex = 1;
            this.lblTen.Text = "Tên";
            // 
            // lblLoai
            // 
            this.lblLoai.AutoSize = true;
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLoai.Location = new System.Drawing.Point(29, 120);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(72, 23);
            this.lblLoai.TabIndex = 2;
            this.lblLoai.Text = "Loại sân";
            // 
            // lblGia
            // 
            this.lblGia.AutoSize = true;
            this.lblGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGia.Location = new System.Drawing.Point(29, 167);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(35, 23);
            this.lblGia.TabIndex = 3;
            this.lblGia.Text = "Giá";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTrangThai.Location = new System.Drawing.Point(29, 213);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(87, 23);
            this.lblTrangThai.TabIndex = 4;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // lblDiaDiem
            // 
            this.lblDiaDiem.AutoSize = true;
            this.lblDiaDiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiaDiem.Location = new System.Drawing.Point(29, 260);
            this.lblDiaDiem.Name = "lblDiaDiem";
            this.lblDiaDiem.Size = new System.Drawing.Size(78, 23);
            this.lblDiaDiem.TabIndex = 5;
            this.lblDiaDiem.Text = "Địa điểm";
            // 
            // txtMa
            // 
            this.txtMa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMa.Location = new System.Drawing.Point(160, 21);
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(285, 30);
            this.txtMa.TabIndex = 6;
            // 
            // txtTen
            // 
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTen.Location = new System.Drawing.Point(160, 68);
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(285, 30);
            this.txtTen.TabIndex = 7;
            // 
            // txtGia
            // 
            this.txtGia.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGia.Location = new System.Drawing.Point(160, 161);
            this.txtGia.Name = "txtGia";
            this.txtGia.Size = new System.Drawing.Size(285, 30);
            this.txtGia.TabIndex = 8;
            // 
            // cbLoai5
            // 
            this.cbLoai5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbLoai5.Location = new System.Drawing.Point(160, 118);
            this.cbLoai5.Name = "cbLoai5";
            this.cbLoai5.Size = new System.Drawing.Size(82, 24);
            this.cbLoai5.TabIndex = 9;
            this.cbLoai5.Text = "5";
            // 
            // cbLoai7
            // 
            this.cbLoai7.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbLoai7.Location = new System.Drawing.Point(260, 118);
            this.cbLoai7.Name = "cbLoai7";
            this.cbLoai7.Size = new System.Drawing.Size(75, 24);
            this.cbLoai7.TabIndex = 10;
            this.cbLoai7.Text = "7";
            // 
            // cbLoai11
            // 
            this.cbLoai11.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbLoai11.Location = new System.Drawing.Point(360, 118);
            this.cbLoai11.Name = "cbLoai11";
            this.cbLoai11.Size = new System.Drawing.Size(104, 24);
            this.cbLoai11.TabIndex = 11;
            this.cbLoai11.Text = "11";
            // 
            // cbHoatDong
            // 
            this.cbHoatDong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbHoatDong.Location = new System.Drawing.Point(160, 213);
            this.cbHoatDong.Name = "cbHoatDong";
            this.cbHoatDong.Size = new System.Drawing.Size(122, 36);
            this.cbHoatDong.TabIndex = 12;
            this.cbHoatDong.Text = "Hoạt động";
            // 
            // cbTrong
            // 
            this.cbTrong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbTrong.Location = new System.Drawing.Point(288, 213);
            this.cbTrong.Name = "cbTrong";
            this.cbTrong.Size = new System.Drawing.Size(104, 36);
            this.cbTrong.TabIndex = 13;
            this.cbTrong.Text = "Trống";
            // 
            // cbDiaDiem
            // 
            this.cbDiaDiem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDiaDiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbDiaDiem.Location = new System.Drawing.Point(160, 255);
            this.cbDiaDiem.Name = "cbDiaDiem";
            this.cbDiaDiem.Size = new System.Drawing.Size(285, 31);
            this.cbDiaDiem.TabIndex = 14;
            // 
            // dgvSanBong
            // 
            this.dgvSanBong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanBong.ColumnHeadersHeight = 29;
            this.dgvSanBong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colTen,
            this.colLoai,
            this.colGia,
            this.colTrangThai,
            this.colDiaDiem});
            this.dgvSanBong.Location = new System.Drawing.Point(29, 360);
            this.dgvSanBong.Name = "dgvSanBong";
            this.dgvSanBong.RowHeadersWidth = 51;
            this.dgvSanBong.Size = new System.Drawing.Size(869, 400);
            this.dgvSanBong.TabIndex = 21;
            // 
            // btnThem
            // 
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnThem.Location = new System.Drawing.Point(480, 27);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(114, 47);
            this.btnThem.TabIndex = 15;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnXoa.Location = new System.Drawing.Point(480, 87);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(114, 47);
            this.btnXoa.TabIndex = 16;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSua.Location = new System.Drawing.Point(480, 147);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(114, 47);
            this.btnSua.TabIndex = 17;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLuu.Location = new System.Drawing.Point(480, 207);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(114, 47);
            this.btnLuu.TabIndex = 18;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new System.Drawing.Point(613, 27);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(285, 30);
            this.txtTimKiem.TabIndex = 19;
            // 
            // btnTim
            // 
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTim.Location = new System.Drawing.Point(784, 63);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(114, 40);
            this.btnTim.TabIndex = 20;
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // colMa
            // 
            this.colMa.DataPropertyName = "masanbong";
            this.colMa.HeaderText = "Mã";
            this.colMa.MinimumWidth = 6;
            this.colMa.Name = "colMa";
            // 
            // colTen
            // 
            this.colTen.DataPropertyName = "tensan";
            this.colTen.HeaderText = "Tên";
            this.colTen.MinimumWidth = 6;
            this.colTen.Name = "colTen";
            // 
            // colLoai
            // 
            this.colLoai.DataPropertyName = "loaisan";
            this.colLoai.HeaderText = "Loại";
            this.colLoai.MinimumWidth = 6;
            this.colLoai.Name = "colLoai";
            // 
            // colGia
            // 
            this.colGia.DataPropertyName = "giatheogio";
            this.colGia.HeaderText = "Giá";
            this.colGia.MinimumWidth = 6;
            this.colGia.Name = "colGia";
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "trangthai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            // 
            // colDiaDiem
            // 
            this.colDiaDiem.DataPropertyName = "TenDiaDiem";
            this.colDiaDiem.HeaderText = "Địa điểm";
            this.colDiaDiem.MinimumWidth = 6;
            this.colDiaDiem.Name = "colDiaDiem";
            // 
            // FormSanBong
            // 
            this.ClientSize = new System.Drawing.Size(937, 800);
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.lblLoai);
            this.Controls.Add(this.lblGia);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.lblDiaDiem);
            this.Controls.Add(this.txtMa);
            this.Controls.Add(this.txtTen);
            this.Controls.Add(this.txtGia);
            this.Controls.Add(this.cbLoai5);
            this.Controls.Add(this.cbLoai7);
            this.Controls.Add(this.cbLoai11);
            this.Controls.Add(this.cbHoatDong);
            this.Controls.Add(this.cbTrong);
            this.Controls.Add(this.cbDiaDiem);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.dgvSanBong);
            this.Name = "FormSanBong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Sân bóng";
            this.Load += new System.EventHandler(this.FormSanBong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanBong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Label lblMa, lblTen, lblLoai, lblGia, lblTrangThai, lblDiaDiem;
        private TextBox txtMa, txtTen, txtGia, txtTimKiem;
        private CheckBox cbLoai5, cbLoai7, cbLoai11;
        private CheckBox cbHoatDong, cbTrong;
        private ComboBox cbDiaDiem;

        private Button btnThem, btnXoa, btnSua, btnLuu, btnTim;

        private DataGridView dgvSanBong;
        private DataGridViewTextBoxColumn colMa;
        private DataGridViewTextBoxColumn colTen;
        private DataGridViewTextBoxColumn colLoai;
        private DataGridViewTextBoxColumn colGia;
        private DataGridViewTextBoxColumn colTrangThai;
        private DataGridViewTextBoxColumn colDiaDiem;
    }
}