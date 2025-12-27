using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.DiaDiem
{

    [Serializable]
    public class CDiaDiem
    {
        private string MaDiadiem;
        private string TenDiadiem;
        private string Diachi;
        private string Khuvuc;
        private string Trangthai;
        private string Sodienthoai;
        private List<SanBong.CSanBong> dsSanBong;
        public CDiaDiem()
        {
            this.MaDiadiem = null;
            this.TenDiadiem = null;
            this.Diachi = null;
            this.Khuvuc = null;
            this.Trangthai = null;
            this.Sodienthoai = null;
            this.dsSanBong = new List<SanBong.CSanBong>();
        }
        public CDiaDiem(string ma, string ten, string diachi, string khuvuc, string trangthai, string sodienthoai, List<SanBong.CSanBong> dssanBong)
        {
            this.MaDiadiem = ma;
            this.TenDiadiem = ten;
            this.Diachi = diachi;
            this.Khuvuc = khuvuc;
            this.Trangthai = trangthai;
            this.Sodienthoai = sodienthoai;
            this.dsSanBong = dssanBong;
        }
        public string madiadiem
        {
            get { return this.MaDiadiem; }
            set { this.MaDiadiem = value; }
        }
        public string tendiadiem
        {
            get { return this.TenDiadiem; }
            set { this.TenDiadiem = value; }
        }
        public string diachi
        {
            get { return this.Diachi; }
            set { this.Diachi = value; }
        }
        public string khuvuc
        {
            get { return this.Khuvuc; }
            set { this.Khuvuc = value; }
        }
        public string trangthai
        {
            get { return this.Trangthai; }
            set { this.Trangthai = value; }
        }
        public string sodienthoai
        {
            get { return this.Sodienthoai; }
            set { this.Sodienthoai = value; }
        }
        public List<SanBong.CSanBong> dssanbong
        {
            get { return this.dsSanBong; }
            set { this.dsSanBong = value; }
        }
    }
}
