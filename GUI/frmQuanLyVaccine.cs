using QuanLyPhongKhamTiemChung.BLL;
using QuanLyPhongKhamTiemChung.Models;
using QuanLyPhongKhamTiemChung.Utils;

namespace QuanLyPhongKhamTiemChung.GUI
{
    /// <summary>
    /// Form quản lý vaccine
    /// </summary>
    public partial class frmQuanLyVaccine : Form
    {
        private readonly VaccineService _vaccineService;
        private string? _selectedVaccineId;

        public frmQuanLyVaccine()
        {
            InitializeComponent();
            _vaccineService = new VaccineService();
        }

        private async void frmQuanLyVaccine_Load(object sender, EventArgs e)
        {
            await LoadVaccinesAsync();
        }

        /// <summary>
        /// Load danh sách vaccine
        /// </summary>
        private async Task LoadVaccinesAsync()
        {
            try
            {
                var vaccines = await _vaccineService.GetAllAsync();
                dgvVaccines.DataSource = vaccines;

                // Ẩn cột Id
                if (dgvVaccines.Columns["Id"] != null)
                    dgvVaccines.Columns["Id"]!.Visible = false;

                // Đặt tên cột
                if (dgvVaccines.Columns["TenVaccine"] != null)
                    dgvVaccines.Columns["TenVaccine"]!.HeaderText = "Tên Vaccine";
                if (dgvVaccines.Columns["NhaSanXuat"] != null)
                    dgvVaccines.Columns["NhaSanXuat"]!.HeaderText = "Nhà sản xuất";
                if (dgvVaccines.Columns["SoLieu"] != null)
                    dgvVaccines.Columns["SoLieu"]!.HeaderText = "Số liều";
                if (dgvVaccines.Columns["SoLuongTonKho"] != null)
                    dgvVaccines.Columns["SoLuongTonKho"]!.HeaderText = "Tồn kho";
                if (dgvVaccines.Columns["MoTa"] != null)
                    dgvVaccines.Columns["MoTa"]!.HeaderText = "Mô tả";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xử lý khi chọn vaccine trong DataGridView
        /// </summary>
        private void dgvVaccines_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVaccines.SelectedRows.Count > 0)
            {
                var row = dgvVaccines.SelectedRows[0];
                _selectedVaccineId = row.Cells["Id"].Value?.ToString();

                txtTenVaccine.Text = row.Cells["TenVaccine"].Value?.ToString() ?? "";
                txtNhaSanXuat.Text = row.Cells["NhaSanXuat"].Value?.ToString() ?? "";
                txtSoLieu.Text = row.Cells["SoLieu"].Value?.ToString() ?? "";
                txtSoLuongTonKho.Text = row.Cells["SoLuongTonKho"].Value?.ToString() ?? "";
                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString() ?? "";
            }
        }

        /// <summary>
        /// Thêm vaccine mới
        /// </summary>
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var vaccine = new Vaccine
                {
                    TenVaccine = txtTenVaccine.Text.Trim(),
                    NhaSanXuat = txtNhaSanXuat.Text.Trim(),
                    SoLieu = int.Parse(txtSoLieu.Text.Trim()),
                    SoLuongTonKho = int.Parse(txtSoLuongTonKho.Text.Trim()),
                    MoTa = txtMoTa.Text.Trim()
                };

                await _vaccineService.ThemVaccineAsync(vaccine);
                MessageBox.Show("Thêm vaccine thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadVaccinesAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm vaccine: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sửa vaccine
        /// </summary>
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedVaccineId))
            {
                MessageBox.Show("Vui lòng chọn vaccine cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                var vaccine = new Vaccine
                {
                    Id = _selectedVaccineId,
                    TenVaccine = txtTenVaccine.Text.Trim(),
                    NhaSanXuat = txtNhaSanXuat.Text.Trim(),
                    SoLieu = int.Parse(txtSoLieu.Text.Trim()),
                    SoLuongTonKho = int.Parse(txtSoLuongTonKho.Text.Trim()),
                    MoTa = txtMoTa.Text.Trim()
                };

                await _vaccineService.CapNhatVaccineAsync(_selectedVaccineId, vaccine);
                MessageBox.Show("Cập nhật vaccine thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadVaccinesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật vaccine: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xóa vaccine
        /// </summary>
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedVaccineId))
            {
                MessageBox.Show("Vui lòng chọn vaccine cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa vaccine này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    await _vaccineService.XoaVaccineAsync(_selectedVaccineId);
                    MessageBox.Show("Xóa vaccine thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    await LoadVaccinesAsync();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa vaccine: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Làm mới form
        /// </summary>
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /// <summary>
        /// Tìm kiếm vaccine
        /// </summary>
        private async void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    await LoadVaccinesAsync();
                }
                else
                {
                    var vaccines = await _vaccineService.TimKiemAsync(txtTimKiem.Text.Trim());
                    dgvVaccines.DataSource = vaccines;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Validate dữ liệu đầu vào
        /// </summary>
        private bool ValidateInput()
        {
            bool isValid = true;

            // Kiểm tra tên vaccine
            if (!ValidationHelper.IsNotEmpty(txtTenVaccine.Text))
            {
                ValidationHelper.ShowError(errorProvider, txtTenVaccine, "Vui lòng nhập tên vaccine");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtTenVaccine);
            }

            // Kiểm tra nhà sản xuất
            if (!ValidationHelper.IsNotEmpty(txtNhaSanXuat.Text))
            {
                ValidationHelper.ShowError(errorProvider, txtNhaSanXuat, "Vui lòng nhập nhà sản xuất");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtNhaSanXuat);
            }

            // Kiểm tra số liều
            if (!ValidationHelper.IsPositiveInteger(txtSoLieu.Text))
            {
                ValidationHelper.ShowError(errorProvider, txtSoLieu, "Số liều phải là số nguyên dương");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtSoLieu);
            }

            // Kiểm tra số lượng tồn kho
            if (!int.TryParse(txtSoLuongTonKho.Text, out int tonKho) || tonKho < 0)
            {
                ValidationHelper.ShowError(errorProvider, txtSoLuongTonKho, "Số lượng tồn kho phải là số nguyên không âm");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtSoLuongTonKho);
            }

            return isValid;
        }

        /// <summary>
        /// Export danh sách vaccine ra Excel
        /// </summary>
        private async void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var vaccines = await _vaccineService.GetAllAsync();
                
                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = $"DanhSachVaccine_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                    Title = "Lưu danh sách Vaccine"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExcelExporter.ExportVaccines(vaccines, saveFileDialog.FileName);
                    MessageBox.Show("Export Excel thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LogManager.LogInfo($"Đã export danh sách vaccine ra Excel");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi export Excel: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.LogError("Lỗi khi export vaccine", ex);
            }
        }

        /// <summary>
        /// Xóa dữ liệu trên form
        /// </summary>
        private void ClearForm()
        {
            _selectedVaccineId = null;
            txtTenVaccine.Clear();
            txtNhaSanXuat.Clear();
            txtSoLieu.Clear();
            txtSoLuongTonKho.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();

            errorProvider.Clear();
        }
    }
}
