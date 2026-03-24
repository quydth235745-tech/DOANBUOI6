using DocumentFormat.OpenXml.InkML;
using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;
using System.Runtime.CompilerServices;
using ClosedXML.Excel;

namespace QuanLyHosting
{
    public partial class frmWebsite : Form
    {
        public frmWebsite()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        int id; // Lấy mã hóa đơn (dùng cho Sửa và Xóa)
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();
        private void LoadGridWebsite()
        {
            dgvWebsite.AutoGenerateColumns = false;
            var dsWebsite = context.Website.Select(w => new
            {
                ID = w.ID,
                IP_Server = w.IP_Server,

                // Lấy tên Khách hàng từ bảng KhachHang (nếu lỡ không có thì báo "Chưa có")
                TenKhachHang = w.KhachHang != null ? w.KhachHang.HoVaTen : "Chưa có",

                TenWebsite = w.TenMienCuaKhach,

                // Lấy tên gói từ bảng GoiHosting
                TenGoi = w.GoiHosting != null ? w.GoiHosting.TenGoi : "Chưa chọn gói",

                NgayHetHan = w.NgayHetHan,
                TrangThai = w.TrangThai
            }).ToList();

            // Gán danh sách vừa gom được vào cho cái DataGridView
            dgvWebsite.DataSource = dsWebsite;
        }

        private void dgvWebsite_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvWebsite.AutoGenerateColumns = false;

