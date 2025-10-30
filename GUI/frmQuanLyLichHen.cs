using QuanLyPhongKhamTiemChung.BLL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.GUI
{
    public partial class frmQuanLyLichHen : Form
    {
        private readonly LichHenService _lichHenService;
        private readonly BenhNhanService _benhNhanService;
        private readonly VaccineService _vaccineService;
        private string? _selectedLichHenId;

        public frmQuanLyLichHen()
        {
            InitializeComponent();
            _lichHenService = new LichHenService();
            _benhNhanService = new BenhNhanService();
            _vaccineService = new VaccineService();
        }

        private async void frmQuanLyLichHen_Load(object sender, EventArgs e)
        {
            await LoadComboBoxesAsync();
            await LoadLichHensAsync();
            cboTrangThai.SelectedIndex = 0;
        }

        private async Task LoadComboBoxesAsync()
        {
            var benhNhans = await _benhNhanService.GetAllAsync();
            cboBenhNhan.DataSource = benhNhans;
            cboBenhNhan.DisplayMember = "HoTen";
            cboBenhNhan.ValueMember = "Id";

            var vaccines = await _vaccineService.GetAllAsync();
            cboVaccine.DataSource = vaccines;
            cboVaccine.DisplayMember = "TenVaccine";
            cboVaccine.ValueMember = "Id";
        }

        private async Task LoadLichHensAsync()
        {
            try
            {
                var lichHens = await _lichHenService.GetAllWithDetailsAsync();
                dgvLichHens.DataSource = lichHens;
                if (dgvLichHens.Columns["Id"] != null) dgvLichHens.Columns["Id"]!.Visible = false;
                if (dgvLichHens.Columns["BenhNhanId"] != null) dgvLichHens.Columns["BenhNhanId"]!.Visible = false;
                if (dgvLichHens.Columns["VaccineId"] != null) dgvLichHens.Columns["VaccineId"]!.Visible = false;
                if (dgvLichHens.Columns["TenBenhNhan"] != null) dgvLichHens.Columns["TenBenhNhan"]!.HeaderText = "Bệnh nhân";
                if (dgvLichHens.Columns["TenVaccine"] != null) dgvLichHens.Columns["TenVaccine"]!.HeaderText = "Vaccine";
                if (dgvLichHens.Columns["ThoiGianHen"] != null) dgvLichHens.Columns["ThoiGianHen"]!.HeaderText = "Thời gian hẹn";
                if (dgvLichHens.Columns["TrangThai"] != null) dgvLichHens.Columns["TrangThai"]!.HeaderText = "Trạng thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLichHens_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLichHens.SelectedRows.Count > 0)
            {
                var row = dgvLichHens.SelectedRows[0];
                _selectedLichHenId = row.Cells["Id"].Value?.ToString();
                cboBenhNhan.SelectedValue = row.Cells["BenhNhanId"].Value?.ToString();
                cboVaccine.SelectedValue = row.Cells["VaccineId"].Value?.ToString();
                if (row.Cells["ThoiGianHen"].Value != null)
                    dtpThoiGianHen.Value = Convert.ToDateTime(row.Cells["ThoiGianHen"].Value);
                cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "DaDatLich";
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var lichHen = new LichHen
                {
                    BenhNhanId = cboBenhNhan.SelectedValue?.ToString() ?? "",
                    VaccineId = cboVaccine.SelectedValue?.ToString() ?? "",
                    ThoiGianHen = dtpThoiGianHen.Value,
                    TrangThai = cboTrangThai.Text
                };
                await _lichHenService.ThemLichHenAsync(lichHen);
                MessageBox.Show("Thêm lịch hẹn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadLichHensAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedLichHenId))
            {
                MessageBox.Show("Vui lòng chọn lịch hẹn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var lichHen = new LichHen
                {
                    Id = _selectedLichHenId,
                    BenhNhanId = cboBenhNhan.SelectedValue?.ToString() ?? "",
                    VaccineId = cboVaccine.SelectedValue?.ToString() ?? "",
                    ThoiGianHen = dtpThoiGianHen.Value,
                    TrangThai = cboTrangThai.Text
                };
                await _lichHenService.CapNhatLichHenAsync(_selectedLichHenId, lichHen);
                MessageBox.Show("Cập nhật lịch hẹn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadLichHensAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedLichHenId))
            {
                MessageBox.Show("Vui lòng chọn lịch hẹn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var result = MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _lichHenService.XoaLichHenAsync(_selectedLichHenId);
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadLichHensAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            _selectedLichHenId = null;
            dtpThoiGianHen.Value = DateTime.Now;
            cboTrangThai.SelectedIndex = 0;
        }

        private async void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                var lichHens = await _lichHenService.GetByNgayAsync(dtpLoc.Value.Date);
                dgvLichHens.DataSource = lichHens;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
