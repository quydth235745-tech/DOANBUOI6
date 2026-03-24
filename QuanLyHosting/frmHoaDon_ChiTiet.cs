using ClosedXML.Excel;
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
    public partial class frmHoaDon_ChiTiet : Form
    {
        public frmHoaDon_ChiTiet(int? idHoaDon = null)
        {
            InitializeComponent();
            this.id = idHoaDon ?? 0;
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id; // Lấy mã hóa đơn (dùng cho Sửa và Xóa)
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();

        public frmHoaDon_ChiTiet(int id)
        {

        }
        public void LayNhanVienVaoComboBox()
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";
            cboNhanVien.SelectedIndex = -1;
        }
        public void LayKhachHangVaoComboBox()
        {
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";
            cboKhachHang.SelectedIndex = -1;
        }
        public void LayGoiHostingVaoComboBox()
        {
            cboGoiHosting.DataSource = context.GoiHosting.ToList();
            cboGoiHosting.ValueMember = "ID";
            cboGoiHosting.DisplayMember = "TenGoi";
            cboGoiHosting.SelectedIndex = -1;
        }
        public void LayTenMienVaoComboBox()
        {
            cboTenMien.DataSource = context.TenMien.ToList();
            cboTenMien.ValueMember = "ID";
            // Sửa lại thành TenMienCuaKhach cho khớp DB
            cboTenMien.DisplayMember = "TenMienCuaKhach";
            cboTenMien.SelectedIndex = -1;
        }
        public void BatTatChucNang()
        {
            if (id == 0 && dataGridView.Rows.Count == 0) // Thêm
            {
                // Xóa trắng các trường
                cboKhachHang.Text = "";
                cboNhanVien.Text = "";
                cboGoiHosting.Text = "";
                numSoLuong.Value = 1;
                numDonGia.Value = 0;
                numSoNamGHT.Value = 1;
                numSoNam.Value = 1;
            }
            // Nút lưu và xóa chỉ sáng khi có sản phẩm
            btnLuuHoaDon.Enabled = dataGridView.Rows.Count > 0;
            btnXoa.Enabled = dataGridView.Rows.Count > 0;
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;

            // Nạp data
            LayNhanVienVaoComboBox();
            LayKhachHangVaoComboBox();
            LayGoiHostingVaoComboBox();
            LayTenMienVaoComboBox();

            // Gán danh sách tạm vào Grid
            dataGridView.DataSource = hoaDonChiTiet;

            if (id != 0) // Nếu là SỬA hóa đơn cũ
            {
                LoadDuLieuHoaDonCu();
            }
            else // Nếu là THÊM MỚI
            {
                // Reset giao diện
                numSoLuong.Value = 1;
                numSoNam.Value = 1;
                // Nếu ní có ô Ghi Chú thì mở dòng dưới ra:
                // txtGhiChu.Clear(); 
            }

            BatTatChucNang();

        }
        private void LoadDuLieuHoaDonCu()
        {
            var hd = context.HoaDon.Find(id);
            if (hd != null)
            {
                // Load thông tin chung
                cboKhachHang.SelectedValue = hd.KhachHangID;
                cboNhanVien.SelectedValue = hd.NhanVienID;
                // Nếu có txtGhiChu thì thêm: txtGhiChu.Text = hd.GhiChu;

                // Load chi tiết giỏ hàng
                var chiTiets = context.ChiTietHoaDon.Where(ct => ct.HoaDonID == id).ToList();

                hoaDonChiTiet.Clear();
                foreach (var r in chiTiets)
                {
                    // Phân biệt dòng này là Hosting hay Tên miền để gán tên cho đúng
                    string tenHienThi = "";
                    if (r.GoiHostingID != null)
                        tenHienThi = "Hosting: " + r.GoiHosting.TenGoi;
                    else if (r.TenMienID != null)
                        tenHienThi = "Tên miền: " + r.TenMien.TenDuoi;

                    hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                    {
                        ID = r.ID,
                        GoiHostingID = (int)r.GoiHostingID, // Ép kiểu Nullable
                        TenMienID = (int)r.TenMienID,       // Ép kiểu Nullable
                        TenGoiHosting = tenHienThi,
                        SoLuong = r.SoLuong,
                        SoNam = r.SoNam,
                        DonGia = r.DonGia
                    });
                }
                BatTatChucNang();
            }
        }

        private void btnXacNhanBan_Click(object sender, EventArgs e)
        {
            // RÀNG BUỘC 1: Bắt buộc phải chọn ít nhất 1 món
            if (cboGoiHosting.SelectedIndex == -1 && cboTenMien.SelectedIndex == -1)
            {
                MessageBox.Show("Ní phải chọn ít nhất 1 Gói Hosting hoặc 1 Tên Miền để thêm vào hóa đơn chứ!", "Nhắc nhở nhẹ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Đá văng ra, không chạy code bên dưới nữa
            }
            // 1. Thêm Hosting vào giỏ (nếu có chọn)
            if (cboGoiHosting.SelectedIndex != -1)
            {
                // Ràng buộc số lượng phải > 0
                if (numSoLuong.Value <= 0)
                {
                    MessageBox.Show("Số lượng gói Hosting phải lớn hơn 0 nha!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numSoLuong.Focus();
                    return;
                }
                hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                {
                    GoiHostingID = (int)cboGoiHosting.SelectedValue,
                    TenGoiHosting = "Hosting: " + cboGoiHosting.Text,
                    SoLuong = (int)numSoLuong.Value,
                    SoNam = (int)numSoNamGHT.Value, // Hosting tính số lượng, không tính số năm
                    DonGia = numDonGia.Value
                });
            }

            // 2. THÊM TÊN MIỀN (Đẩy vào biến TenMien)
            if (cboTenMien.SelectedIndex != -1)
            {
                if (numSoNam.Value <= 0) { MessageBox.Show("Số năm phải > 0!"); return; }

                hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                {
                    TenMienID = (int)cboTenMien.SelectedValue,
                    TenGoiHosting = "", // Cột Hosting để trống
                    TenMien = "TenMien: " + cboTenMien.Text, // Vô đúng cột Tên miền
                    SoLuong = 0,
                    SoNam = (int)numSoNam.Value,
                    DonGia = numDonGiaTM.Value // Chỗ này ní nhớ chỉnh lại để lấy giá từ TextBox nha
                });
            }

            // Xóa rỗng các ô chọn để tiếp tục bán món khác
            cboGoiHosting.SelectedIndex = -1;
            cboTenMien.SelectedIndex = -1;
            numSoLuong.Value = 1;
            numSoNam.Value = 1;
            numSoNamGHT.Value = 1;

            dataGridView.ResetBindings();
            BatTatChucNang();
        }
        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                var item = (DanhSachHoaDon_ChiTiet)dataGridView.CurrentRow.DataBoundItem;
                hoaDonChiTiet.Remove(item);
                // Không cần tính lại tổng vì ThanhTien nằm trong mỗi dòng rồi
                BatTatChucNang();
            }
            MessageBox.Show("Đã xóa sản phẩm khỏi hóa đơn!");
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            // RÀNG BUỘC 1: Giỏ hàng trống không cho lưu
            if (hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống bốc! Ní phải 'Xác nhận bán' ít nhất 1 món mới lưu được chứ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // RÀNG BUỘC 2: Bắt buộc chọn Nhân viên
            if (cboNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn Nhân Viên lập hóa đơn kìa ní ơi!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhanVien.Focus(); // Nhảy con trỏ chuột vô ô Nhân viên liền
                return;
            }

            // RÀNG BUỘC 3: Bắt buộc chọn Khách hàng
            if (cboKhachHang.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn Khách Hàng mua đồ kìa ní ơi!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhachHang.Focus();
                return;
            }
            if (hoaDonChiTiet.Count == 0) return;
            if (cboNhanVien.SelectedIndex == -1 || cboKhachHang.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn Nhân Viên hoặc Khách Hàng kìa!", "Thiếu thông tin");
                return;
            }

            using (var db = new QLHTDbContext())
            {
                HoaDon hd;
                if (id == 0) // NẾU LÀ THÊM MỚI
                {
                    hd = new HoaDon();
                    hd.NgayLap = DateTime.Now; // Lấy ngày giờ hiện tại
                    db.HoaDon.Add(hd);
                }
                else // NẾU LÀ SỬA HÓA ĐƠN CŨ
                {
                    hd = db.HoaDon.Find(id);

                    // Phải xóa sạch mấy món cũ trong giỏ hàng (ChiTietHoaDon) trước, lát add lại đồ mới sau
                    var chiTietCu = db.ChiTietHoaDon.Where(c => c.HoaDonID == id);
                    db.ChiTietHoaDon.RemoveRange(chiTietCu);
                }

                // Cập nhật thông tin chung
                hd.NhanVienID = (int)cboNhanVien.SelectedValue;
                hd.KhachHangID = (int)cboKhachHang.SelectedValue;
                hd.TongTien = (decimal)(double)hoaDonChiTiet.Sum(x => x.ThanhTien); // Cộng tổng tiền giỏ hàng

                // hd.GhiChu = txtGhiChu.Text; // Nếu ní có TextBox Ghi Chú thì mở dòng này ra

                db.SaveChanges(); // Lưu cái bảng Cha để nó tự đẻ ra ID (Nếu là thêm mới)

                // Duyệt qua từng món trong Giỏ hàng (Grid) để lưu xuống DB
                foreach (var item in hoaDonChiTiet)
                {
                    var ct = new ChiTietHoaDon
                    {
                        HoaDonID = hd.ID, // Lấy ID vừa đẻ ra ở trên ráp vô
                        GoiHostingID = item.GoiHostingID > 0 ? item.GoiHostingID : (int?)null,
                        TenMienID = item.TenMienID > 0 ? item.TenMienID : (int?)null,
                        SoLuong = item.SoLuong,
                        SoNam = item.SoNam,
                        DonGia = item.DonGia
                    };
                    db.ChiTietHoaDon.Add(ct);
                }

                db.SaveChanges(); // Chốt hạ
                id = hd.ID; // Cập nhật lại ID đề phòng người dùng bấm Lưu 2 lần liên tiếp

                MessageBox.Show("Đã lưu hóa đơn thành công rực rỡ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Grid đang trống, có gì đâu mà xuất bạn ơi!", "Thông báo");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "ChiTietDonHang.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("ChiTiet");

                    ws.Cell(1, 1).Value = "Dịch vụ";
                    ws.Cell(1, 2).Value = "Số lượng";
                    ws.Cell(1, 3).Value = "Số năm";
                    ws.Cell(1, 4).Value = "Đơn giá";
                    ws.Cell(1, 5).Value = "Thành tiền";

                    for (int i = 0; i < hoaDonChiTiet.Count; i++)
                    {
                        ws.Cell(i + 2, 1).Value = hoaDonChiTiet[i].TenGoiHosting;
                        ws.Cell(i + 2, 2).Value = hoaDonChiTiet[i].SoLuong;
                        ws.Cell(i + 2, 3).Value = hoaDonChiTiet[i].SoNam;
                        ws.Cell(i + 2, 4).Value = hoaDonChiTiet[i].DonGia;
                        ws.Cell(i + 2, 5).Value = hoaDonChiTiet[i].ThanhTien;
                    }

                    ws.Columns().AdjustToContents();
                    wb.SaveAs(sfd.FileName);
                    MessageBox.Show("Xuất file ngon lành rồi nhé!");
                }
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (var wb = new ClosedXML.Excel.XLWorkbook(ofd.FileName))
                    {
                        var sheet = wb.Worksheet(1);
                        var rows = sheet.RangeUsed().RowsUsed().Skip(1);
                        int count = 0;

                        foreach (var row in rows)
                        {
                            string tenTim = row.Cell(1).GetValue<string>()?.Trim();
                            // Nếu file Excel ní xuất ra có chữ "Hosting: " ở đầu thì phải cắt nó đi để tìm trong DB
                            string tenGoc = tenTim.Replace("Hosting: ", "").Trim();

                            var hosting = context.GoiHosting.FirstOrDefault(h => h.TenGoi == tenGoc);

                            if (hosting != null)
                            {
                                var item = new DanhSachHoaDon_ChiTiet
                                {
                                    GoiHostingID = hosting.ID,
                                    TenGoiHosting = "Hosting: " + hosting.TenGoi,
                                    SoLuong = row.Cell(2).GetValue<int>(),
                                    SoNam = row.Cell(3).GetValue<int>(),
                                    // CHỖ NÀY: Kiểm tra kỹ xem trong DB ní đặt là .Gia hay .DonGia
                                    DonGia = (decimal)hosting.DonGia
                                };
                                hoaDonChiTiet.Add(item);
                                count++;
                            }
                        }
                        // Ép Grid cập nhật lại từ BindingList
                        dataGridView.DataSource = null;
                        dataGridView.DataSource = hoaDonChiTiet;
                        BatTatChucNang();
                        MessageBox.Show("Đã nạp nhập thành công!");
                    }
                }
            }
        }
    }
}
