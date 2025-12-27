using DATH_ThayTung.DiaDiem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DATH_ThayTung.NhanVien
{
    public partial class FormNhanVien : Form
    {
        private XuLyNhanVien xuly;
        public FormNhanVien()
        {
            InitializeComponent();
            xuly = new XuLyNhanVien();
        }
        private void HienThidsNhanvien(DataGridView dgv, List<CNhanVien> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            dgvNhanvien.AutoGenerateColumns = false;
            List<CNhanVien> dsNhanVien = xuly.getDSnhanvien();
            HienThidsNhanvien(dgvNhanvien, dsNhanVien);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            CNhanVien nv = new CNhanVien();
            nv.manhanvien = txtManhanvien.Text;
            nv.hoten = txtTen.Text;
            if(ckbNam.Checked)
                nv.gioitinh = "Nam";
            else if (ckbNu.Checked)
                nv.gioitinh = "Nữ";
            nv.ngaysinh = dtpNgaysinh.Value;
            nv.sodt = txtSodienthoai.Text;
            nv.email = txtEmail.Text;
            nv.diachi = txtDiachi.Text;
            nv.chucvu = txtChucvu.Text;
            if(ckbHoatDong.Checked)
                nv.trangthai = "Hoạt động";
            else if (ckbTrong.Checked)
                nv.trangthai = "Trống";
            xuly.them(nv);
            HienThidsNhanvien(dgvNhanvien, xuly.getDSnhanvien());
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            xuly.xoa(txtManhanvien.Text.Trim());
            HienThidsNhanvien(dgvNhanvien, xuly.getDSnhanvien());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CNhanVien nv = new CNhanVien();
            nv.manhanvien = txtManhanvien.Text;
            nv.hoten = txtTen.Text;
            if (ckbNam.Checked)
                nv.gioitinh = "Nam";
            else if (ckbNu.Checked)
                nv.gioitinh = "Nữ";
            nv.ngaysinh = dtpNgaysinh.Value;
            nv.sodt = txtSodienthoai.Text;
            nv.email = txtEmail.Text;
            nv.diachi = txtDiachi.Text;
            nv.chucvu = txtChucvu.Text;
            if (ckbHoatDong.Checked)
                nv.trangthai = "Hoạt động";
            else if (ckbTrong.Checked)
                nv.trangthai = "Trống";
            xuly.sua(nv);
            HienThidsNhanvien(dgvNhanvien, xuly.getDSnhanvien());
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.Trim();
            CNhanVien d = xuly.tim(key);

            if (d != null)
                MessageBox.Show($"Tìm thấy: {d.hoten}");
            else
                MessageBox.Show("Không tìm thấy!");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fileName = "Data.dat";

            if (CTruyCapDuLieu.ghiFile(fileName))
                MessageBox.Show("Lưu dữ liệu thành công!");
            else
                MessageBox.Show("Lưu dữ liệu thất bại!");
        }

    }
}
