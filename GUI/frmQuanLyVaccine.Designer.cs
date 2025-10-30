namespace QuanLyPhongKhamTiemChung.GUI
{
    partial class frmQuanLyVaccine
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            txtSoLuongTonKho = new TextBox();
            lblSoLuongTonKho = new Label();
            txtSoLieu = new TextBox();
            lblSoLieu = new Label();
            txtNhaSanXuat = new TextBox();
            lblNhaSanXuat = new Label();
            txtTenVaccine = new TextBox();
            lblTenVaccine = new Label();
            groupBox2 = new GroupBox();
            btnTim = new Button();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            dgvVaccines = new DataGridView();
            panelButtons = new Panel();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            errorProvider = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVaccines).BeginInit();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 122, 204);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(213, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ VACCINE";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(lblMoTa);
            groupBox1.Controls.Add(txtSoLuongTonKho);
            groupBox1.Controls.Add(lblSoLuongTonKho);
            groupBox1.Controls.Add(txtSoLieu);
            groupBox1.Controls.Add(lblSoLieu);
            groupBox1.Controls.Add(txtNhaSanXuat);
            groupBox1.Controls.Add(lblNhaSanXuat);
            groupBox1.Controls.Add(txtTenVaccine);
            groupBox1.Controls.Add(lblTenVaccine);
            groupBox1.Location = new Point(20, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 350);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin Vaccine";
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(150, 200);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(230, 80);
            txtMoTa.TabIndex = 9;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(20, 200);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(43, 15);
            lblMoTa.TabIndex = 8;
            lblMoTa.Text = "Mô tả:";
            // 
            // txtSoLuongTonKho
            // 
            txtSoLuongTonKho.Location = new Point(150, 160);
            txtSoLuongTonKho.Name = "txtSoLuongTonKho";
            txtSoLuongTonKho.Size = new Size(230, 23);
            txtSoLuongTonKho.TabIndex = 7;
            // 
            // lblSoLuongTonKho
            // 
            lblSoLuongTonKho.AutoSize = true;
            lblSoLuongTonKho.Location = new Point(20, 160);
            lblSoLuongTonKho.Name = "lblSoLuongTonKho";
            lblSoLuongTonKho.Size = new Size(109, 15);
            lblSoLuongTonKho.TabIndex = 6;
            lblSoLuongTonKho.Text = "Số lượng tồn kho:";
            // 
            // txtSoLieu
            // 
            txtSoLieu.Location = new Point(150, 120);
            txtSoLieu.Name = "txtSoLieu";
            txtSoLieu.Size = new Size(230, 23);
            txtSoLieu.TabIndex = 5;
            // 
            // lblSoLieu
            // 
            lblSoLieu.AutoSize = true;
            lblSoLieu.Location = new Point(20, 120);
            lblSoLieu.Name = "lblSoLieu";
            lblSoLieu.Size = new Size(48, 15);
            lblSoLieu.TabIndex = 4;
            lblSoLieu.Text = "Số liều:";
            // 
            // txtNhaSanXuat
            // 
            txtNhaSanXuat.Location = new Point(150, 80);
            txtNhaSanXuat.Name = "txtNhaSanXuat";
            txtNhaSanXuat.Size = new Size(230, 23);
            txtNhaSanXuat.TabIndex = 3;
            // 
            // lblNhaSanXuat
            // 
            lblNhaSanXuat.AutoSize = true;
            lblNhaSanXuat.Location = new Point(20, 80);
            lblNhaSanXuat.Name = "lblNhaSanXuat";
            lblNhaSanXuat.Size = new Size(82, 15);
            lblNhaSanXuat.TabIndex = 2;
            lblNhaSanXuat.Text = "Nhà sản xuất:";
            // 
            // txtTenVaccine
            // 
            txtTenVaccine.Location = new Point(150, 40);
            txtTenVaccine.Name = "txtTenVaccine";
            txtTenVaccine.Size = new Size(230, 23);
            txtTenVaccine.TabIndex = 1;
            // 
            // lblTenVaccine
            // 
            lblTenVaccine.AutoSize = true;
            lblTenVaccine.Location = new Point(20, 40);
            lblTenVaccine.Name = "lblTenVaccine";
            lblTenVaccine.Size = new Size(74, 15);
            lblTenVaccine.TabIndex = 0;
            lblTenVaccine.Text = "Tên Vaccine:";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(txtTimKiem);
            groupBox2.Controls.Add(lblTimKiem);
            groupBox2.Controls.Add(dgvVaccines);
            groupBox2.Location = new Point(440, 60);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(550, 510);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách Vaccine";
            // 
            // btnTim
            // 
            btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTim.Location = new Point(450, 35);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 25);
            btnTim.TabIndex = 3;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Location = new Point(100, 37);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(330, 23);
            txtTimKiem.TabIndex = 2;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(20, 40);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(59, 15);
            lblTimKiem.TabIndex = 1;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // dgvVaccines
            // 
            dgvVaccines.AllowUserToAddRows = false;
            dgvVaccines.AllowUserToDeleteRows = false;
            dgvVaccines.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVaccines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVaccines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVaccines.Location = new Point(20, 80);
            dgvVaccines.MultiSelect = false;
            dgvVaccines.Name = "dgvVaccines";
            dgvVaccines.ReadOnly = true;
            dgvVaccines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVaccines.Size = new Size(510, 410);
            dgvVaccines.TabIndex = 0;
            dgvVaccines.SelectionChanged += dgvVaccines_SelectionChanged;
            // 
            // panelButtons
            // panelButtons
            panelButtons.Controls.Add(btnExport);
            panelButtons.Controls.Add(btnLamMoi);
            panelButtons.Controls.Add(btnXoa);
            panelButtons.Controls.Add(btnSua);
            panelButtons.Controls.Add(btnThem);
            panelButtons.Location = new Point(20, 430);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(400, 50);
            panelButtons.TabIndex = 3;
            // 
            // btnLamMoi
            // btnLamMoi
            btnLamMoi.BackColor = Color.Gray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(210, 10);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(80, 30);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnExport
            // 
            btnExport = new Button();
            btnExport.BackColor = Color.FromArgb(40, 167, 69);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(300, 10);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(80, 30);
            btnExport.TabIndex = 4;
            btnExport.Text = "Export";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(200, 10);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 30);
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(255, 193, 7);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(100, 10);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(80, 30);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(40, 167, 69);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(0, 10);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 30);
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // frmQuanLyVaccine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(panelButtons);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Name = "frmQuanLyVaccine";
            Text = "Quản lý Vaccine";
            Load += frmQuanLyVaccine_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVaccines).EndInit();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private GroupBox groupBox1;
        private TextBox txtMoTa;
        private Label lblMoTa;
        private TextBox txtSoLuongTonKho;
        private Label lblSoLuongTonKho;
        private TextBox txtSoLieu;
        private Label lblSoLieu;
        private TextBox txtNhaSanXuat;
        private Label lblNhaSanXuat;
        private TextBox txtTenVaccine;
        private Label lblTenVaccine;
        private GroupBox groupBox2;
        private Button btnTim;
        private TextBox txtTimKiem;
        private Label lblTimKiem;
        private DataGridView dgvVaccines;
        private Panel panelButtons;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnExport;
        private ErrorProvider errorProvider;
    }
}
