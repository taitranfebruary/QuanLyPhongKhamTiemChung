using QuanLyPhongKhamTiemChung.BLL;
using QuanLyPhongKhamTiemChung.Models;
using QuanLyPhongKhamTiemChung.Utils;

namespace QuanLyPhongKhamTiemChung.GUI
{
    public partial class frmQuanLyBenhNhan : Form
    {
        private readonly BenhNhanService _benhNhanService;
        private string? _selectedBenhNhanId;

        public frmQuanLyBenhNhan()
        {
            InitializeComponent();
            _benhNhanService = new BenhNhanService();
        }

        private async void frmQuanLyBenhNhan_Load(object sender, EventArgs e)
        {
            cboGioiTinh.SelectedIndex = 0;
            await LoadBenhNhansAsync();
        }

        private async Task LoadBenhNhansAsync()
        {
            try
            {
                var benhNhans = await _benhNhanService.GetAllAsync();
                dgvBenhNhans.DataSource = benhNhans;
                if (dgvBenhNhans.Columns["Id"] != null)
                    dgvBenhNhans.Columns["Id"]!.Visible = false;
                if (dgvBenhNhans.Columns["HoTen"] != null)
                    dgvBenhNhans.Columns["HoTen"]!.HeaderText = "Họ tên";
                if (dgvBenhNhans.Columns["NgaySinh"] != null)
                    dgvBenhNhans.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
                if (dgvBenhNhans.Columns["GioiTinh"] != null)
                    dgvBenhNhans.Columns["GioiTinh"]!.HeaderText = "Giới tính";
                if (dgvBenhNhans.Columns["DiaChi"] != null)
                    dgvBenhNhans.Columns["DiaChi"]!.HeaderText = "Địa chỉ";
                if (dgvBenhNhans.Columns["SoDienThoai"] != null)
                    dgvBenhNhans.Columns["SoDienThoai"]!.HeaderText = "Số điện thoại";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBenhNhans_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBenhNhans.SelectedRows.Count > 0)
            {
                var row = dgvBenhNhans.SelectedRows[0];
                _selectedBenhNhanId = row.Cells["Id"].Value?.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                if (row.Cells["NgaySinh"].Value != null)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                var benhNhan = new BenhNhan
                {
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value.Date,
                    GioiTinh = cboGioiTinh.Text,
                    DiaChi = txtDiaChi.Text.Trim(),
                    SoDienThoai = txtSoDienThoai.Text.Trim()
                };
                await _benhNhanService.ThemBenhNhanAsync(benhNhan);
                MessageBox.Show("Thêm bệnh nhân thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadBenhNhansAsync();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedBenhNhanId))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput()) return;
            try
            {
                var benhNhan = new BenhNhan
                {
                    Id = _selectedBenhNhanId,
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value.Date,
                    GioiTinh = cboGioiTinh.Text,
                    DiaChi = txtDiaChi.Text.Trim(),
                    SoDienThoai = txtSoDienThoai.Text.Trim()
                };
                await _benhNhanService.CapNhatBenhNhanAsync(_selectedBenhNhanId, benhNhan);
                MessageBox.Show("Cập nhật bệnh nhân thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadBenhNhansAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedBenhNhanId))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa bệnh nhân này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await _benhNhanService.XoaBenhNhanAsync(_selectedBenhNhanId);
                    MessageBox.Show("Xóa bệnh nhân thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadBenhNhansAsync();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    await LoadBenhNhansAsync();
                }
                else
                {
                    var benhNhans = await _benhNhanService.TimKiemAsync(txtTimKiem.Text.Trim());
                    dgvBenhNhans.DataSource = benhNhans;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            bool isValid = true;
            if (!ValidationHelper.IsNotEmpty(txtHoTen.Text))
            {
                ValidationHelper.ShowError(errorProvider, txtHoTen, "Vui lòng nhập họ tên");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtHoTen);
            }
            if (!string.IsNullOrWhiteSpace(txtSoDienThoai.Text) && 
                !ValidationHelper.IsValidPhoneNumber(txtSoDienThoai.Text))
            {
                ValidationHelper.ShowError(errorProvider, txtSoDienThoai, "Số điện thoại không hợp lệ (10-11 chữ số)");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtSoDienThoai);
            }
            return isValid;
        }

        private void ClearForm()
        {
            _selectedBenhNhanId = null;
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            cboGioiTinh.SelectedIndex = 0;
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();
            txtTimKiem.Clear();
            errorProvider.Clear();
        }
    }
}
