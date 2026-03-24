using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting
{
    public partial class frmGiaHan : Form
    {
        public frmGiaHan()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        int id = 0; // Biến id dùng chung cho mọi form
        private void dtpNgayHetHan_ValueChanged(object sender, EventArgs e)
        {

        }

        private void frmGiaHan_Load(object sender, EventArgs e)
        {
            // Nạp danh sách Khách Hàng
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.DisplayMember = "HoVaTen";
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.SelectedIndex = -1;

            // Nạp 3 sự lựa chọn vào Loại Dịch Vụ
            cboLoaiDichVu.Items.Clear();
            cboLoaiDichVu.Items.Add("Website");
            cboLoaiDichVu.Items.Add("Tên Miền");
            cboLoaiDichVu.Items.Add("Gói Hosting");
            cboLoaiDichVu.SelectedIndex = -1;

            numSoNam.Value = 1;
            numSoTien.Value = 0;

            LoadGridGiaHan();
            BatTatChucNang(false);
        }
        private void LoadGridGiaHan()
        {
            dgvGiaHan.AutoGenerateColumns = false;

            // Dùng LINQ gom dữ liệu từ bảng GiaHanTaiKhoan
            var dsGiaHan = context.GiaHanTaiKhoan.ToList().Select(g => new
            {
                ID = g.ID,
                TenKhachHang = g.KhachHang != null ? g.KhachHang.HoVaTen : "Không rõ",
                LoaiDichVu = g.DichVuGiaHan,
                TenDichVu = GetTenDichVu(g.DichVuGiaHan, g.DichVuID), // Gọi hàm phụ ở dưới để moi tên ra
                SoNam = (g.NgayHetHanMoi.Year - g.NgayGiaHan.Year), // Tính nhẩm số năm
                SoTien = g.SoTien,
                NgayHetHanMoi = g.NgayHetHanMoi
            }).ToList();

            dgvGiaHan.DataSource = dsGiaHan;
        }
        private string GetTenDichVu(string loai, int dichVuID)
        {
            if (loai == "Website") { var w = context.Website.Find(dichVuID); return w != null ? w.TenMienCuaKhach : ""; }
            if (loai == "Tên Miền") { var t = context.TenMien.Find(dichVuID); return t != null ? t.TenDuoi : ""; }
            if (loai == "Gói Hosting") { var h = context.GoiHosting.Find(dichVuID); return h != null ? h.TenGoi : ""; }
            return "";
        }
        private void BatTatChucNang(bool dangCapNhat)
        {
            cboKhachHang.Enabled = dangCapNhat;
            cboLoaiDichVu.Enabled = dangCapNhat;
            cboDoiTuong.Enabled = dangCapNhat;
            numSoNam.Enabled = dangCapNhat;
            numSoTien.Enabled = dangCapNhat;

            btnLuu.Enabled = dangCapNhat;
            btnThem.Enabled = !dangCapNhat;
            btnSua.Enabled = !dangCapNhat;
            btnXoa.Enabled = !dangCapNhat;
        }
        private void cboLoaiDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLoaiDichVu.SelectedItem == null) return;
            string loai = cboLoaiDichVu.SelectedItem.ToString();

            if (loai == "Website")
            {
                cboDoiTuong.DataSource = context.Website.ToList();
                cboDoiTuong.DisplayMember = "TenMienCuaKhach";
                cboDoiTuong.ValueMember = "ID";
            }
            else if (loai == "Tên Miền")
            {
                cboDoiTuong.DataSource = context.TenMien.ToList();
                cboDoiTuong.DisplayMember = "TenDuoi";
                cboDoiTuong.ValueMember = "ID";
            }
            else if (loai == "Gói Hosting")
            {
                cboDoiTuong.DataSource = context.GoiHosting.ToList();
                cboDoiTuong.DisplayMember = "TenGoi";
                cboDoiTuong.ValueMember = "ID";
            }

            cboDoiTuong.SelectedIndex = -1;
            dtpNgayHetHanCu.Value = DateTime.Now;
            dtpNgayHetHanMoi.Value = DateTime.Now.AddYears(1);
        }

        private void cboDoiTuong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDoiTuong.SelectedValue != null && cboDoiTuong.SelectedValue is int objId && cboLoaiDichVu.SelectedItem != null)
            {
                string loai = cboLoaiDichVu.SelectedItem.ToString();
                DateTime ngayCu = DateTime.Now;

                // Moi ngày hết hạn cũ dưới DB lên
                if (loai == "Website")
                {
                    var web = context.Website.Find(objId);
                    if (web != null && web.NgayHetHan.HasValue) ngayCu = web.NgayHetHan.Value;
                }
                else if (loai == "Tên Miền")
                {
                    var tm = context.TenMien.Find(objId);
                    // Bỏ comment dòng dưới nếu class TenMien đã có cột NgayHetHan
                    // if (tm != null) ngayCu = tm.NgayHetHan; 
                }
                else if (loai == "Gói Hosting")
                {
                    var host = context.GoiHosting.Find(objId);
                    // Bỏ comment dòng dưới nếu class GoiHosting đã có cột NgayHetHan
                    // if (host != null) ngayCu = host.NgayHetHan;
                }

                dtpNgayHetHanCu.Value = ngayCu;
                dtpNgayHetHanMoi.Value = ngayCu.AddYears((int)numSoNam.Value);
            }
        }

        private void numSoNam_ValueChanged(object sender, EventArgs e)
        {
            dtpNgayHetHanMoi.Value = dtpNgayHetHanCu.Value.AddYears((int)numSoNam.Value);
        }

        private void dgvGiaHan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvGiaHan.Rows[e.RowIndex].Cells[0].Value);
                var gh = context.GiaHanTaiKhoan.Find(id);
                if (gh != null)
                {
                    cboKhachHang.SelectedValue = gh.KhachHangID;
                    cboLoaiDichVu.Text = gh.DichVuGiaHan;
                    cboDoiTuong.SelectedValue = gh.DichVuID;
                    numSoTien.Value = gh.SoTien;
                    dtpNgayHetHanMoi.Value = gh.NgayHetHanMoi;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            cboKhachHang.SelectedIndex = -1;
            cboLoaiDichVu.SelectedIndex = -1;
            cboDoiTuong.DataSource = null;
            numSoNam.Value = 1;
            numSoTien.Value = 0;
            id = 0;
            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (id > 0) BatTatChucNang(true);
            else MessageBox.Show("Chọn 1 dòng để sửa nha ní!");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null || cboDoiTuong.SelectedValue == null)
            {
                MessageBox.Show("Ní phải chọn đủ Khách Hàng và Dịch Vụ nha!", "Báo lỗi");
                return;
            }

            int dichVuID = (int)cboDoiTuong.SelectedValue;
            string loai = cboLoaiDichVu.Text;

            if (id == 0) // NẾU LÀ THÊM MỚI (GIA HÀN MỚI)
            {
                // 1. Tạo lịch sử (Biên lai)
                GiaHanTaiKhoan ghMoi = new GiaHanTaiKhoan();
                ghMoi.KhachHangID = (int)cboKhachHang.SelectedValue;
                ghMoi.DichVuGiaHan = loai;
                ghMoi.DichVuID = dichVuID;
                ghMoi.NgayGiaHan = DateTime.Now; // Ngày thực hiện giao dịch
                ghMoi.NgayHetHanMoi = dtpNgayHetHanMoi.Value;
                ghMoi.SoTien = numSoTien.Value;
                context.GiaHanTaiKhoan.Add(ghMoi);

                // 2. Chạy qua bảng gốc để gia hạn luôn cho khách
                if (loai == "Website")
                {
                    var web = context.Website.Find(dichVuID);
                    if (web != null) web.NgayHetHan = dtpNgayHetHanMoi.Value;
                }
                else if (loai == "Tên Miền")
                {
                    var tm = context.TenMien.Find(dichVuID);
                    // Bỏ comment dòng dưới nếu bảng TenMien có cột NgayHetHan
                    // if (tm != null) tm.NgayHetHan = dtpNgayMoi.Value; 
                }
                else if (loai == "Gói Hosting")
                {
                    var host = context.GoiHosting.Find(dichVuID);
                    // Bỏ comment dòng dưới nếu bảng GoiHosting có cột NgayHetHan
                    // if (host != null) host.NgayHetHan = dtpNgayMoi.Value; 
                }

                MessageBox.Show("Gia hạn thành công! Tiền đã vào túi!");
            }
            else // NẾU LÀ SỬA BIÊN LAI CŨ
            {
                var ghCu = context.GiaHanTaiKhoan.Find(id);
                if (ghCu != null)
                {
                    ghCu.KhachHangID = (int)cboKhachHang.SelectedValue;
                    ghCu.SoTien = numSoTien.Value;
                    // (Thường thì lịch sử gia hạn hạn chế cho sửa ngày, sửa tiền thôi là đủ rồi)
                    MessageBox.Show("Cập nhật lại lịch sử thành công!");
                }
            }

            context.SaveChanges();
            LoadGridGiaHan();
            BatTatChucNang(false);
        }
        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id > 0 && MessageBox.Show("Xóa lịch sử gia hạn này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var gh = context.GiaHanTaiKhoan.Find(id);
                if (gh != null)
                {
                    context.GiaHanTaiKhoan.Remove(gh);
                    context.SaveChanges();
                    LoadGridGiaHan();
                    btnHuyBo_Click(null, null);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmGiaHan_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {

        }

        private void btnNhap_Click(object sender, EventArgs e)
        {

        }
    }
}
