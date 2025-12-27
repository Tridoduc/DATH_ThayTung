using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.NhanVien
{
    [Serializable]
    public class CNhanVien
    {
        private string Manhanvien;
        private string Hoten;
        private string Gioitinh;
        private DateTime Ngaysinh;
        private string Sodienthoai;
        private string Email;
        private string Diachi;
        private string Chucvu;
        private string Trangthai;
        public CNhanVien(string manhanvien, string ten, string gioitinh, DateTime ngaysinh, string sodienthoai, string email, string diachi, string chucvu, string trangthai)
        {

            this.Manhanvien = manhanvien;
            this.Hoten = ten;
            this.Gioitinh = gioitinh;
            this.Ngaysinh = ngaysinh;
            this.Sodienthoai = sodienthoai;
            this.Email = email;
            this.Diachi = diachi;
            this.Chucvu = chucvu;
            this.Trangthai = trangthai;
        }
        public CNhanVien()
        {
            this.Manhanvien = null;
            this.Hoten = null;
            this.Gioitinh = null;
            this.Ngaysinh = DateTime.Now;
            this.Sodienthoai = null;
            this.Email = null;
            this.Diachi = null;
            this.Chucvu = null;
            this.Trangthai = null;
        }
        public string manhanvien
        {
            get { return this.Manhanvien; }
            set { this.Manhanvien = value; }
        }
        public string hoten
        {
            get { return this.Hoten; }
            set { this.Hoten = value; }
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
        public string email
        {
            get { return this.Email; }
            set { this.Email = value; }
        }
        public string diachi
        {
            get { return this.Diachi; }
            set { this.Diachi = value; }
        }
        public string chucvu
        {
            get { return this.Chucvu; }
            set { this.Chucvu = value; }
        }
        public string trangthai
        {
            get { return this.Trangthai; }
            set { this.Trangthai = value; }
        }
        public string sodt
        {
            get { return this.Sodienthoai; }
            set { this.Sodienthoai = value; }
        }
    }
}
