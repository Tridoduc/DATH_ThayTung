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

namespace DATH_ThayTung.KhachHang
{
    public partial class FormKhachHang : Form
    {
        private XuLyKhachHang xuly;
        public FormKhachHang()
        {
            InitializeComponent();
            xuly = new XuLyKhachHang();
        }
        private void hienThidsKhachhang(DataGridView dgv, List<CKhachHang> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            CKhachHang kh = new CKhachHang();
            kh.makhachhang = txtMa.Text;
            kh.tenkhachhang = txtTen.Text;
            if (chkNam.Checked)
            {
                kh.gioitinh = "Nam";
            }
            else
            {
                kh.gioitinh = "Nữ";
            }
            kh.ngaysinh = dtpNgaySinh.Value;
            kh.sodienthoai = txtSoDT.Text;
            kh.email = txtEmail.Text;
            if (chkHoatDong.Checked)
            {
                kh.trangthai = "Hoạt động";
            }
            else
            {
                kh.trangthai = "Trống";
            }
            kh.diachi = txtDiaChi.Text;
            xuly.them(kh);
            hienThidsKhachhang(dgvKhachHang, xuly.getDanhSachKhachHang());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            xuly.xoa(txtMa.Text.Trim());
            hienThidsKhachhang(dgvKhachHang, xuly.getDanhSachKhachHang());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CKhachHang kh = new CKhachHang();
            kh.makhachhang = txtMa.Text;
            kh.tenkhachhang = txtTen.Text;
            if (chkNam.Checked)
            {
                kh.gioitinh = "Nam";
            }
            else
            {
                kh.gioitinh = "Nữ";
            }
            kh.ngaysinh = dtpNgaySinh.Value;
            kh.sodienthoai = txtSoDT.Text;
            kh.email = txtEmail.Text;
            if (chkHoatDong.Checked)
            {
                kh.trangthai = "Hoạt động";
            }
            else
            {
                kh.trangthai = "Trống";
            }
            kh.diachi = txtDiaChi.Text;
            xuly.sua(kh);
            hienThidsKhachhang(dgvKhachHang, xuly.getDanhSachKhachHang());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string fileName = "Data.dat";

            if (CTruyCapDuLieu.ghiFile(fileName))
                MessageBox.Show("Lưu dữ liệu thành công!");
            else
                MessageBox.Show("Lưu dữ liệu thất bại!");
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.Trim();
            CKhachHang d = xuly.tim(key);

            if (d != null)
                MessageBox.Show($"Tìm thấy: {d.tenkhachhang}");
            else
                MessageBox.Show("Không tìm thấy!");
        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            dgvKhachHang.AutoGenerateColumns = false;
            List<CKhachHang> dsKH = xuly.getDanhSachKhachHang();
           hienThidsKhachhang(dgvKhachHang, dsKH);
        }

        private void chkNam_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNam.Checked)
            {
                chkNu.Checked = false;
            }
        }

        private void chkNu_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNu.Checked)
            {
                chkNam.Checked = false;
            }
        }

        private void chkHoatDong_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHoatDong.Checked)
            {
                chkKhong.Checked = false;
            }
        }

        private void chkKhong_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKhong.Checked)
            {
                chkHoatDong.Checked = false;
            }
        }
    }
}
