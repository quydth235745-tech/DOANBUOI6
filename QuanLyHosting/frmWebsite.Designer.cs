namespace QuanLyHosting
{
    partial class frmWebsite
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
            dgvWebsite = new DataGridView();
            groupBox1 = new GroupBox();
            txtIPServer = new TextBox();
            label6 = new Label();
            label2 = new Label();
            dtpNgayHetHan = new DateTimePicker();
            cboTrangThai = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            cboKhachHang = new ComboBox();
            cboGoiHosting = new ComboBox();
            txtTenWebsite = new TextBox();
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
            label1 = new Label();
            colIDWebsite = new DataGridViewTextBoxColumn();
            IP_Server = new DataGridViewTextBoxColumn();
            TenKhachHang = new DataGridViewTextBoxColumn();
            TenWebsite = new DataGridViewTextBoxColumn();
            TenGoi = new DataGridViewTextBoxColumn();
            NgayHetHan = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWebsite).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvWebsite);
            groupBox2.Dock = DockStyle.Top;
            groupBox2.Location = new Point(0, 338);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1443, 600);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách Website";
            // 
            // dgvWebsite
            // 
            dgvWebsite.AllowUserToAddRows = false;
            dgvWebsite.AllowUserToDeleteRows = false;
            dgvWebsite.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWebsite.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWebsite.Columns.AddRange(new DataGridViewColumn[] { colIDWebsite, IP_Server, TenKhachHang, TenWebsite, TenGoi, NgayHetHan, TrangThai });
            dgvWebsite.Dock = DockStyle.Fill;
            dgvWebsite.Location = new Point(3, 23);
            dgvWebsite.MultiSelect = false;
            dgvWebsite.Name = "dgvWebsite";
            dgvWebsite.RowHeadersVisible = false;
            dgvWebsite.RowHeadersWidth = 51;
            dgvWebsite.Size = new Size(1437, 574);
            dgvWebsite.TabIndex = 0;
            dgvWebsite.CellClick += dgvWebsite_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtIPServer);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dtpNgayHetHan);
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(cboGoiHosting);
            groupBox1.Controls.Add(txtTenWebsite);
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
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1443, 338);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin Website";
            // 
            // txtIPServer
            // 
            txtIPServer.Font = new Font("Times New Roman", 12F);
            txtIPServer.Location = new Point(171, 187);
            txtIPServer.Multiline = true;
            txtIPServer.Name = "txtIPServer";
            txtIPServer.Size = new Size(371, 34);
            txtIPServer.TabIndex = 30;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F);
            label6.Location = new Point(12, 199);
            label6.Name = "label6";
            label6.Size = new Size(118, 22);
            label6.TabIndex = 29;
            label6.Text = "IP Server (*):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.Location = new Point(895, 203);
            label2.Name = "label2";
            label2.Size = new Size(150, 22);
            label2.TabIndex = 28;
            label2.Text = "Ngày hết hạn (*) :";
            // 
            // dtpNgayHetHan
            // 
            dtpNgayHetHan.CustomFormat = "dd/MM/yyyy";
            dtpNgayHetHan.Format = DateTimePickerFormat.Custom;
            dtpNgayHetHan.Location = new Point(1066, 198);
            dtpNgayHetHan.Name = "dtpNgayHetHan";
            dtpNgayHetHan.Size = new Size(198, 27);
            dtpNgayHetHan.TabIndex = 27;
            // 
            // cboTrangThai
            // 
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(1066, 117);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(371, 28);
            cboTrangThai.TabIndex = 26;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F);
            label5.Location = new Point(910, 117);
            label5.Name = "label5";
            label5.Size = new Size(135, 22);
            label5.TabIndex = 25;
            label5.Text = "Trạng Thái (*) :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F);
            label4.Location = new Point(870, 46);
            label4.Name = "label4";
            label4.Size = new Size(175, 22);
            label4.TabIndex = 24;
            label4.Text = "Tên Khách Hàng (*):";
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(1066, 44);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(371, 28);
            cboKhachHang.TabIndex = 23;
            // 
            // cboGoiHosting
            // 
            cboGoiHosting.FormattingEnabled = true;
            cboGoiHosting.Location = new Point(170, 113);
            cboGoiHosting.Name = "cboGoiHosting";
            cboGoiHosting.Size = new Size(371, 28);
            cboGoiHosting.TabIndex = 22;
            // 
            // txtTenWebsite
            // 
            txtTenWebsite.Font = new Font("Times New Roman", 12F);
            txtTenWebsite.Location = new Point(170, 34);
            txtTenWebsite.Multiline = true;
            txtTenWebsite.Name = "txtTenWebsite";
            txtTenWebsite.Size = new Size(371, 34);
            txtTenWebsite.TabIndex = 21;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(11, 113);
            label3.Name = "label3";
            label3.Size = new Size(114, 22);
            label3.TabIndex = 13;
            label3.Text = "Tên Gói (*) :";
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.LightGray;
            btnXuat.Font = new Font("Times New Roman", 12F);
            btnXuat.Location = new Point(1152, 265);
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
            btnNhap.Location = new Point(1303, 265);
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
            btnTimKiem.Location = new Point(1002, 265);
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
            btnThoat.Location = new Point(860, 265);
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
            btnHuyBo.Location = new Point(722, 265);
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
            btnLuu.Location = new Point(582, 265);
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
            btnXoa.Location = new Point(430, 265);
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
            btnSua.Location = new Point(263, 265);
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
            btnThem.Location = new Point(86, 265);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 41);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(11, 46);
            label1.Name = "label1";
            label1.Size = new Size(142, 22);
            label1.TabIndex = 0;
            label1.Text = "Tên Website (*):";
            // 
            // colIDWebsite
            // 
            colIDWebsite.DataPropertyName = "ID";
            colIDWebsite.FillWeight = 25.8920135F;
            colIDWebsite.HeaderText = "ID";
            colIDWebsite.MinimumWidth = 6;
            colIDWebsite.Name = "colIDWebsite";
            colIDWebsite.Resizable = DataGridViewTriState.True;
            // 
            // IP_Server
            // 
            IP_Server.DataPropertyName = "IP_Server";
            IP_Server.HeaderText = "IP Server";
            IP_Server.MinimumWidth = 6;
            IP_Server.Name = "IP_Server";
            // 
            // TenKhachHang
            // 
            TenKhachHang.DataPropertyName = "TenKhachHang";
            TenKhachHang.FillWeight = 107.59285F;
            TenKhachHang.HeaderText = "Tên Khách Hàng";
            TenKhachHang.MinimumWidth = 6;
            TenKhachHang.Name = "TenKhachHang";
            // 
            // TenWebsite
            // 
            TenWebsite.DataPropertyName = "TenWebsite";
            TenWebsite.FillWeight = 107.59285F;
            TenWebsite.HeaderText = "Tên Website";
            TenWebsite.MinimumWidth = 6;
            TenWebsite.Name = "TenWebsite";
            // 
            // TenGoi
            // 
            TenGoi.DataPropertyName = "TenGoi";
            TenGoi.FillWeight = 135.5101F;
            TenGoi.HeaderText = "Tên Gói";
            TenGoi.MinimumWidth = 6;
            TenGoi.Name = "TenGoi";
            // 
            // NgayHetHan
            // 
            NgayHetHan.DataPropertyName = "NgayHetHan";
            NgayHetHan.HeaderText = "Ngày hết hạn";
            NgayHetHan.MinimumWidth = 6;
            NgayHetHan.Name = "NgayHetHan";
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.FillWeight = 107.59285F;
            TrangThai.HeaderText = "Trang Thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            // 
            // frmWebsite
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 930);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmWebsite";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WebSite";
            WindowState = FormWindowState.Maximized;
            Load += frmWebsite_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWebsite).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvWebsite;
        private GroupBox groupBox1;
        private ComboBox cboTrangThai;
        private Label label5;
        private Label label4;
        private ComboBox cboKhachHang;
        private ComboBox cboGoiHosting;
        private TextBox txtTenWebsite;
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
        private Label label1;
        private TextBox txtIPServer;
        private Label label6;
        private Label label2;
        private DateTimePicker dtpNgayHetHan;
        private DataGridViewTextBoxColumn colIDWebsite;
        private DataGridViewTextBoxColumn IP_Server;
        private DataGridViewTextBoxColumn TenKhachHang;
        private DataGridViewTextBoxColumn TenWebsite;
        private DataGridViewTextBoxColumn TenGoi;
        private DataGridViewTextBoxColumn NgayHetHan;
        private DataGridViewTextBoxColumn TrangThai;
    }
}