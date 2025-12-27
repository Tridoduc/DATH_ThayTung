using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.KhachHang
{
    [Serializable]
    public class CKhachHang
    {
        private string Makhachhang;
        private string Tenkhachhang;
        private string Gioitinh;
        private DateTime Ngaysinh;
        private string Sodienthoai;
        private string Diachi;
        private string Email;
        private string Trangthai;
        public CKhachHang()
        {
            this.Makhachhang = null;
            this.Tenkhachhang = null;
            this.Gioitinh = null;
            this.Ngaysinh = DateTime.Now;
            this.Sodienthoai = null;
            this.Diachi = null;
            this.Email = null;
            this.Trangthai = null;
        }
        public CKhachHang(string ma, string ten, string gioitinh, DateTime ngaysinh, string sodienthoai, string diachi, string email, string trangthai)
        {
            this.Makhachhang = ma;
            this.Tenkhachhang = ten;
            this.Gioitinh = gioitinh;
            this.Ngaysinh = ngaysinh;
            this.Sodienthoai = sodienthoai;
            this.Diachi = diachi;
            this.Email = email;
            this.Trangthai = trangthai;

        }
        public string makhachhang
        {
            get { return this.Makhachhang; }
            set { this.Makhachhang = value; }
        }
        public string tenkhachhang
        {
            get { return this.Tenkhachhang; }
            set { this.Tenkhachhang = value; }
        }
        public string gioitinh
        {
            get { return this.Gioitinh; }
            set { this.Gioitinh = value; }
        }
        public DateTime ngaysinh
        {
            get { return this.Ngaysinh; }
            set { this.Ngaysinh = value; }
        }
        public string sodienthoai
        {
            get { return this.Sodienthoai; }
            set { this.Sodienthoai = value; }
        }
        public string diachi
        {
            get { return this.Diachi; }
            set { this.Diachi = value; }
        }
        public string email
        {
            get { return this.Email; }
            set { this.Email = value; }
        }
        public string trangthai
        {
            get { return this.Trangthai; }
            set { this.Trangthai = value; }
        }
    }
}
