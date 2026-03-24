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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void thôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        QLHTDbContext context = new QLHTDbContext(); // Khởi tạo DB
        frmDangNhap dangNhap = null; // Form đăng nhập
        string hoVaTenNhanVien = "";
        public void ChuaDangNhap()
        {
            // Mở nút Đăng nhập, Khóa nút Đăng xuất
            mnuDangNhap.Visible = true; //(Nếu ní có tạo nút Đăng nhập trên menu)
            mnuDangXuat.Visible = true;

            // KHÓA SẠCH CÁC MENU QUẢN LÝ
            mnuLoaiHosting.Enabled = false;
            mnuNhaCungCap.Enabled = false;
            mnuGoiHosting.Enabled = false;
            mnuTenMien.Enabled = false;
            mnuWebsite.Enabled = false;
            mnuGiaHan.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuHoaDon.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập."; // In xuống góc dưới
        }
        public void QuyenQuanLy()
        {
            // Quản lý thì được xài HẾT, sáng đèn toàn bộ!
            mnuDangNhap.Visible = true;
            mnuDangXuat.Visible = true;

            mnuLoaiHosting.Enabled = true;
            mnuNhaCungCap.Enabled = true;
            mnuGoiHosting.Enabled = true;
            mnuTenMien.Enabled = true;
            mnuWebsite.Enabled = true;
            mnuGiaHan.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true; // Quản lý mới được coi Nhân viên
            mnuHoaDon.Enabled = true;

            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            // Nhân viên thì bị khóa bớt mấy cái nhạy cảm
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;

            mnuKhachHang.Enabled = true;
            mnuGiaHan.Enabled = true;
            mnuHoaDon.Enabled = true;

            // Khóa mấy cái quan trọng của sếp
            mnuLoaiHosting.Enabled = false;
            mnuNhaCungCap.Enabled = false;
            mnuNhanVien.Enabled = false; // Nhân viên không được quản lý nhân viên khác

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void MoFormCon(Type typeForm)
        {
            // Quét xem form đó mở chưa, mở rồi thì lôi lên mặt tiền
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == typeForm)
                {
                    f.Activate();
                    return;
                }
            }
            // Chưa mở thì đẻ ra cái mới, nhận frmMain làm Mẹ rồi trình làng
            Form fMoi = (Form)Activator.CreateInstance(typeForm);
            fMoi.MdiParent = this;
            fMoi.Show();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuLoaiHosting_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmLoaiHosting));
        }

        private void mnuNhaCungCap_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmNhanCungCap));
        }

        private void mnuGoiHosting_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmGoiHosting));
        }

        private void mnuTenMien_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmTenMien));
        }

        private void mnuWebsite_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmWebsite));
        }

        private void mnuGiaHan_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmGiaHan));
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmKhachHang));
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmNhanVien));
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            MoFormCon(typeof(frmHoaDon));
        }
        private void DangNhap()
        {
        LamLai: // Điểm neo để quay lại nếu nhập sai (Theo đúng chuẩn tài liệu của ní)
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                // Lấy dữ liệu từ form Đăng nhập (Vì ní đã set Public rồi nên lấy được)
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;

                // Kiểm tra rỗng
                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Ní chưa nhập Tên đăng nhập kìa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Quên nhập Mật khẩu rồi ní ơi!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    // Lục trong CSDL xem có ông nhân viên nào tên này không
                    var nv = context.NhanVien.Where(n => n.TenDangNhap == tenDangNhap).FirstOrDefault();

                    if (nv == null)
                    {
                        MessageBox.Show("Tên đăng nhập không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BCrypt.Net.BCrypt.Verify(matKhau, nv.MatKhau))
                        {
                            hoVaTenNhanVien = nv.HoVaTen; // Lấy tên thật in ra màn hình

                            // Phân quyền
                            if (nv.QuyenHan == 1)
                                QuyenQuanLy();
                            else
                                QuyenNhanVien();
                            MessageBox.Show($"Chào mừng {hoVaTenNhanVien} đã đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu sai bét rồi ní!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
            else // NẾU BẤM NÚT HỦY BỎ
            {
                ChuaDangNhap(); // Trở về trạng thái khóa toàn tập
            }
        }
        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            // Hỏi xác nhận cho chắc cú
            DialogResult kq = MessageBox.Show("Ní có chắc chắn muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                // Đóng hết các cửa sổ con đang mở
                foreach (Form child in MdiChildren)
                {
                    child.Close();
                }

                ChuaDangNhap(); // Trả giao diện về trạng thái khóa

                // Báo thành công
                MessageBox.Show("Đã đăng xuất an toàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DangNhap(); // Văng cái form đăng nhập lên lại bắt đăng nhập người khác
            }
        }
    }
}
