using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DATH_ThayTung
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void btnDiaDiem_Click(object sender, EventArgs e)
        {
            DiaDiem.FormDiaDiem fd = new DiaDiem.FormDiaDiem();
            fd.ShowDialog();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            CTruyCapDuLieu.docFile("Data.dat");
        }

        private void btnSanBong_Click(object sender, EventArgs e)
        {
            SanBong.FormSanBong fs = new SanBong.FormSanBong();
            fs.ShowDialog();
        }

        private void btnkh_Click(object sender, EventArgs e)
        {
            KhachHang.FormKhachHang fkh = new KhachHang.FormKhachHang();
            fkh.ShowDialog();
        }

        private void btnnv_Click(object sender, EventArgs e)
        {
            NhanVien.FormNhanVien fnv = new NhanVien.FormNhanVien();
            fnv.ShowDialog();
        }

        private void btndongia_Click(object sender, EventArgs e)
        {
            DonGia.FormDongia fdg = new DonGia.FormDongia();
            fdg.ShowDialog();
        }

        private void btnphieuthue_Click(object sender, EventArgs e)
        {
            PhieuThue.FormPhieuThue fpt = new PhieuThue.FormPhieuThue();
            fpt.ShowDialog();
        }
    }
}
