using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class ChiTietHoaDon
    {
        [Key] public int ID { get; set; }
        public int HoaDonID { get; set; }
        [ForeignKey("HoaDonID")]
        public virtual HoaDon HoaDon { get; set; }
        public int? GoiHostingID { get; set; }
        public virtual GoiHosting GoiHosting { get; set; }
        public int? TenMienID { get; set; }
        public virtual TenMien TenMien { get; set; }
        public int SoNam { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }
    [NotMapped]
    public class DanhSachHoaDon_ChiTiet
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }

        public int? GoiHostingID { get; set; }
        public int? TenMienID { get; set; }
        public string TenGoiHosting { get; set; }
        public string TenMien { get; set; }

        public int SoLuong { get; set; }
        public int SoNam { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien
        {
            get
            {
                if (SoLuong > 0) return DonGia * SoLuong * SoNam ; // Hosting
                if (SoNam > 0) return DonGia * SoNam;     // Tên miền
                return 0;
            }
        }

    }
}
