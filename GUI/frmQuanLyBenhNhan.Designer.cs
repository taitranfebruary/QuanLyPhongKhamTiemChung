// File này chứa designer code cho frmQuanLyBenhNhan
// Code tương tự như frmQuanLyVaccine với các trường: HoTen, NgaySinh (DateTimePicker), GioiTinh (ComboBox), DiaChi, SoDienThoai
namespace QuanLyPhongKhamTiemChung.GUI
{
    partial class frmQuanLyBenhNhan
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            groupBox1 = new GroupBox();
            cboGioiTinh = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            txtSoDienThoai = new TextBox();
            lblSoDienThoai = new Label();
            txtDiaChi = new TextBox();
            lblDiaChi = new Label();
            lblGioiTinh = new Label();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            groupBox2 = new GroupBox();
            btnTim = new Button();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            dgvBenhNhans = new DataGridView();
            panelButtons = new Panel();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            errorProvider = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhans).BeginInit();
            panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 122, 204);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 30);
            lblTitle.Text = "QUẢN LÝ BỆNH NHÂN";
            // groupBox1
            groupBox1.Controls.Add(cboGioiTinh);
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(txtSoDienThoai);
            groupBox1.Controls.Add(lblSoDienThoai);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(lblDiaChi);
            groupBox1.Controls.Add(lblGioiTinh);
            groupBox1.Controls.Add(lblNgaySinh);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(lblHoTen);
            groupBox1.Location = new Point(20, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(400, 350);
            groupBox1.Text = "Thông tin Bệnh nhân";
            // cboGioiTinh
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.Location = new Point(150, 120);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(230, 23);
            // dtpNgaySinh
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(150, 80);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(230, 23);
            // txtSoDienThoai
            txtSoDienThoai.Location = new Point(150, 200);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(230, 23);
            // lblSoDienThoai
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(20, 200);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Text = "Số điện thoại:";
            // txtDiaChi
            txtDiaChi.Location = new Point(150, 160);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(230, 23);
            // lblDiaChi
            lblDiaChi.AutoSize = true;
            lblDiaChi.Location = new Point(20, 160);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Text = "Địa chỉ:";
            // lblGioiTinh
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(20, 120);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Text = "Giới tính:";
            // lblNgaySinh
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(20, 80);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Text = "Ngày sinh:";
            // txtHoTen
            txtHoTen.Location = new Point(150, 40);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(230, 23);
            // lblHoTen
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(20, 40);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên:";
            // groupBox2
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(btnTim);
            groupBox2.Controls.Add(txtTimKiem);
            groupBox2.Controls.Add(lblTimKiem);
            groupBox2.Controls.Add(dgvBenhNhans);
            groupBox2.Location = new Point(440, 60);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(550, 510);
            groupBox2.Text = "Danh sách Bệnh nhân";
            // btnTim
            btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTim.Location = new Point(450, 35);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(80, 25);
            btnTim.Text = "Tìm";
            btnTim.Click += btnTim_Click;
            // txtTimKiem
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Location = new Point(100, 37);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(330, 23);
            // lblTimKiem
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(20, 40);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm kiếm:";
            // dgvBenhNhans
            dgvBenhNhans.AllowUserToAddRows = false;
            dgvBenhNhans.AllowUserToDeleteRows = false;
            dgvBenhNhans.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBenhNhans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenhNhans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenhNhans.Location = new Point(20, 80);
            dgvBenhNhans.MultiSelect = false;
            dgvBenhNhans.Name = "dgvBenhNhans";
            dgvBenhNhans.ReadOnly = true;
            dgvBenhNhans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhans.Size = new Size(510, 410);
            dgvBenhNhans.SelectionChanged += dgvBenhNhans_SelectionChanged;
            // panelButtons
            panelButtons.Controls.Add(btnLamMoi);
            panelButtons.Controls.Add(btnXoa);
            panelButtons.Controls.Add(btnSua);
            panelButtons.Controls.Add(btnThem);
            panelButtons.Location = new Point(20, 430);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(400, 50);
            // btnLamMoi
            btnLamMoi.BackColor = Color.Gray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(300, 10);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(80, 30);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // btnXoa
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(200, 10);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 30);
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // btnSua
            btnSua.BackColor = Color.FromArgb(255, 193, 7);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(100, 10);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(80, 30);
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // btnThem
            btnThem.BackColor = Color.FromArgb(40, 167, 69);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(0, 10);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 30);
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // errorProvider
            errorProvider.ContainerControl = this;
            // frmQuanLyBenhNhan
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(panelButtons);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblTitle);
            Name = "frmQuanLyBenhNhan";
            Text = "Quản lý Bệnh nhân";
            Load += frmQuanLyBenhNhan_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhans).EndInit();
            panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private GroupBox groupBox1;
        private ComboBox cboGioiTinh;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtSoDienThoai;
        private Label lblSoDienThoai;
        private TextBox txtDiaChi;
        private Label lblDiaChi;
        private Label lblGioiTinh;
        private Label lblNgaySinh;
        private TextBox txtHoTen;
        private Label lblHoTen;
        private GroupBox groupBox2;
        private Button btnTim;
        private TextBox txtTimKiem;
        private Label lblTimKiem;
        private DataGridView dgvBenhNhans;
        private Panel panelButtons;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ErrorProvider errorProvider;
    }
}
