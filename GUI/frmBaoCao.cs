using QuanLyPhongKhamTiemChung.BLL;
using QuanLyPhongKhamTiemChung.Utils;

namespace QuanLyPhongKhamTiemChung.GUI
{
    /// <summary>
    /// Form báo cáo và thống kê
    /// </summary>
    public partial class frmBaoCao : Form
    {
        private readonly BaoCaoService _baoCaoService;

        public frmBaoCao()
        {
            InitializeComponent();
            _baoCaoService = new BaoCaoService();
        }

        private async void frmBaoCao_Load(object sender, EventArgs e)
        {
            await LoadAllDataAsync();
        }

        /// <summary>
        /// Load tất cả dữ liệu báo cáo
        /// </summary>
        private async Task LoadAllDataAsync()
        {
            try
            {
                // Load thống kê tổng quan
                var tongQuan = await _baoCaoService.GetThongKeTongQuanAsync();
                lblTongVaccine.Text = $"Tổng số Vaccine: {tongQuan.TongSoVaccine}";
                lblTongBenhNhan.Text = $"Tổng số Bệnh nhân: {tongQuan.TongSoBenhNhan}";
                lblTongLichHen.Text = $"Tổng số Lịch hẹn: {tongQuan.TongSoLichHen}";
                lblTongLuotTiem.Text = $"Tổng số Lượt tiêm: {tongQuan.TongSoLuotTiem}";
                lblDaDatLich.Text = $"Đã đặt lịch: {tongQuan.SoLichHenDaDatLich}";
                lblDaDenKham.Text = $"Đã đến khám: {tongQuan.SoLichHenDaDenKham}";
                lblDaHuy.Text = $"Đã hủy: {tongQuan.SoLichHenDaHuy}";
                lblTonKho.Text = $"Tổng tồn kho: {tongQuan.TongTonKhoVaccine}";

                // Load thống kê theo tháng
                await LoadThongKeThangAsync();

                // Load top 10 vaccine
                var top10 = await _baoCaoService.GetTop10VaccineAsync();
                dgvTop10Vaccine.DataSource = top10;
                if (dgvTop10Vaccine.Columns["VaccineId"] != null)
                    dgvTop10Vaccine.Columns["VaccineId"]!.Visible = false;
                if (dgvTop10Vaccine.Columns["TenVaccine"] != null)
                    dgvTop10Vaccine.Columns["TenVaccine"]!.HeaderText = "Tên Vaccine";
                if (dgvTop10Vaccine.Columns["SoLuotSuDung"] != null)
                    dgvTop10Vaccine.Columns["SoLuotSuDung"]!.HeaderText = "Số lượt sử dụng";

                // Load vaccine sắp hết
                var sapHet = await _baoCaoService.GetVaccineSapHetAsync();
                dgvVaccineSapHet.DataSource = sapHet;
                if (dgvVaccineSapHet.Columns["Id"] != null)
                    dgvVaccineSapHet.Columns["Id"]!.Visible = false;
                if (dgvVaccineSapHet.Columns["TenVaccine"] != null)
                    dgvVaccineSapHet.Columns["TenVaccine"]!.HeaderText = "Tên Vaccine";
                if (dgvVaccineSapHet.Columns["NhaSanXuat"] != null)
                    dgvVaccineSapHet.Columns["NhaSanXuat"]!.HeaderText = "Nhà sản xuất";
                if (dgvVaccineSapHet.Columns["SoLieu"] != null)
                    dgvVaccineSapHet.Columns["SoLieu"]!.HeaderText = "Số liều";
                if (dgvVaccineSapHet.Columns["SoLuongTonKho"] != null)
                {
                    dgvVaccineSapHet.Columns["SoLuongTonKho"]!.HeaderText = "Tồn kho";
                    dgvVaccineSapHet.Columns["SoLuongTonKho"]!.DefaultCellStyle.BackColor = Color.LightPink;
                }
                if (dgvVaccineSapHet.Columns["MoTa"] != null)
                    dgvVaccineSapHet.Columns["MoTa"]!.HeaderText = "Mô tả";

                LogManager.LogInfo("Đã xem báo cáo thống kê");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.LogError("Lỗi khi load báo cáo", ex);
            }
        }

        /// <summary>
        /// Load thống kê theo tháng
        /// </summary>
        private async Task LoadThongKeThangAsync()
        {
            int nam = (int)cboNam.SelectedItem;
            var thongKeThang = await _baoCaoService.GetThongKeTheoThangAsync(nam);
            dgvThongKeThang.DataSource = thongKeThang;

            if (dgvThongKeThang.Columns["Thang"] != null)
                dgvThongKeThang.Columns["Thang"]!.HeaderText = "Tháng";
            if (dgvThongKeThang.Columns["Nam"] != null)
                dgvThongKeThang.Columns["Nam"]!.HeaderText = "Năm";
            if (dgvThongKeThang.Columns["SoLuotTiem"] != null)
                dgvThongKeThang.Columns["SoLuotTiem"]!.HeaderText = "Số lượt tiêm";
        }

