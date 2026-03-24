namespace QuanLyHosting
{
    partial class frmTenMien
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
            dgvTenMien = new DataGridView();
            colIDTenMien = new DataGridViewTextBoxColumn();
            TenMien = new DataGridViewTextBoxColumn();
            NhaCungCap = new DataGridViewTextBoxColumn();
            SoNam = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            numSoNam = new NumericUpDown();
            label4 = new Label();
            numDonGia = new NumericUpDown();
            label2 = new Label();
            cboNhaCungCap = new ComboBox();
            txtTenMien = new TextBox();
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
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTenMien).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvTenMien);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 286);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1443, 598);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách tên miền";
            // 
            // dgvTenMien
            // 
            dgvTenMien.AllowUserToAddRows = false;
            dgvTenMien.AllowUserToDeleteRows = false;
            dgvTenMien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTenMien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTenMien.Columns.AddRange(new DataGridViewColumn[] { colIDTenMien, TenMien, NhaCungCap, SoNam, DonGia });
            dgvTenMien.Dock = DockStyle.Fill;
            dgvTenMien.Location = new Point(3, 23);
            dgvTenMien.MultiSelect = false;
            dgvTenMien.Name = "dgvTenMien";
            dgvTenMien.RowHeadersVisible = false;
            dgvTenMien.RowHeadersWidth = 51;
            dgvTenMien.Size = new Size(1437, 572);
            dgvTenMien.TabIndex = 0;
            dgvTenMien.CellClick += dgvTenMien_CellClick;
            // 
            // colIDTenMien
            // 
            colIDTenMien.DataPropertyName = "ID";
            colIDTenMien.FillWeight = 25.8920135F;
            colIDTenMien.HeaderText = "ID";
            colIDTenMien.MinimumWidth = 6;
            colIDTenMien.Name = "colIDTenMien";
            colIDTenMien.Resizable = DataGridViewTriState.True;
            // 
            // TenMien
            // 
            TenMien.DataPropertyName = "TenMien";
            TenMien.HeaderText = "Tên Miền";
            TenMien.MinimumWidth = 6;
            TenMien.Name = "TenMien";
            // 
            // NhaCungCap
            // 
            NhaCungCap.DataPropertyName = "NhaCungCap";
            NhaCungCap.HeaderText = "Nhà Cung Cấp";
            NhaCungCap.MinimumWidth = 6;
            NhaCungCap.Name = "NhaCungCap";
            // 
            // SoNam
            // 
            SoNam.DataPropertyName = "SoNam";
            SoNam.HeaderText = "Số Năm";
            SoNam.MinimumWidth = 6;
            SoNam.Name = "SoNam";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn Giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numSoNam);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(numDonGia);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(txtTenMien);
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
            groupBox1.Size = new Size(1443, 286);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin tên miền";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // numSoNam
            // 
            numSoNam.Location = new Point(782, 122);
            numSoNam.Name = "numSoNam";
            numSoNam.Size = new Size(361, 27);
            numSoNam.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F);
            label4.Location = new Point(621, 127);
            label4.Name = "label4";
            label4.Size = new Size(107, 22);
            label4.TabIndex = 25;
            label4.Text = "Số Năm (*):";
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(782, 59);
            numDonGia.Maximum = new decimal(new int[] { 1410065408, 2, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(361, 27);
            numDonGia.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(621, 59);
            label2.Name = "label2";
            label2.Size = new Size(117, 22);
            label2.TabIndex = 23;
            label2.Text = "Đơn Giá (*) :";
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(209, 125);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(371, 28);
            cboNhaCungCap.TabIndex = 22;
            // 
            // txtTenMien
            // 
            txtTenMien.Font = new Font("Times New Roman", 12F);
            txtTenMien.Location = new Point(209, 52);
            txtTenMien.Multiline = true;
            txtTenMien.Name = "txtTenMien";
            txtTenMien.Size = new Size(371, 34);
            txtTenMien.TabIndex = 21;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(5, 131);
            label3.Name = "label3";
            label3.Size = new Size(163, 22);
            label3.TabIndex = 13;
            label3.Text = "Nhà Cung Cấp (*) :";
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.LightGray;
            btnXuat.Font = new Font("Times New Roman", 12F);
            btnXuat.Location = new Point(1031, 219);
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
            btnNhap.Location = new Point(1167, 219);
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
            btnTimKiem.Location = new Point(885, 219);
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
            btnThoat.Location = new Point(750, 219);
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
            btnHuyBo.Location = new Point(616, 219);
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
            btnLuu.Location = new Point(485, 219);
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
            btnXoa.Location = new Point(354, 219);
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
            btnSua.Location = new Point(222, 219);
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
            btnThem.Location = new Point(88, 219);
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
            label1.Location = new Point(50, 64);
            label1.Name = "label1";
            label1.Size = new Size(120, 22);
            label1.TabIndex = 0;
            label1.Text = "Tên Miền (*):";
            // 
            // frmTenMien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1443, 884);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmTenMien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tên Miền";
            WindowState = FormWindowState.Maximized;
            Load += frmTenMien_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTenMien).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvTenMien;
        private GroupBox groupBox1;
        private ComboBox cboNhaCungCap;
        private TextBox txtTenMien;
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
        private NumericUpDown numDonGia;
        private Label label2;
        private Label label4;
        private DataGridViewTextBoxColumn colIDTenMien;
        private DataGridViewTextBoxColumn TenMien;
        private DataGridViewTextBoxColumn NhaCungCap;
        private DataGridViewTextBoxColumn SoNam;
        private DataGridViewTextBoxColumn DonGia;
        private NumericUpDown numSoNam;
    }
}