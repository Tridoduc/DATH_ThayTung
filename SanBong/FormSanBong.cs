using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DATH_ThayTung.SanBong
{
    public partial class FormSanBong : Form
    {
        private XuLySanBong xuly;
        public FormSanBong()
        {
            InitializeComponent();
            xuly = new XuLySanBong();
        }
        private void hienThidsSanBong(DataGridView dgv, List<CSanBong> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }
        private void hienThidsDiaDiem(ComboBox cbo, List<DiaDiem.CDiaDiem> ds)
        {
            cbo.DisplayMember = "tendiadiem";
            cbo.ValueMember = "madiadiem";
            cbo.DataSource = ds;
        }
        private void FormSanBong_Load(object sender, EventArgs e)
        {

            dgvSanBong.AutoGenerateColumns = false;
            xuly = new XuLySanBong();
            hienThidsSanBong(dgvSanBong, xuly.getDSSanBong());
            hienThidsDiaDiem(cbDiaDiem, xuly.getDSDiaDiem());
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            CSanBong s = new CSanBong();
            s.masanbong = txtMa.Text;
            s.tensan = txtTen.Text;
            if (cbLoai5.Checked)
                s.loaisan = "5";
            else if (cbLoai7.Checked)
                s.loaisan = "7";
            else if (cbLoai11.Checked)
                s.loaisan = "11";
            else
            {
                MessageBox.Show("Vui lòng chọn loại sân");
                return;
            }
            s.giatheogio = float.Parse(txtGia.Text);
            if (cbHoatDong.Checked)
                s.trangthai = "Hoạt động";
            else if (cbTrong.Checked)
                s.trangthai = "Trống";
            else
            {
                MessageBox.Show("Vui lòng chọn trạng thái");
                return;
            }
            if (cbDiaDiem.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn địa điểm");
                return;
            }

            s.diadiem = (DiaDiem.CDiaDiem)cbDiaDiem.SelectedItem;
            xuly.them(s);
            hienThidsSanBong(dgvSanBong, xuly.getDSSanBong());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            xuly.xoa(txtMa.Text);
            hienThidsSanBong(dgvSanBong, xuly.getDSSanBong());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            CSanBong s = new CSanBong();
            s.masanbong = txtMa.Text;
            s.tensan = txtTen.Text;
            if (cbLoai5.Checked)
                s.loaisan = "5";
            else if (cbLoai7.Checked)
                s.loaisan = "7";
            else if (cbLoai11.Checked)
                s.loaisan = "11";
            else
            {
                MessageBox.Show("Vui lòng chọn loại sân");
                return;
            }
            s.giatheogio = float.Parse(txtGia.Text);
            if (cbHoatDong.Checked)
                s.trangthai = "Hoạt động";
            else if (cbTrong.Checked)
                s.trangthai = "Trống";
            else
            {
                MessageBox.Show("Vui lòng chọn trạng thái");
                return;
            }
            if (cbDiaDiem.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn địa điểm");
                return;
            }

            s.diadiem = (DiaDiem.CDiaDiem)cbDiaDiem.SelectedItem;
            xuly.sua(s);
            hienThidsSanBong(dgvSanBong, xuly.getDSSanBong());
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string key = txtTimKiem.Text.Trim();
            CSanBong s = xuly.tim(key);

            if (s != null)
                MessageBox.Show($"Tìm thấy sân: {s.tensan}");
            else
                MessageBox.Show("Không tìm thấy!");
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
