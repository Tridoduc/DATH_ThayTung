using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DATH_ThayTung.DonGia
{
    [Serializable]
    public class CDonGia
    {
        private string Madongia;
        private string Loaisan;
        private double Giathue;
        private TimeSpan Khunggio;
        private DateTime Ngayapdung;
        private string Trangthai;
        private SanBong.CSanBong Sanbong;
        public CDonGia()
        {
            this.Madongia = null;
            this.Loaisan = null;
            this.Giathue = 0;
            this.Khunggio = new TimeSpan(0, 0, 0);
            this.Ngayapdung = DateTime.Now;
            this.Trangthai = null;
            this.Sanbong = new SanBong.CSanBong();
        }
        public CDonGia(string madg, string loaisan, double giathue, TimeSpan khunggio, DateTime ngayapdung, string trangthai, SanBong.CSanBong sanbong)
        {
            this.Madongia = madg;
            this.Loaisan = loaisan;
            this.Giathue = giathue;
            this.Khunggio = khunggio;
            this.Ngayapdung = ngayapdung;
            this.Trangthai = trangthai;
            Sanbong = sanbong;
        }
        public string madongia
        {
            get { return this.Madongia; }
            set { this.Madongia = value; }
        }
        public string loaisan
        {
            get { return this.Loaisan; }
            set { this.Loaisan = value; }
        }
        public double giathue
        {
            get { return this.Giathue; }
            set { this.Giathue = value; }
        }
        public TimeSpan khunggio
        {
            get { return this.Khunggio; }
            set { this.Khunggio = value; }
        }
        public DateTime ngayapdung
        {
            get { return this.Ngayapdung; }
            set { this.Ngayapdung = value; }
        }
        public string trangthai
        {
            get { return this.Trangthai; }
            set { this.Trangthai = value; }
        }
        public SanBong.CSanBong sanbong
        {
            get { return this.Sanbong; }
            set { this.Sanbong = value; }
        }
    }
}