            if (e.RowIndex >= 0) // Kiểm tra có click đúng dòng dữ liệu không
            {
                // Lấy ID từ cột ID của dòng đang click
                id = Convert.ToInt32(dgvWebsite.Rows[e.RowIndex].Cells["colIDWebsite"].Value);

                // Tìm website trong CSDL
                var web = context.Website.Find(id);
                if (web != null)
                {
                    // Bắn dữ liệu ngược lên mấy ô Textbox, ComboBox
                    txtTenWebsite.Text = web.TenMienCuaKhach;
                    txtIPServer.Text = web.IP_Server;
                    cboKhachHang.SelectedValue = web.KhachHangID;
                    cboGoiHosting.SelectedValue = web.GoiHostingID;
                    cboTrangThai.Text = web.TrangThai;

                    if (web.NgayHetHan.HasValue)
                        dtpNgayHetHan.Value = web.NgayHetHan.Value;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Dọn dẹp sạch sẽ rác cũ trên các ô nhập liệu
            txtTenWebsite.Clear();
            txtIPServer.Clear();
            cboKhachHang.SelectedIndex = -1; // Trống người mua
            cboGoiHosting.SelectedIndex = -1;    // Trống gói
            cboTrangThai.SelectedIndex = 0;  // Mặc định là Hoạt động
            dtpNgayHetHan.Value = DateTime.Now.AddYears(1); // Mặc định mua 1 năm

            // 2. Ép cái ID về 0 để phần mềm hiểu là "Tui đang muốn THÊM MỚI, không phải sửa"
            id = 0;

            // 3. QUAN TRỌNG NHẤT: Mở khóa các ô nhập liệu và sáng nút Lưu lên
            BatTatChucNang(true);

            // 4. Đưa con trỏ chuột nhấp nháy vào ô Tên Website để người dùng gõ luôn cho tiện
            txtTenWebsite.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem biến colIDWebsite có lớn hơn 0 không (tức là đã click chọn 1 dòng dưới lưới chưa)
            if (id > 0)
            {
                // Gọi hàm bật chức năng: Mở khóa các ô TextBox, ComboBox và sáng nút Lưu lên
                BatTatChucNang(true);

                // Đưa con trỏ chuột nhấp nháy vào ô Tên Website cho người dùng gõ luôn
                txtTenWebsite.Focus();
            }
            else
            {
                // Nếu chưa chọn dòng nào mà đòi bấm Sửa thì chửi nó liền 😂
                MessageBox.Show("Ní phải chọn một Website dưới danh sách rồi mới bấm Sửa được nha!", "Nhắc nhở nhẹ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenWebsite.Text))
            {
                MessageBox.Show("Ní chưa nhập tên Website kìa!", "Thiếu thông tin");
                return;
            }

            if (id == 0)
            {
                // THÊM MỚI
                Website webMoi = new Website();
                webMoi.TenMienCuaKhach = txtTenWebsite.Text;
                webMoi.IP_Server = txtIPServer.Text;
                webMoi.KhachHangID = (int)cboKhachHang.SelectedValue;
                webMoi.GoiHostingID = (int)cboGoiHosting.SelectedValue;
                webMoi.TrangThai = cboTrangThai.Text;
                webMoi.NgayHetHan = dtpNgayHetHan.Value;

                context.Website.Add(webMoi);
                MessageBox.Show("Đã thêm Website thành công!");
            }
            else
            {
                // CẬP NHẬT (SỬA)
                var webCu = context.Website.Find(id);
                if (webCu != null)
                {
                    webCu.TenMienCuaKhach = txtTenWebsite.Text;
                    webCu.IP_Server = txtIPServer.Text;
                    webCu.KhachHangID = (int)cboKhachHang.SelectedValue;
                    webCu.GoiHostingID = (int)cboGoiHosting.SelectedValue;
                    webCu.TrangThai = cboTrangThai.Text;
                    webCu.NgayHetHan = dtpNgayHetHan.Value;
                    MessageBox.Show("Cập nhật Website thành công!");
                }
            }

            context.SaveChanges(); // Lưu xuống DB
            LoadGridWebsite();
            BatTatChucNang(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id > 0)
            {
                if (MessageBox.Show("Xóa website này luôn hả ní?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var web = context.Website.Find(id);
                    context.Website.Remove(web);
                    context.SaveChanges();

                    MessageBox.Show("Đã xóa xong!");
                    LoadGridWebsite();
                    btnThem_Click(null, null); // Gọi lại nút thêm để xóa trắng mấy ô nhập liệu
                }
            }
            else
            {
                MessageBox.Show("Ní chọn một dòng ở dưới lưới rồi mới xóa được chứ!");
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmWebsite_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "DanhSachWebsite.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        DataTable table = new DataTable();
                        // Tạo các cột cho file Excel
                        table.Columns.Add("ID", typeof(int));
                        table.Columns.Add("Tên Website", typeof(string));
                        table.Columns.Add("IP Server", typeof(string));
                        table.Columns.Add("Khách Hàng", typeof(string));
                        table.Columns.Add("Gói Hosting", typeof(string));
                        table.Columns.Add("Ngày Hết Hạn", typeof(string));
                        table.Columns.Add("Trạng Thái", typeof(string));

                        // Lấy dữ liệu y chang như lúc nạp lên lưới
                        var dsWebsite = context.Website.Select(w => new
                        {
                            ID = w.ID,
                            TenWebsite = w.TenMienCuaKhach,
                            IP_Server = w.IP_Server,
                            KhachHang = w.KhachHang != null ? w.KhachHang.HoVaTen : "Chưa có",
                            GoiHosting = w.GoiHosting != null ? w.GoiHosting.TenGoi : "Chưa chọn gói",
                            NgayHetHan = w.NgayHetHan,
                            TrangThai = w.TrangThai
                        }).ToList();

                        // Đổ dữ liệu vào DataTable
                        foreach (var w in dsWebsite)
                        {
                            string ngayHH = w.NgayHetHan.HasValue ? w.NgayHetHan.Value.ToString("dd/MM/yyyy") : "";
                            table.Rows.Add(w.ID, w.TenWebsite, w.IP_Server, w.KhachHang, w.GoiHosting, ngayHH, w.TrangThai);
                        }

                        // Dùng ClosedXML lưu ra file
                        using (var wb = new XLWorkbook())
                        {
                            wb.Worksheets.Add(table, "Website").Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất danh sách Website ra Excel thành công rực rỡ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file: " + ex.Message, "Báo lỗi");
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (var wb = new XLWorkbook(ofd.FileName))
                        {
                            // Lấy sheet đầu tiên, bỏ qua dòng tiêu đề (dòng 1)
                            var rows = wb.Worksheet(1).RangeUsed().RowsUsed().Skip(1);
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    // Cột 2 là Tên Web (Cột 1 là ID mình không quan tâm)
                                    string tenWeb = row.Cell(2).GetValue<string>()?.Trim();
                                    if (string.IsNullOrEmpty(tenWeb)) continue;

                                    // Lấy các dữ liệu khác
                                    string ipServer = row.Cell(3).GetValue<string>()?.Trim();
                                    string tenKH = row.Cell(4).GetValue<string>()?.Trim();
                                    string tenGoi = row.Cell(5).GetValue<string>()?.Trim();

                                    // Xử lý ngày tháng
                                    DateTime? ngayHH = null;
                                    if (row.Cell(6).TryGetValue<DateTime>(out DateTime d))
                                        ngayHH = d;

                                    string trangThai = row.Cell(7).GetValue<string>()?.Trim();

                                    // 1. Dò tìm ID Khách Hàng từ Tên
                                    var kh = context.KhachHang.FirstOrDefault(k => k.HoVaTen == tenKH);
                                    int idKH = kh != null ? kh.ID : context.KhachHang.First().ID; // Không thấy thì lấy ông đầu tiên

                                    // 2. Dò tìm ID Gói Hosting từ Tên Gói
                                    var goi = context.GoiHosting.FirstOrDefault(g => g.TenGoi == tenGoi);
                                    int idGoi = goi != null ? goi.ID : context.GoiHosting.First().ID; // Không thấy thì lấy gói đầu tiên

                                    // Kiểm tra xem tên Website này đã có trong DB chưa, chưa có thì mới Thêm
                                    if (!context.Website.Any(w => w.TenMienCuaKhach == tenWeb))
                                    {
                                        Website webMoi = new Website();
                                        webMoi.TenMienCuaKhach = tenWeb;
                                        webMoi.IP_Server = ipServer;
                                        webMoi.KhachHangID = idKH;
                                        webMoi.GoiHostingID = idGoi;
                                        webMoi.NgayHetHan = ngayHH ?? DateTime.Now.AddYears(1);
                                        webMoi.TrangThai = string.IsNullOrEmpty(trangThai) ? "Hoạt động" : trangThai;

                                        context.Website.Add(webMoi);
                                        count++;
                                    }
                                }
                                catch { continue; } // Dòng nào lỗi thì bỏ qua đọc tiếp dòng khác
                            }

                            context.SaveChanges();
                            LoadGridWebsite(); // Nạp lại lưới
                            MessageBox.Show($"Đã nhập thành công {count} Website mới từ Excel!", "Thành công");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file Excel: " + ex.Message, "Báo lỗi");
            }
        }

        private void frmWebsite_Load(object sender, EventArgs e)
        {
            // 1. Nạp dữ liệu vào ComboBox Khách Hàng
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.DisplayMember = "HoVaTen"; // Cột muốn hiện lên
            cboKhachHang.ValueMember = "ID";        // Cột giấu chìm bên dưới
            cboKhachHang.SelectedIndex = -1;        // Mới mở lên thì để trống chưa chọn ai

            // 2. Nạp dữ liệu vào ComboBox Gói Hosting (Lưu ý: Ní đặt tên là cboTenGoi)
            cboGoiHosting.DataSource = context.GoiHosting.ToList();
            cboGoiHosting.DisplayMember = "TenGoi";
            cboGoiHosting.ValueMember = "ID";
            cboGoiHosting.SelectedIndex = -1;           // Mới mở lên cũng để trống

            // 3. Thiết lập danh sách cho ComboBox Trạng thái
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Hoạt động");
            cboTrangThai.Items.Add("Tạm khóa");
            cboTrangThai.Items.Add("Hết hạn");
            cboTrangThai.SelectedIndex = 0;         // Mặc định chọn chữ "Hoạt động"

            // 4. Gọi hàm hiển thị dữ liệu lên DataGridView (Cái hàm lúc nãy tui mới viết cho ní)
            LoadGridWebsite();

            // 5. Khóa các ô nhập liệu và nút Lưu lại (Chỉ cho phép xem)
            BatTatChucNang(false);
        }
        private void BatTatChucNang(bool dangCapNhat)
        {
            // 1. Bật/Tắt các ô nhập liệu (TextBox, ComboBox, DateTimePicker)
            txtTenWebsite.Enabled = dangCapNhat;
            txtIPServer.Enabled = dangCapNhat;
            cboKhachHang.Enabled = dangCapNhat;
            cboGoiHosting.Enabled = dangCapNhat;
            cboTrangThai.Enabled = dangCapNhat;
            dtpNgayHetHan.Enabled = dangCapNhat;

            // 2. Bật/Tắt các nút bấm
            // Nếu đang Cập nhật (Thêm/Sửa) thì chỉ sáng nút Lưu, mấy nút khác mờ đi
            btnLuu.Enabled = dangCapNhat;

            // Ngược lại, nếu không cập nhật thì sáng nút Thêm, Sửa, Xóa
            btnThem.Enabled = !dangCapNhat;
            btnSua.Enabled = !dangCapNhat;
            btnXoa.Enabled = !dangCapNhat;
        }
    }
}
