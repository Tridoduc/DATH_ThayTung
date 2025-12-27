using DATH_ThayTung.SanBong;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DATH_ThayTung.PhieuThue
{
    public partial class FormPhieuThue : Form
    {
        private XuLyPhieuThue xuly;
        public FormPhieuThue()
        {
            InitializeComponent();
            xuly = new XuLyPhieuThue();
        }
        private void hienThidsPhieuthue(DataGridView dgv, List<CPhieuThue> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }
        private void hienThidsSanbong(ComboBox cbo, List<SanBong.CSanBong> ds)
        {
            cbo.DisplayMember = "tensan";
            cbo.ValueMember = "masanbong";
            cbo.DataSource = ds;
        }
        private void hienThidskhachhang(ComboBox cbo, List<KhachHang.CKhachHang> ds)
        {
            cbo.DisplayMember = "tenkhachhang";
            cbo.ValueMember = "makhachhang";
            cbo.DataSource = ds;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            CPhieuThue pt = new CPhieuThue();
            pt.maphieuthue = txtMa.Text;
            pt.ngaythue = dateTimePicker1.Value;
            pt.khachhang = (KhachHang.CKhachHang)cbMaKH.SelectedItem;
            pt.sanbong = (SanBong.CSanBong)cbMaSan.SelectedItem;
            pt.giobatdau = dateTimePicker2.Value.TimeOfDay;
            pt.gioketthuc = dateTimePicker3.Value.TimeOfDay;
            if (cbHoatDong.Checked)
                pt.trangthai = "Thanh toán";
            else if (cbTrong.Checked)
                pt.trangthai = "Chưa thanh toán";
            xuly.them(pt);
            hienThidsPhieuthue(dataGridView1, xuly.getDSphieuthue());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            xuly.xoa(txtMa.Text.Trim());
            hienThidsPhieuthue(dataGridView1, xuly.getDSphieuthue());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CPhieuThue pt = new CPhieuThue();
            pt.ngaythue = dateTimePicker1.Value;
            pt.khachhang = (KhachHang.CKhachHang)cbMaKH.SelectedItem;
            pt.sanbong = (SanBong.CSanBong)cbMaSan.SelectedItem;
            pt.giobatdau = dateTimePicker2.Value.TimeOfDay;
            pt.gioketthuc = dateTimePicker3.Value.TimeOfDay;
            if (cbHoatDong.Checked)
                pt.trangthai = "Thanh toán";
            else if (cbTrong.Checked)
                pt.trangthai = "Chưa thanh toán";
            xuly.sua(pt);
            hienThidsPhieuthue(dataGridView1, xuly.getDSphieuthue());
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string fileName = "data.dat";

            if (CTruyCapDuLieu.ghiFile(fileName))
                MessageBox.Show("Lưu dữ liệu thành công !");
            else
                MessageBox.Show("Lưu thất bại!");
        }
    }
}
