using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.SanBong
{
    public class XuLySanBong
    {
        private List<CSanBong> dsSanBong;
        private List<DiaDiem.CDiaDiem> dsDiaDiem;
        public XuLySanBong()
        {
            CTruyCapDuLieu duLieu = CTruyCapDuLieu.KhoiTao();
            this.dsSanBong = duLieu.GetSanBong();
            this.dsDiaDiem = duLieu.GetDiaDiem();
        }
        public List<CSanBong> getDSSanBong()
        {
            return dsSanBong;
        }
        public List<DiaDiem.CDiaDiem> getDSDiaDiem()
        {
            return dsDiaDiem;
        }
        public void them(CSanBong d)
        {
            dsSanBong.Add(d);
        }
        public void xoa(string d)
        {
            foreach (CSanBong dd in this.dsSanBong)
            {
                if (dd.masanbong.Equals(d))
                {
                    this.dsSanBong.Remove(dd);
                    break;
                }
            }
        }
        public void sua(CSanBong d)
        {
            CSanBong ketQuaTim = tim(d.masanbong);
            if (ketQuaTim != null)
            {
                ketQuaTim.tensan = d.tensan;
                ketQuaTim.loaisan = d.loaisan;
                ketQuaTim.giatheogio = d.giatheogio;
                ketQuaTim.trangthai = d.trangthai;
                ketQuaTim.diadiem = d.diadiem;
            }
        }
        public CSanBong tim(string d)
        {
            foreach (CSanBong dd in this.dsSanBong)
            {
                if (dd.masanbong.Equals(d))
                {
                    return dd;
                }
            }
            return null;
        }
    }
}
