using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class TenMien
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string TenDuoi { get; set; }

        public decimal DonGia { get; set; }

        public int SoNam { get; set; }

        // 2. KHÓA NGOẠI LIÊN KẾT VỚI BẢNG NHÀ CUNG CẤP (Thay cho string cũ)
        public int NhaCungCapID { get; set; }
        public virtual NhaCungCap NhaCungCap { get; set; }

        // Liên kết với bảng ChiTietHoaDon
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}
