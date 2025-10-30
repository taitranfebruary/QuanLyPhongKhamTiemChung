using QuanLyPhongKhamTiemChung.BLL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.GUI
{
    public partial class frmTiemChung : Form
    {
        private readonly LichHenService _lichHenService;
        private readonly TiemChungService _tiemChungService;
        private readonly NguoiDung _nguoiDung;

        public frmTiemChung(NguoiDung nguoiDung)
        {
            InitializeComponent();
            _lichHenService = new LichHenService();
            _tiemChungService = new TiemChungService();
            _nguoiDung = nguoiDung;
        }

        private async void frmTiemChung_Load(object sender, EventArgs e)
        {
            dtpNgayLoc.Value = DateTime.Now.Date;
            await LoadLichHensAsync();
        }

        private async Task LoadLichHensAsync()
        {
            try
            {
                var lichHens = await _lichHenService.GetByTrangThaiAsync("DaDatLich");
                lichHens = lichHens.Where(l => l.ThoiGianHen.Date == dtpNgayLoc.Value.Date).ToList();
                dgvLichHens.DataSource = lichHens;

                if (dgvLichHens.Columns["Id"] != null) dgvLichHens.Columns["Id"]!.Visible = false;
                if (dgvLichHens.Columns["BenhNhanId"] != null) dgvLichHens.Columns["BenhNhanId"]!.Visible = false;
                if (dgvLichHens.Columns["VaccineId"] != null) dgvLichHens.Columns["VaccineId"]!.Visible = false;
                if (dgvLichHens.Columns["TenBenhNhan"] != null) dgvLichHens.Columns["TenBenhNhan"]!.HeaderText = "Bệnh nhân";
                if (dgvLichHens.Columns["TenVaccine"] != null) dgvLichHens.Columns["TenVaccine"]!.HeaderText = "Vaccine";
                if (dgvLichHens.Columns["ThoiGianHen"] != null) dgvLichHens.Columns["ThoiGianHen"]!.HeaderText = "Thời gian";
                if (dgvLichHens.Columns["TrangThai"] != null) dgvLichHens.Columns["TrangThai"]!.HeaderText = "Trạng thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnThucHienTiem_Click(object sender, EventArgs e)
        {
            if (dgvLichHens.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn lịch hẹn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvLichHens.SelectedRows[0];
            string lichHenId = row.Cells["Id"].Value?.ToString() ?? "";
            string vaccineId = row.Cells["VaccineId"].Value?.ToString() ?? "";
            string tenBenhNhan = row.Cells["TenBenhNhan"].Value?.ToString() ?? "";
            string tenVaccine = row.Cells["TenVaccine"].Value?.ToString() ?? "";

            // Hiển thị dialog nhập thông tin
            using (var dialog = new frmNhapThongTinTiem(tenBenhNhan, tenVaccine))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var phieuTiem = new PhieuTiemChung
                        {
                            TenBacSi = _nguoiDung.HoTen ?? _nguoiDung.TenDangNhap,
                            SoLoVaccine = dialog.SoLo,
                            GhiChu = dialog.GhiChu
                        };

                        bool success = await _tiemChungService.ThucHienTiemAsync(phieuTiem, lichHenId, vaccineId);

                        if (success)
                        {
                            MessageBox.Show("Tiêm chủng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadLichHensAsync();
                        }
                        else
                        {
                            MessageBox.Show("Có lỗi xảy ra!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpNgayLoc.Value = DateTime.Now.Date;
            await LoadLichHensAsync();
        }

        private async void btnLoc_Click(object sender, EventArgs e)
        {
            await LoadLichHensAsync();
        }
    }

    // Dialog nhập thông tin tiêm
    public class frmNhapThongTinTiem : Form
    {
        private Label lblBenhNhan, lblVaccine, lblSoLo, lblGhiChu;
        private TextBox txtBenhNhan, txtVaccine, txtSoLo, txtGhiChu;
        private Button btnXacNhan, btnHuy;

        public string SoLo => txtSoLo.Text;
        public string GhiChu => txtGhiChu.Text;

        public frmNhapThongTinTiem(string tenBenhNhan, string tenVaccine)
        {
            InitializeComponent(tenBenhNhan, tenVaccine);
        }

        private void InitializeComponent(string tenBenhNhan, string tenVaccine)
        {
            this.Text = "Thông tin tiêm chủng";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var title = new Label { Text = "THÔNG TIN TIÊM CHỦNG", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 122, 204), Location = new Point(80, 20), AutoSize = true };
            lblBenhNhan = new Label { Text = "Bệnh nhân:", Location = new Point(30, 70), AutoSize = true };
            txtBenhNhan = new TextBox { Location = new Point(130, 67), Size = new Size(270, 23), Text = tenBenhNhan, ReadOnly = true };
            lblVaccine = new Label { Text = "Vaccine:", Location = new Point(30, 110), AutoSize = true };
            txtVaccine = new TextBox { Location = new Point(130, 107), Size = new Size(270, 23), Text = tenVaccine, ReadOnly = true };
            lblSoLo = new Label { Text = "Số lô:", Location = new Point(30, 150), AutoSize = true };
            txtSoLo = new TextBox { Location = new Point(130, 147), Size = new Size(270, 23) };
            lblGhiChu = new Label { Text = "Ghi chú:", Location = new Point(30, 190), AutoSize = true };
            txtGhiChu = new TextBox { Location = new Point(130, 187), Size = new Size(270, 60), Multiline = true };

            btnXacNhan = new Button { Text = "Xác nhận", Location = new Point(130, 270), Size = new Size(100, 30), BackColor = Color.FromArgb(40, 167, 69), FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnXacNhan.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSoLo.Text))
                {
                    MessageBox.Show("Vui lòng nhập số lô!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            btnHuy = new Button { Text = "Hủy", Location = new Point(250, 270), Size = new Size(100, 30), BackColor = Color.Gray, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            btnHuy.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] { title, lblBenhNhan, txtBenhNhan, lblVaccine, txtVaccine, lblSoLo, txtSoLo, lblGhiChu, txtGhiChu, btnXacNhan, btnHuy });
        }
    }
}
