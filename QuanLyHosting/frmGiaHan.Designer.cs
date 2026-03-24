namespace QuanLyHosting
{
    partial class frmGiaHan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox2 = new GroupBox();
            dgvGiaHan = new DataGridView();
            colIDGiaHan = new DataGridViewTextBoxColumn();
            TenKhachHang = new DataGridViewTextBoxColumn();
            LoaiDichVu = new DataGridViewTextBoxColumn();
            TenDichVu = new DataGridViewTextBoxColumn();
            SoNam = new DataGridViewTextBoxColumn();
            SoTien = new DataGridViewTextBoxColumn();
            NgayHetHanMoi = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            numSoTien = new NumericUpDown();
            label7 = new Label();
            label6 = new Label();
            dtpNgayHetHanMoi = new DateTimePicker();
            numSoNam = new NumericUpDown();
            label4 = new Label();
            label2 = new Label();
            dtpNgayHetHanCu = new DateTimePicker();
            cboDoiTuong = new ComboBox();
            label5 = new Label();
            cboLoaiDichVu = new ComboBox();
            label1 = new Label();
            cboKhachHang = new ComboBox();
            label3 = new Label();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaHan).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoNam).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvGiaHan);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Location = new Point(0, 354);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1443, 600);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách Gia Hạn";
            // 
            // dgvGiaHan
            // 
            dgvGiaHan.AllowUserToAddRows = false;
            dgvGiaHan.AllowUserToDeleteRows = false;
            dgvGiaHan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaHan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaHan.Columns.AddRange(new DataGridViewColumn[] { colIDGiaHan, TenKhachHang, LoaiDichVu, TenDichVu, SoNam, SoTien, NgayHetHanMoi });
            dgvGiaHan.Dock = DockStyle.Fill;
            dgvGiaHan.Location = new Point(3, 23);
            dgvGiaHan.MultiSelect = false;
            dgvGiaHan.Name = "dgvGiaHan";
            dgvGiaHan.ReadOnly = true;
            dgvGiaHan.RowHeadersVisible = false;
            dgvGiaHan.RowHeadersWidth = 51;
            dgvGiaHan.Size = new Size(1437, 574);
            dgvGiaHan.TabIndex = 0;
            dgvGiaHan.CellClick += dgvGiaHan_CellClick;
            // 
            // colIDGiaHan
            // 
            colIDGiaHan.DataPropertyName = "ID";
            colIDGiaHan.FillWeight = 25.8920135F;
            colIDGiaHan.HeaderText = "ID";
            colIDGiaHan.MinimumWidth = 6;
            colIDGiaHan.Name = "colIDGiaHan";
            colIDGiaHan.ReadOnly = true;
            colIDGiaHan.Resizable = DataGridViewTriState.True;
            // 
            // TenKhachHang
            // 
            TenKhachHang.DataPropertyName = "TenKhachHang";
            TenKhachHang.HeaderText = "Tên Khách Hàng";
            TenKhachHang.MinimumWidth = 6;
            TenKhachHang.Name = "TenKhachHang";
            TenKhachHang.ReadOnly = true;
            // 
            // LoaiDichVu
            // 
            LoaiDichVu.DataPropertyName = "LoaiDichVu";
            LoaiDichVu.HeaderText = "Loại Dịch Vụ";
            LoaiDichVu.MinimumWidth = 6;
            LoaiDichVu.Name = "LoaiDichVu";
            LoaiDichVu.ReadOnly = true;
            // 
            // TenDichVu
            // 
            TenDichVu.DataPropertyName = "TenDichVu";
            TenDichVu.HeaderText = "Tên Dịch Vụ";
            TenDichVu.MinimumWidth = 6;
            TenDichVu.Name = "TenDichVu";
            TenDichVu.ReadOnly = true;
            // 
            // SoNam
            // 
            SoNam.DataPropertyName = "SoNam";
            SoNam.HeaderText = "Số Năm";
            SoNam.MinimumWidth = 6;
            SoNam.Name = "SoNam";
            SoNam.ReadOnly = true;
            // 
            // SoTien
            // 
            SoTien.DataPropertyName = "SoTien";
            SoTien.HeaderText = "Số Tiền ";
            SoTien.MinimumWidth = 6;
            SoTien.Name = "SoTien";
            SoTien.ReadOnly = true;
            // 
            // NgayHetHanMoi
            // 
            NgayHetHanMoi.DataPropertyName = "NgayHetHanMoi";
            NgayHetHanMoi.HeaderText = "Ngày Hết Hạn Mới";
            NgayHetHanMoi.MinimumWidth = 6;
            NgayHetHanMoi.Name = "NgayHetHanMoi";
            NgayHetHanMoi.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numSoTien);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(dtpNgayHetHanMoi);
            groupBox1.Controls.Add(numSoNam);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dtpNgayHetHanCu);
            groupBox1.Controls.Add(cboDoiTuong);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(cboLoaiDichVu);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1443, 354);
            groupBox1.TabIndex = 16;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin gia hạn";
            // 
            // numSoTien
            // 
            numSoTien.Location = new Point(918, 210);
            numSoTien.Maximum = new decimal(new int[] { 1410065408, 2, 0, 0 });
            numSoTien.Name = "numSoTien";
            numSoTien.Size = new Size(258, 27);
            numSoTien.TabIndex = 38;
            numSoTien.ThousandsSeparator = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F);
            label7.Location = new Point(724, 215);
            label7.Name = "label7";
            label7.Size = new Size(140, 22);
            label7.TabIndex = 37;
            label7.Text = "Số Tiền Thu (*):";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F);
            label6.Location = new Point(703, 156);
            label6.Name = "label6";
            label6.Size = new Size(199, 22);
            label6.TabIndex = 36;
            label6.Text = "Ngày Hết Hạn Mới (*) :";
            // 
            // dtpNgayHetHanMoi
            // 
            dtpNgayHetHanMoi.CustomFormat = "dd/MM/yyyy";
            dtpNgayHetHanMoi.Enabled = false;
            dtpNgayHetHanMoi.Format = DateTimePickerFormat.Custom;
            dtpNgayHetHanMoi.Location = new Point(918, 152);
            dtpNgayHetHanMoi.Name = "dtpNgayHetHanMoi";
            dtpNgayHetHanMoi.Size = new Size(198, 27);
            dtpNgayHetHanMoi.TabIndex = 35;
            // 
            // numSoNam
            // 
            numSoNam.Location = new Point(918, 102);
            numSoNam.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoNam.Name = "numSoNam";
            numSoNam.Size = new Size(258, 27);
            numSoNam.TabIndex = 34;
            numSoNam.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numSoNam.ValueChanged += numSoNam_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F);
            label4.Location = new Point(724, 107);
            label4.Name = "label4";
            label4.Size = new Size(178, 22);
            label4.TabIndex = 33;
            label4.Text = "Số Năm Gia Hạn (*):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.Location = new Point(715, 59);
            label2.Name = "label2";
            label2.Size = new Size(187, 22);
            label2.TabIndex = 32;
            label2.Text = "Ngày Hết Hạn Cũ (*) :";
            // 
            // dtpNgayHetHanCu
            // 
            dtpNgayHetHanCu.CustomFormat = "dd/MM/yyyy";
            dtpNgayHetHanCu.Enabled = false;
            dtpNgayHetHanCu.Format = DateTimePickerFormat.Custom;
            dtpNgayHetHanCu.Location = new Point(918, 55);
            dtpNgayHetHanCu.Name = "dtpNgayHetHanCu";
            dtpNgayHetHanCu.Size = new Size(198, 27);
            dtpNgayHetHanCu.TabIndex = 31;
            dtpNgayHetHanCu.ValueChanged += dtpNgayHetHan_ValueChanged;
            // 
            // cboDoiTuong
            // 
            cboDoiTuong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoiTuong.FormattingEnabled = true;
            cboDoiTuong.Location = new Point(192, 209);
            cboDoiTuong.Name = "cboDoiTuong";
            cboDoiTuong.Size = new Size(371, 28);
            cboDoiTuong.TabIndex = 30;
            cboDoiTuong.SelectedIndexChanged += cboDoiTuong_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F);
            label5.Location = new Point(22, 215);
            label5.Name = "label5";
            label5.Size = new Size(149, 22);
            label5.TabIndex = 29;
            label5.Text = "Tên Dịch Vụ (*) :";
            // 
            // cboLoaiDichVu
            // 
            cboLoaiDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDichVu.FormattingEnabled = true;
            cboLoaiDichVu.Location = new Point(192, 136);
            cboLoaiDichVu.Name = "cboLoaiDichVu";
            cboLoaiDichVu.Size = new Size(371, 28);
            cboLoaiDichVu.TabIndex = 28;
            cboLoaiDichVu.SelectedIndexChanged += cboLoaiDichVu_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(22, 142);
            label1.Name = "label1";
            label1.Size = new Size(155, 22);
            label1.TabIndex = 27;
            label1.Text = "Loại Dịch Vụ (*) :";
            // 
            // cboKhachHang
            // 
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(192, 53);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(371, 28);
            cboKhachHang.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(22, 59);
            label3.Name = "label3";
            label3.Size = new Size(145, 22);
            label3.TabIndex = 13;
            label3.Text = "Khách Hàng (*) :";
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.LightGray;
            btnXuat.Font = new Font("Times New Roman", 12F);
            btnXuat.Location = new Point(1035, 283);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(112, 41);
            btnXuat.TabIndex = 10;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.LightGray;
            btnNhap.Font = new Font("Times New Roman", 12F);
            btnNhap.Location = new Point(1171, 283);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(112, 41);
            btnNhap.TabIndex = 9;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.LightGray;
            btnTimKiem.Font = new Font("Times New Roman", 12F);
            btnTimKiem.Location = new Point(889, 283);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(112, 41);
            btnTimKiem.TabIndex = 8;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.LightGray;
            btnThoat.Font = new Font("Times New Roman", 12F);
            btnThoat.Location = new Point(754, 283);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(112, 41);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.LightGray;
            btnHuyBo.Font = new Font("Times New Roman", 12F);
            btnHuyBo.Location = new Point(620, 283);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(112, 41);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.LightGray;
            btnLuu.Font = new Font("Times New Roman", 12F);
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(489, 283);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 41);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LightGray;
            btnXoa.Font = new Font("Times New Roman", 12F);
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(358, 283);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 41);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.LightGray;
            btnSua.Font = new Font("Times New Roman", 12F);
            btnSua.Location = new Point(226, 283);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 41);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.LightGray;
            btnThem.Font = new Font("Times New Roman", 12F);
            btnThem.Location = new Point(92, 283);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 41);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // frmGiaHan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 930);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmGiaHan";
            Text = "Gia Hạn";
            Load += frmGiaHan_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGiaHan).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTien).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoNam).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvGiaHan;
        private GroupBox groupBox1;
        private ComboBox cboDoiTuong;
        private Label label5;
        private ComboBox cboLoaiDichVu;
        private Label label1;
        private ComboBox cboKhachHang;
        private Label label3;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label2;
        private DateTimePicker dtpNgayHetHanCu;
        private NumericUpDown numSoNam;
        private Label label4;
        private Label label6;
        private DateTimePicker dtpNgayHetHanMoi;
        private NumericUpDown numSoTien;
        private Label label7;
        private DataGridViewTextBoxColumn colIDGiaHan;
        private DataGridViewTextBoxColumn TenKhachHang;
        private DataGridViewTextBoxColumn LoaiDichVu;
        private DataGridViewTextBoxColumn TenDichVu;
        private DataGridViewTextBoxColumn SoNam;
        private DataGridViewTextBoxColumn SoTien;
        private DataGridViewTextBoxColumn NgayHetHanMoi;
    }
}