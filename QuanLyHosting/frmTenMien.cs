using DocumentFormat.OpenXml.InkML;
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
    public partial class frmTenMien : Form
    {
        public frmTenMien()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        int id = 0;

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        // 2. HÀM LOAD DỮ LIỆU LÊN LƯỚI
        private void LoadGridTenMien()
        {
            dgvTenMien.AutoGenerateColumns = false; // Chặn đẻ thêm cột bậy bạ
            
        }

        private void BatTatChucNang(bool dangCapNhat)
        {
            txtTenMien.Enabled = dangCapNhat;
            cboNhaCungCap.Enabled = dangCapNhat;
            numDonGia.Enabled = dangCapNhat;
            numSoNam.Enabled = dangCapNhat;

            btnLuu.Enabled = dangCapNhat;
            btnThem.Enabled = !dangCapNhat;
            btnSua.Enabled = !dangCapNhat;
            btnXoa.Enabled = !dangCapNhat;
        }
        private void frmTenMien_Load(object sender, EventArgs e)
        {
            // Lưu ý: Nếu DbSet của ní tên là NhaCungCap (không có 's') thì xóa chữ 's' đi nha
            cboNhaCungCap.DataSource = context.NhaCungCap.ToList();
            cboNhaCungCap.DisplayMember = "TenNhaCungCap"; // Cột muốn hiện lên giao diện
            cboNhaCungCap.ValueMember = "ID";              // Cột ID giấu ngầm để lưu Khóa Ngoại
            cboNhaCungCap.SelectedIndex = -1;              // Mới mở lên để trống

            LoadTenMien();
            BatTatChucNang(false);
        }
        private void LoadTenMien()
        {
            dgvTenMien.AutoGenerateColumns = false;

            var dsTenMien = context.TenMien.Select(t => new
            {
                ID = t.ID,
                TenMien = t.TenDuoi, // Cột này ní đặt là TenDuoi trong Class
                DonGia = t.DonGia,
                SoNam = t.SoNam,
                // Chọc sang bảng NhaCungCap để lôi cái tên ra
                NhaCungCap = t.NhaCungCap != null ? t.NhaCungCap.TenNhaCungCap : "Chưa có"
            }).ToList();

            dgvTenMien.DataSource = dsTenMien;
        }

        private void dgvTenMien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvTenMien.Rows[e.RowIndex].Cells[0].Value);

                var tm = context.TenMien.Find(id);
                if (tm != null)
                {
                    txtTenMien.Text = tm.TenDuoi;
                    numDonGia.Value = tm.DonGia;
                    numSoNam.Value = tm.SoNam;

                    // Gán ID để ComboBox tự động nhảy đúng tên Nhà Cung Cấp
                    cboNhaCungCap.SelectedValue = tm.NhaCungCapID;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenMien.Clear();
            cboNhaCungCap.SelectedIndex = -1;
            numDonGia.Value = 0;
            numSoNam.Value = 1;

            id = 0;
            BatTatChucNang(true);
            txtTenMien.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenMien.Text) || cboNhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Nhập đủ Tên miền và chọn Nhà cung cấp nha ní!", "Nhắc nhở");
                return;
            }

            if (id == 0) // THÊM MỚI
            {
                TenMien tmMoi = new TenMien();
                tmMoi.TenDuoi = txtTenMien.Text;
                tmMoi.DonGia = numDonGia.Value;
                tmMoi.SoNam = Convert.ToInt32(numSoNam.Value);
                tmMoi.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;

                context.TenMien.Add(tmMoi);
                MessageBox.Show("Thêm tên miền thành công!");
            }
            else // SỬA
            {
                var tmCu = context.TenMien.Find(id);
                if (tmCu != null)
                {
                    tmCu.TenDuoi = txtTenMien.Text;
                    tmCu.DonGia = numDonGia.Value;
                    tmCu.SoNam = Convert.ToInt32(numSoNam.Value);
                    tmCu.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;

                    MessageBox.Show("Cập nhật thành công!");
                }
            }

            context.SaveChanges();
            LoadTenMien();
            BatTatChucNang(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id > 0)
            {
                if (MessageBox.Show("Xóa tên miền này luôn hả ní?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var tm = context.TenMien.Find(id);
                    if (tm != null)
                    {
                        context.TenMien.Remove(tm);
                        context.SaveChanges();
                        MessageBox.Show("Đã xóa xong!");

                        LoadGridTenMien();
                        btnHuyBo_Click(null, null);
                    }
                }
            }
            else
            {
                MessageBox.Show("Chọn một dòng dưới lưới rồi mới xóa được ní ơi!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (id > 0)
            {
                BatTatChucNang(true);
                txtTenMien.Focus();
            }
            else
            {
                MessageBox.Show("Ní phải chọn một tên miền dưới lưới để sửa nha!");
            }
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

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmTenMien_Load(sender, e);
        }
    }
}
