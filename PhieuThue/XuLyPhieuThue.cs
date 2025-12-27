using DATH_ThayTung.KhachHang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.PhieuThue
{
    public class XuLyPhieuThue
    {
        private List<CPhieuThue> dsphieuthue;
        public XuLyPhieuThue()
        {
            CTruyCapDuLieu duLieu = CTruyCapDuLieu.KhoiTao();
            this.dsphieuthue = duLieu.GetPhieuThue();
        }
        public List<CPhieuThue> getDSphieuthue()
        {
            return dsphieuthue;
        }
        public bool them(CPhieuThue kh)
        {

            if (kh == null)
                return false;


            if (dsphieuthue == null)
                dsphieuthue = new List<CPhieuThue>();


            if (dsphieuthue.Any(x => x.maphieuthue == kh.maphieuthue))
                return false;


            dsphieuthue.Add(kh);

            return true;
        }

        public void xoa(string d)
        {
            foreach (CPhieuThue dd in this.dsphieuthue)
            {
                if (dd.maphieuthue.Equals(d))
                {
                    this.dsphieuthue.Remove(dd);
                    break;
                }
            }
        }
        public void sua(CPhieuThue d)
        {
            CPhieuThue ketQuaTim = tim(d.maphieuthue);
            if (ketQuaTim != null)
            {
                ketQuaTim.ngaythue = d.ngaythue;
                ketQuaTim.trangthai = d.trangthai;
                ketQuaTim.khachhang = d.khachhang;
                ketQuaTim.sanbong = d.sanbong;
                ketQuaTim.giobatdau = d.giobatdau;
                ketQuaTim.gioketthuc = d.gioketthuc;
            }
        }
        public CPhieuThue tim(string d)
        {
            foreach (CPhieuThue dd in this.dsphieuthue)
            {
                if (dd.maphieuthue.Equals(d))
                {
                    return dd;
                }
            }
            return null;
        }
    }
}
