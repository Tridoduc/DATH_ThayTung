using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.PhieuThue
{
    [Serializable]
    public class CPhieuThue
    {
        private string Maphieuthue;
        private DateTime Ngaythue;
        private string Trangthai;
        private TimeSpan Giobatdau;
        private TimeSpan Gioketthuc;
        private KhachHang.CKhachHang Khachhang;
        private SanBong.CSanBong Sanbong;
        public CPhieuThue()
        {
            this.Maphieuthue = null;
            this.Ngaythue = DateTime.Now;
            this.Trangthai = null;
            this.Khachhang = new KhachHang.CKhachHang();
            this.Sanbong = new SanBong.CSanBong();
            this.Giobatdau = new TimeSpan(0, 0, 0);
            this.Gioketthuc = new TimeSpan(0, 0, 0);
        }
        public CPhieuThue(string mapt, DateTime ngaythue, string trangthai, KhachHang.CKhachHang khachhang, SanBong.CSanBong sanbong, TimeSpan giobatdau, TimeSpan gioketthuc)
        {
            this.Maphieuthue = mapt;
            this.Ngaythue = ngaythue;
            this.Trangthai = trangthai;
            this.Khachhang = khachhang;
            this.Sanbong = sanbong;
            this.Giobatdau = giobatdau;
            this.Gioketthuc = gioketthuc;
        }
        public string maphieuthue
        {
            get { return this.Maphieuthue; }
            set { this.Maphieuthue = value; }
        }
        public DateTime ngaythue
        {
            get { return this.Ngaythue; }
            set { this.Ngaythue = value; }
        }
        public string trangthai
        {
            get { return this.Trangthai; }
            set { this.Trangthai = value; }
        }
        public KhachHang.CKhachHang khachhang
        {
            get { return this.Khachhang; }
            set { this.Khachhang = value; }
        }
        public SanBong.CSanBong sanbong
        {
            get { return this.Sanbong; }
            set { this.Sanbong = value; }
        }
        public TimeSpan giobatdau
        {
            get { return this.Giobatdau; }
            set { this.Giobatdau = value; }
        }
        public TimeSpan gioketthuc
        {
            get { return this.Gioketthuc; }
            set { this.Gioketthuc = value; }
        }
    }
}
