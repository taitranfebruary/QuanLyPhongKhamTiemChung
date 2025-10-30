// Simplified designer for frmTiemChung
namespace QuanLyPhongKhamTiemChung.GUI
{
    partial class frmTiemChung
    {
        private Label lblTitle;
        private GroupBox groupBox1;
        private DataGridView dgvLichHens;
        private Button btnThucHienTiem, btnLamMoi;
        private DateTimePicker dtpNgayLoc;
        private Button btnLoc;
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label { Text = "TIÊM CHỦNG", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), Location = new Point(20, 20), AutoSize = true };
            groupBox1 = new GroupBox { Text = "Danh sách Lịch hẹn hôm nay", Location = new Point(20, 60), Size = new Size(950, 500), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dtpNgayLoc = new DateTimePicker { Location = new Point(100, 30), Size = new Size(200, 23), Format = DateTimePickerFormat.Short };
            btnLoc = new Button { Text = "Lọc", Location = new Point(320, 28), Size = new Size(80, 27) };
            btnLoc.Click += btnLoc_Click;
            dgvLichHens = new DataGridView { 
                Location = new Point(20, 70), Size = new Size(910, 380), 
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, 
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false, AllowUserToDeleteRows = false
            };
            btnThucHienTiem = new Button { Text = "Thực hiện tiêm", Location = new Point(20, 460), Size = new Size(120, 30), BackColor = Color.FromArgb(0, 122, 204), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnThucHienTiem.Click += btnThucHienTiem_Click;
            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(160, 460), Size = new Size(100, 30), BackColor = Color.Gray, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            btnLamMoi.Click += btnLamMoi_Click;
            groupBox1.Controls.AddRange(new Control[] { new Label { Text = "Ngày:", Location = new Point(20, 33), AutoSize = true }, dtpNgayLoc, btnLoc, dgvLichHens, btnThucHienTiem, btnLamMoi });
            Controls.AddRange(new Control[] { lblTitle, groupBox1 });
            ClientSize = new Size(1000, 600);
            Name = "frmTiemChung";
            Text = "Tiêm chủng";
            Load += frmTiemChung_Load;
        }
    }
}