        /// <summary>
        /// Xem thống kê theo năm
        /// </summary>
        private async void btnXemThongKe_Click(object sender, EventArgs e)
        {
            await LoadThongKeThangAsync();
        }

        /// <summary>
        /// Làm mới dữ liệu
        /// </summary>
        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            await LoadAllDataAsync();
        }

        /// <summary>
        /// Export báo cáo ra Excel
        /// </summary>
        private async void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = $"BaoCao_ThongKe_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
                    Title = "Lưu báo cáo Excel"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Tạo workbook với nhiều sheet
                    var tongQuan = await _baoCaoService.GetThongKeTongQuanAsync();
                    var top10 = await _baoCaoService.GetTop10VaccineAsync();
                    var sapHet = await _baoCaoService.GetVaccineSapHetAsync();

                    using var workbook = new ClosedXML.Excel.XLWorkbook();
                    
                    // Sheet 1: Thống kê tổng quan
                    var ws1 = workbook.Worksheets.Add("Tổng quan");
                    ws1.Cell(1, 1).Value = "CHỈ TIÊU";
                    ws1.Cell(1, 2).Value = "GIÁ TRỊ";
                    ws1.Cell(2, 1).Value = "Tổng số Vaccine";
                    ws1.Cell(2, 2).Value = tongQuan.TongSoVaccine;
                    ws1.Cell(3, 1).Value = "Tổng số Bệnh nhân";
                    ws1.Cell(3, 2).Value = tongQuan.TongSoBenhNhan;
                    ws1.Cell(4, 1).Value = "Tổng số Lịch hẹn";
                    ws1.Cell(4, 2).Value = tongQuan.TongSoLichHen;
                    ws1.Cell(5, 1).Value = "Tổng số Lượt tiêm";
                    ws1.Cell(5, 2).Value = tongQuan.TongSoLuotTiem;
                    ws1.Cell(6, 1).Value = "Đã đặt lịch";
                    ws1.Cell(6, 2).Value = tongQuan.SoLichHenDaDatLich;
                    ws1.Cell(7, 1).Value = "Đã đến khám";
                    ws1.Cell(7, 2).Value = tongQuan.SoLichHenDaDenKham;
                    ws1.Cell(8, 1).Value = "Đã hủy";
                    ws1.Cell(8, 2).Value = tongQuan.SoLichHenDaHuy;
                    ws1.Cell(9, 1).Value = "Tổng tồn kho";
                    ws1.Cell(9, 2).Value = tongQuan.TongTonKhoVaccine;
                    ws1.Range(1, 1, 1, 2).Style.Font.Bold = true;
                    ws1.Columns().AdjustToContents();

                    // Sheet 2: Top 10 Vaccine
                    var ws2 = workbook.Worksheets.Add("Top 10 Vaccine");
                    ws2.Cell(1, 1).Value = "STT";
                    ws2.Cell(1, 2).Value = "Tên Vaccine";
                    ws2.Cell(1, 3).Value = "Số lượt sử dụng";
                    int row = 2;
                    foreach (var item in top10)
                    {
                        ws2.Cell(row, 1).Value = row - 1;
                        ws2.Cell(row, 2).Value = item.TenVaccine;
                        ws2.Cell(row, 3).Value = item.SoLuotSuDung;
                        row++;
                    }
                    ws2.Range(1, 1, 1, 3).Style.Font.Bold = true;
                    ws2.Columns().AdjustToContents();

                    // Sheet 3: Vaccine sắp hết
                    var ws3 = workbook.Worksheets.Add("Vaccine sắp hết");
                    ws3.Cell(1, 1).Value = "STT";
                    ws3.Cell(1, 2).Value = "Tên Vaccine";
                    ws3.Cell(1, 3).Value = "Nhà sản xuất";
                    ws3.Cell(1, 4).Value = "Số lượng tồn kho";
                    row = 2;
                    foreach (var item in sapHet)
                    {
                        ws3.Cell(row, 1).Value = row - 1;
                        ws3.Cell(row, 2).Value = item.TenVaccine;
                        ws3.Cell(row, 3).Value = item.NhaSanXuat;
                        ws3.Cell(row, 4).Value = item.SoLuongTonKho;
                        ws3.Cell(row, 4).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightPink;
                        row++;
                    }
                    ws3.Range(1, 1, 1, 4).Style.Font.Bold = true;
                    ws3.Columns().AdjustToContents();

                    workbook.SaveAs(saveFileDialog.FileName);
                    MessageBox.Show("Export Excel thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LogManager.LogInfo($"Đã export báo cáo ra Excel: {saveFileDialog.FileName}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi export Excel: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LogManager.LogError("Lỗi khi export báo cáo", ex);
            }
        }
    }
}
