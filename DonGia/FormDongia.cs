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

namespace DATH_ThayTung.DonGia
{
    public partial class FormDongia : Form
    {
        XuLyDonGia xuly;
        public FormDongia()
        {
            InitializeComponent();
            xuly = new XuLyDonGia();
        }
        private void HienThidsDongia(DataGridView dgv, List<CDonGia> ds)
        {
            dgv.DataSource = null;
            dgv.DataSource = ds;
            dgv.Refresh();
        }

        private void FormDongia_Load(object sender, EventArgs e)
        {
            dgvdongia.AutoGenerateColumns = false;
            List<CDonGia> dsDongia = xuly.getDSDongia();
            HienThidsDongia(dgvdongia, dsDongia);
            dateTimePicker1.Format = DateTimePickerFormat.Time;
            dateTimePicker1.ShowUpDown = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            CDonGia d = new CDonGia();
            d.madongia = txtMa.Text;
            if(cbLoai5.Checked)
                d.loaisan = "Sân 5";
            else if(cbLoai7.Checked)
                d.loaisan = "Sân 7";
            else if(cbLoai11.Checked)
                d.loaisan = "Sân 11";
            d.giathue = double.Parse(txtGia.Text);
            d.khunggio = dateTimePicker1.Value.TimeOfDay;
            if (cbHoatDong.Checked)
                d.trangthai = "Hoạt động";
            else if (cbTrong.Checked)
                d.trangthai = "Trống";
            xuly.them(d);
            HienThidsDongia(dgvdongia, xuly.getDSDongia());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            xuly.xoa(txtMa.Text.Trim());
            HienThidsDongia(dgvdongia, xuly.getDSDongia());
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            CDonGia d = new CDonGia();
            d.madongia = txtMa.Text;
            if (cbLoai5.Checked)
                d.loaisan = "Sân 5";
            else if (cbLoai7.Checked)
                d.loaisan = "Sân 7";
            else if (cbLoai11.Checked)
                d.loaisan = "Sân 11";
            d.giathue = double.Parse(txtGia.Text);
            d.khunggio = dateTimePicker1.Value.TimeOfDay;
            if (cbHoatDong.Checked)
                d.trangthai = "Hoạt động";
            else if (cbTrong.Checked)
                d.trangthai = "Trống";
            xuly.sua(d);
            HienThidsDongia(dgvdongia, xuly.getDSDongia());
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
            CDonGia d = xuly.tim(key);

            if (d != null)
                MessageBox.Show($"Tìm thấy: {d.madongia}");
            else
                MessageBox.Show("Không tìm thấy!");
        }

        private void cbLoai5_CheckedChanged(object sender, EventArgs e)
        {
            if (cbLoai5.Checked)
            {
                cbLoai7.Checked = false;
                cbLoai11.Checked = false;
            }
        }

        private void cbLoai7_CheckedChanged(object sender, EventArgs e)
        {
            if (cbLoai7.Checked) 
            {
                cbLoai5.Checked = false;
                cbLoai11.Checked = false;
            }
        }

        private void cbLoai11_CheckedChanged(object sender, EventArgs e)
        {
            if (cbLoai11.Checked)
            {
                cbLoai5.Checked = false;
                cbLoai7.Checked = false;
            }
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
    }
}
