using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyHosting.Data
{
    internal class Website
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Tên miền không được để trống")]
        public string TenMienCuaKhach { get; set; }

        public string IP_Server { get; set; }

        // --- CÁC CỘT NÊN THÊM VÀO ---
        public string TrangThai { get; set; } // Ví dụ: "Hoạt động", "Đã khóa"
        public DateTime? NgayDangKy { get; set; }
        public DateTime? NgayHetHan { get; set; }

        // --- KHÓA NGOẠI KHÁCH HÀNG (Của ní đã có) ---
        public int KhachHangID { get; set; }
        [ForeignKey("KhachHangID")]
        public virtual KhachHang KhachHang { get; set; }

        // --- KHÓA NGOẠI GÓI HOSTING (Bổ sung thêm) ---
        public int? GoiHostingID { get; set; }
        [ForeignKey("GoiHostingID")]
        public virtual GoiHosting GoiHosting { get; set; }
    }
}
