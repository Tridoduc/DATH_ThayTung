using DATH_ThayTung.KhachHang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.NhanVien
{
    public class XuLyNhanVien
    {
        private List<CNhanVien> dsnhanvien;
        public XuLyNhanVien()
        {
            CTruyCapDuLieu duLieu = CTruyCapDuLieu.KhoiTao();
            this.dsnhanvien = duLieu.GetNhanVien();
        }
        public List<CNhanVien> getDSnhanvien()
        {
            return dsnhanvien;
        }
        public bool them(CNhanVien kh)
        {
            // 1. Kiểm tra dữ liệu truyền vào
            if (kh == null)
                return false;

            // 2. Nếu danh sách chưa được khởi tạo thì tạo mới
            if (dsnhanvien == null)
                dsnhanvien = new List<CNhanVien>();

            // 3. Kiểm tra trùng mã khách hàng
            if (dsnhanvien.Any(x => x.manhanvien == kh.manhanvien))
                return false;

            // 4. Thêm vào danh sách
            dsnhanvien.Add(kh);

            return true;
        }

        public void xoa(string d)
        {
            foreach (CNhanVien dd in this.dsnhanvien)
            {
                if (dd.manhanvien.Equals(d))
                {
                    this.dsnhanvien.Remove(dd);
                    break;
                }
            }
        }
        public void sua(CNhanVien d)
        {
            CNhanVien ketQuaTim = tim(d.manhanvien);
            if (ketQuaTim != null)
            {
                ketQuaTim.hoten = d.hoten;
                ketQuaTim.gioitinh = d.gioitinh;
                ketQuaTim.ngaysinh = d.ngaysinh;
                ketQuaTim.sodt = d.sodt;
                ketQuaTim.email = d.email;
                ketQuaTim.diachi = d.diachi;
                ketQuaTim.chucvu = d.chucvu;
                ketQuaTim.trangthai = d.trangthai;

            }
        }
        public CNhanVien tim(string d)
        {
            foreach (CNhanVien dd in this.dsnhanvien)
            {
                if (dd.manhanvien.Equals(d))
                {
                    return dd;
                }
            }
            return null;
        }
    }
}
