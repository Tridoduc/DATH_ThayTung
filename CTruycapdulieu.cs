using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DATH_ThayTung
{
    [Serializable]
    public class CTruyCapDuLieu
    {

        private static CTruyCapDuLieu instance = null;

        private List<DATH_ThayTung.DiaDiem.CDiaDiem> dsDiaDiem;
        private List<DATH_ThayTung.SanBong.CSanBong> dsSanBong;
        private List<DATH_ThayTung.KhachHang.CKhachHang> dsKhachHang;
        private List<DATH_ThayTung.NhanVien.CNhanVien> dsNhanVien;
        private List<DATH_ThayTung.DonGia.CDonGia> dsDonGia;
        private List<DATH_ThayTung.PhieuThue.CPhieuThue> dsPhieuThue;

        private CTruyCapDuLieu()
        {
            dsDiaDiem = new List<DATH_ThayTung.DiaDiem.CDiaDiem>();
            dsSanBong = new List<DATH_ThayTung.SanBong.CSanBong>();
            dsKhachHang = new List<DATH_ThayTung.KhachHang.CKhachHang>();
            dsDonGia = new List<DATH_ThayTung.DonGia.CDonGia>();
            dsNhanVien = new List<DATH_ThayTung.NhanVien.CNhanVien>();
            dsPhieuThue = new List<DATH_ThayTung.PhieuThue.CPhieuThue>();
        }
        public List<DATH_ThayTung.DiaDiem.CDiaDiem> GetDiaDiem()
        {
            return dsDiaDiem;
        }
        public List<DATH_ThayTung.SanBong.CSanBong> GetSanBong()
        {
            return dsSanBong;
        }

        public List<DATH_ThayTung.KhachHang.CKhachHang> GetKhachHang()
        {
            return dsKhachHang;
        }
        public List<DATH_ThayTung.NhanVien.CNhanVien> GetNhanVien()
        {
            return dsNhanVien;
        }
        public List<DATH_ThayTung.DonGia.CDonGia> GetDonGia()
        {
            return dsDonGia;
        }
        public List<DATH_ThayTung.PhieuThue.CPhieuThue> GetPhieuThue()
        {
            return dsPhieuThue;
        }

        public static CTruyCapDuLieu KhoiTao()
        {
            if (instance == null)
                instance = new CTruyCapDuLieu();
            return instance;
        }
        public static bool docFile(string tenFile)
        {
            try
            {
                if (!File.Exists(tenFile)) return false;
                using (FileStream fs = new FileStream(tenFile, FileMode.Open))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    instance = (CTruyCapDuLieu)bf.Deserialize(fs);
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Không đọc được dữ liệu cũ: " + ex.Message);

                if (instance == null) instance = new CTruyCapDuLieu();
                return false;
            }
        }
        public static bool ghiFile(string tenFile)
        {
            try
            {
                using (FileStream fs = new FileStream(tenFile, FileMode.Create))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, instance);
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Lỗi lưu file: " + ex.Message);
                return false;
            }
        }


    }

}
