// Simplified designer code for frmQuanLyLichHen
using System.Windows.Forms;
namespace QuanLyPhongKhamTiemChung.GUI
{
    partial class frmQuanLyLichHen
    {
        private Label lblTitle;
        private GroupBox groupBox1;
        private ComboBox cboBenhNhan, cboVaccine, cboTrangThai;
        private DateTimePicker dtpThoiGianHen;
        private GroupBox groupBox2;
        private DataGridView dgvLichHens;
        private Panel panelButtons;
        private Button btnThem, btnSua, btnXoa, btnLamMoi, btnLoc;
        private DateTimePicker dtpLoc;
        private System.ComponentModel.IContainer components = null;
        private ErrorProvider errorProvider;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTitle = new Label { Text = "QUẢN LÝ LỊCH HẸN", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), Location = new Point(20, 20), AutoSize = true };
            groupBox1 = new GroupBox { Text = "Thông tin Lịch hẹn", Location = new Point(20, 60), Size = new Size(400, 300) };
            cboBenhNhan = new ComboBox { Location = new Point(150, 40), Size = new Size(230, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaccine = new ComboBox { Location = new Point(150, 80), Size = new Size(230, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            dtpThoiGianHen = new DateTimePicker { Location = new Point(150, 120), Size = new Size(230, 23), Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm" };
            cboTrangThai = new ComboBox { Location = new Point(150, 160), Size = new Size(230, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "DaDatLich", "DaDenKham", "DaHuy" });
            groupBox1.Controls.AddRange(new Control[] { 
                new Label { Text = "Bệnh nhân:", Location = new Point(20, 40), AutoSize = true },
                cboBenhNhan,
                new Label { Text = "Vaccine:", Location = new Point(20, 80), AutoSize = true },
                cboVaccine,
                new Label { Text = "Thời gian hẹn:", Location = new Point(20, 120), AutoSize = true },
                dtpThoiGianHen,
                new Label { Text = "Trạng thái:", Location = new Point(20, 160), AutoSize = true },
                cboTrangThai
            });
            groupBox2 = new GroupBox { Text = "Danh sách Lịch hẹn", Location = new Point(440, 60), Size = new Size(550, 450), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dtpLoc = new DateTimePicker { Location = new Point(100, 37), Size = new Size(250, 23), Format = DateTimePickerFormat.Short };
            btnLoc = new Button { Text = "Lọc theo ngày", Location = new Point(370, 35), Size = new Size(100, 25) };
            btnLoc.Click += btnLoc_Click;
            dgvLichHens = new DataGridView { 
                Location = new Point(20, 80), Size = new Size(510, 350), 
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, 
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false, AllowUserToDeleteRows = false
            };
            dgvLichHens.SelectionChanged += dgvLichHens_SelectionChanged;
            groupBox2.Controls.AddRange(new Control[] { new Label { Text = "Lọc ngày:", Location = new Point(20, 40), AutoSize = true }, dtpLoc, btnLoc, dgvLichHens });
            panelButtons = new Panel { Location = new Point(20, 380), Size = new Size(400, 50) };
            btnThem = new Button { Text = "Thêm", Location = new Point(0, 10), Size = new Size(80, 30), BackColor = Color.FromArgb(40, 167, 69), FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnThem.Click += btnThem_Click;
            btnSua = new Button { Text = "Sửa", Location = new Point(100, 10), Size = new Size(80, 30), BackColor = Color.FromArgb(255, 193, 7), FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnSua.Click += btnSua_Click;
            btnXoa = new Button { Text = "Xóa", Location = new Point(200, 10), Size = new Size(80, 30), BackColor = Color.FromArgb(220, 53, 69), FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnXoa.Click += btnXoa_Click;
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(300, 10), Size = new Size(80, 30), BackColor = Color.Gray, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnLamMoi.Click += btnLamMoi_Click;
            panelButtons.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });
            errorProvider = new ErrorProvider(components);
            Controls.AddRange(new Control[] { lblTitle, groupBox1, groupBox2, panelButtons });
            ClientSize = new Size(1000, 600);
            Name = "frmQuanLyLichHen";
            Text = "Quản lý Lịch hẹn";
            Load += frmQuanLyLichHen_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLichHens).EndInit();
        }
    }
}
