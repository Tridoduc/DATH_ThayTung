using DATH_ThayTung.DiaDiem;
using DATH_ThayTung.KhachHang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.DonGia
{
    public class XuLyDonGia
    {
        private List<CDonGia> dsDonGia;
        public XuLyDonGia()
        {
            CTruyCapDuLieu duLieu = CTruyCapDuLieu.KhoiTao();
            this.dsDonGia = duLieu.GetDonGia();
        }
        public List<CDonGia> getDSDongia()
        {
            return dsDonGia;
        }
        public bool them(CDonGia kh)
        {
            if (kh == null)
                return false;
            if (dsDonGia == null)
                dsDonGia = new List<CDonGia>();
            if (dsDonGia.Any(x => x.madongia == kh.madongia))
                return false;
            dsDonGia.Add(kh);

            return true;
        }

        public void xoa(string d)
        {
            foreach (CDonGia dd in this.dsDonGia)
            {
                if (dd.madongia.Equals(d))
                {
                    this.dsDonGia.Remove(dd);
                    break;
                }
            }
        }
        public void sua(CDonGia d)
        {
            CDonGia ketQuaTim = tim(d.madongia);
            if (ketQuaTim != null)
            {
                ketQuaTim.loaisan = d.loaisan;
                ketQuaTim.giathue = d.giathue;
                ketQuaTim.khunggio = d.khunggio;
                ketQuaTim.ngayapdung = d.ngayapdung;
                ketQuaTim.trangthai = d.trangthai;
            }
        }
        public CDonGia tim(string d)
        {
            foreach (CDonGia dd in this.dsDonGia)
            {
                if (dd.madongia.Equals(d))
                {
                    return dd;
                }
            }
            return null;
        }
    }
}
