using DATH_ThayTung.DiaDiem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.KhachHang
{
    class XuLyKhachHang
    {
        private List<CKhachHang> dsKhachHang;

        public XuLyKhachHang()
        {
            CTruyCapDuLieu duLieu = CTruyCapDuLieu.KhoiTao();
            this.dsKhachHang = duLieu.GetKhachHang();
        }

        public List<CKhachHang> getDanhSachKhachHang()
        {
            return dsKhachHang;
        }
        public CKhachHang tim(string maKH)
        {
            foreach (CKhachHang kh in dsKhachHang)
            {
                if (kh.makhachhang == maKH)
                    return kh;
            }
            return null;
        }
        public bool them(CKhachHang kh)
        {
            if (tim(kh.makhachhang) != null)
                return false;

            dsKhachHang.Add(kh);
            return true;
        }
        public bool xoa(string maKH)
        {
            CKhachHang kh = tim(maKH);
            if (kh == null) return false;

            dsKhachHang.Remove(kh);
            return true;
        }

        public bool sua(CKhachHang khMoi)
        {
            CKhachHang khCu = tim(khMoi.makhachhang);
            if (khCu == null) return false;

            khCu.tenkhachhang = khMoi.tenkhachhang;
            khCu.gioitinh = khMoi.gioitinh;
            khCu.ngaysinh = khMoi.ngaysinh;
            khCu.sodienthoai = khMoi.sodienthoai;
            khCu.diachi = khMoi.diachi;
            khCu.email = khMoi.email;
            khCu.trangthai = khMoi.trangthai;

            return true;
        }
    }
}
