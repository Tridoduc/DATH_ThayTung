using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.DiaDiem
{
    class XuLyDiaDiem
    {
        private List<CDiaDiem> dsDiaDiem;

        public XuLyDiaDiem()
        {
            CTruyCapDuLieu duLieu = CTruyCapDuLieu.KhoiTao();
            this.dsDiaDiem = duLieu.GetDiaDiem();
        }
        public List<CDiaDiem> getDanhSachDiaDiem()
        {
            return dsDiaDiem;
        }
        public CDiaDiem tim(string maDD)
        {
            foreach (CDiaDiem item in dsDiaDiem)
            {
                if (item.madiadiem == maDD)
                    return item;
            }
            return null;
        }
        public bool them(CDiaDiem dd)
        {
            if (tim(dd.madiadiem) != null)
                return false;

            dsDiaDiem.Add(dd);
            return true;
        }
        public bool xoa(string maDD)
        {
            CDiaDiem dd = tim(maDD);
            if (dd == null) return false;

            dsDiaDiem.Remove(dd);
            return true;
        }
        public bool sua(CDiaDiem ddMoi)
        {
            CDiaDiem ddCu = tim(ddMoi.madiadiem);
            if (ddCu == null)
                return false;
            ddCu.tendiadiem = ddMoi.tendiadiem;
            ddCu.diachi = ddMoi.diachi;
            ddCu.khuvuc = ddMoi.khuvuc;
            ddCu.trangthai = ddMoi.trangthai;
            ddCu.sodienthoai = ddMoi.sodienthoai;
            return true;
        }
    }
}
