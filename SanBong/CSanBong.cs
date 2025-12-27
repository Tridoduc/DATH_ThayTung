using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace DATH_ThayTung.SanBong
{
    [Serializable]
    public class CSanBong
    {
        private string Masanbong;
        private string Tensan;
        private string Loaisan;
        private double Giatheogio;
        private string Trangthai;
        private DiaDiem.CDiaDiem Diadiem;
        private DonGia.CDonGia Dongia;

        public CSanBong()
        {
            this.Masanbong = null;
            this.Tensan = null;
            this.Loaisan = null;
            this.Giatheogio = 0;
            this.Trangthai = null;
            this.Diadiem = new DiaDiem.CDiaDiem();
            this.Dongia = new DonGia.CDonGia();
        }
        public CSanBong(string ma, string ten, string loaisan, double gia, string trangthai, DiaDiem.CDiaDiem diadiem, DonGia.CDonGia dongia)
        {
            this.Masanbong = ma;
            this.Tensan = ten;
            this.Loaisan = loaisan;
            this.Giatheogio = gia;
            this.Trangthai = trangthai;
            this.Diadiem = diadiem;
            this.Dongia = dongia;
        }
        public string masanbong
        {
            get { return this.Masanbong; }
            set { this.Masanbong = value; }
        }
        public string tensan
        {
            get { return this.Tensan; }
            set { this.Tensan = value; }
        }
        public string loaisan
        {
            get { return this.Loaisan; }
            set { this.Loaisan = value; }
        }
        public double giatheogio
        {
            get { return this.Giatheogio; }
            set { this.Giatheogio = value; }
        }
        public string trangthai
        {
            get { return this.Trangthai; }
            set { this.Trangthai = value; }
        }
        public DiaDiem.CDiaDiem diadiem
        {
            get { return this.Diadiem; }
            set { this.Diadiem = value; }
        }
        public string TenDiaDiem
        {
            get { return diadiem != null ? diadiem.tendiadiem : ""; }
        }
        public DonGia.CDonGia dongia
        {
            get { return this.Dongia; }
            set { this.Dongia = value; }
        }
    }
}
