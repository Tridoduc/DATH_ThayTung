using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DATH_ThayTung.DiaDiem
{
    public partial class FormDiaDiem : Form
    {
        private XuLyDiaDiem xuly;
        public FormDiaDiem()
        {
            InitializeComponent();
            xuly = new XuLyDiaDiem();
        }
        private void HienThidsDiadiem(DataGridView dgv, List<CDiaDiem> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }

        private void FormDiaDiem_Load(object sender, EventArgs e)
        {
            dgvDiaDiem.AutoGenerateColumns = false;
            List<CDiaDiem> dsDiaDiem = xuly.getDanhSachDiaDiem();
            HienThidsDiadiem(dgvDiaDiem, dsDiaDiem);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            CDiaDiem d = new CDiaDiem();
            d.madiadiem = txtMa.Text;
            d.tendiadiem = txtTen.Text;
            d.diachi = txtDiaChi.Text;
            d.khuvuc = txtKhuVuc.Text;
            if (cbHoatDong.Checked)
                d.trangthai = "Hoạt động";
            else if (cbTrong.Checked)
                d.trangthai = "Trống";
            d.sodienthoai = txtSoDT.Text;
            xuly.them(d);
            HienThidsDiadiem(dgvDiaDiem, xuly.getDanhSachDiaDiem());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            xuly.xoa(txtMa.Text.Trim());
            HienThidsDiadiem(dgvDiaDiem, xuly.getDanhSachDiaDiem());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CDiaDiem d = new CDiaDiem();
            d.madiadiem = txtMa.Text;
            d.tendiadiem = txtTen.Text;
            d.diachi = txtDiaChi.Text;
            d.khuvuc = txtKhuVuc.Text;
            if (cbHoatDong.Checked)
                d.trangthai = "Hoạt động";
            else if (cbTrong.Checked)
                d.trangthai = "Trống";
            d.sodienthoai = txtSoDT.Text;
            xuly.sua(d);
            HienThidsDiadiem(dgvDiaDiem, xuly.getDanhSachDiaDiem());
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
            CDiaDiem d = xuly.tim(key);

            if (d != null)
                MessageBox.Show($"Tìm thấy: {d.tendiadiem}");
            else
                MessageBox.Show("Không tìm thấy!");
        }

        private void cbHoatDong_CheckedChanged(object sender, EventArgs e)
        {
            if (cbHoatDong.Checked)
            {
                cbTrong.Checked = false;
            }
        }

        private void cbTrong_CheckedChanged(object sender, EventArgs e)
        {
            if (cbTrong.Checked)
            {
                cbHoatDong.Checked = false;
            }
        }

        private void dgvDiaDiem_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
           
        }
    }
}
