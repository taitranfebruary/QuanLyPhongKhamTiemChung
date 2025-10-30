using ClosedXML.Excel;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.Utils
{
    /// <summary>
    /// Lớp tiện ích để export dữ liệu ra Excel
    /// </summary>
    public static class ExcelExporter
    {
        /// <summary>
        /// Export danh sách vaccine ra Excel
        /// </summary>
        public static void ExportVaccines(List<Vaccine> vaccines, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Danh sách Vaccine");

            // Header
            worksheet.Cell(1, 1).Value = "STT";
            worksheet.Cell(1, 2).Value = "Tên Vaccine";
            worksheet.Cell(1, 3).Value = "Nhà sản xuất";
            worksheet.Cell(1, 4).Value = "Số liều";
            worksheet.Cell(1, 5).Value = "Số lượng tồn kho";
            worksheet.Cell(1, 6).Value = "Mô tả";

            // Style header
            var headerRange = worksheet.Range(1, 1, 1, 6);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Data
            int row = 2;
            int stt = 1;
            foreach (var vaccine in vaccines)
            {
                worksheet.Cell(row, 1).Value = stt++;
                worksheet.Cell(row, 2).Value = vaccine.TenVaccine;
                worksheet.Cell(row, 3).Value = vaccine.NhaSanXuat;
                worksheet.Cell(row, 4).Value = vaccine.SoLieu;
                worksheet.Cell(row, 5).Value = vaccine.SoLuongTonKho;
                worksheet.Cell(row, 6).Value = vaccine.MoTa ?? "";
                row++;
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            workbook.SaveAs(filePath);
        }

        /// <summary>
        /// Export danh sách bệnh nhân ra Excel
        /// </summary>
        public static void ExportBenhNhans(List<BenhNhan> benhNhans, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Danh sách Bệnh nhân");

            // Header
            worksheet.Cell(1, 1).Value = "STT";
            worksheet.Cell(1, 2).Value = "Họ tên";
            worksheet.Cell(1, 3).Value = "Ngày sinh";
            worksheet.Cell(1, 4).Value = "Giới tính";
            worksheet.Cell(1, 5).Value = "Địa chỉ";
            worksheet.Cell(1, 6).Value = "Số điện thoại";

            // Style header
            var headerRange = worksheet.Range(1, 1, 1, 6);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGreen;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Data
            int row = 2;
            int stt = 1;
            foreach (var bn in benhNhans)
            {
                worksheet.Cell(row, 1).Value = stt++;
                worksheet.Cell(row, 2).Value = bn.HoTen;
                worksheet.Cell(row, 3).Value = bn.NgaySinh.ToString("dd/MM/yyyy");
                worksheet.Cell(row, 4).Value = bn.GioiTinh;
                worksheet.Cell(row, 5).Value = bn.DiaChi ?? "";
                worksheet.Cell(row, 6).Value = bn.SoDienThoai ?? "";
                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        /// <summary>
        /// Export danh sách lịch hẹn ra Excel
        /// </summary>
        public static void ExportLichHens(List<LichHen> lichHens, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Danh sách Lịch hẹn");

            // Header
            worksheet.Cell(1, 1).Value = "STT";
            worksheet.Cell(1, 2).Value = "Bệnh nhân";
            worksheet.Cell(1, 3).Value = "Vaccine";
            worksheet.Cell(1, 4).Value = "Thời gian hẹn";
            worksheet.Cell(1, 5).Value = "Trạng thái";

            // Style header
            var headerRange = worksheet.Range(1, 1, 1, 5);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightYellow;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Data
            int row = 2;
            int stt = 1;
            foreach (var lh in lichHens)
            {
                worksheet.Cell(row, 1).Value = stt++;
                worksheet.Cell(row, 2).Value = lh.TenBenhNhan ?? "";
                worksheet.Cell(row, 3).Value = lh.TenVaccine ?? "";
                worksheet.Cell(row, 4).Value = lh.ThoiGianHen.ToString("dd/MM/yyyy HH:mm");
                worksheet.Cell(row, 5).Value = GetTrangThaiText(lh.TrangThai);
                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        /// <summary>
        /// Chuyển đổi trạng thái sang tiếng Việt
        /// </summary>
        private static string GetTrangThaiText(string trangThai)
        {
            return trangThai switch
            {
                "DaDatLich" => "Đã đặt lịch",
                "DaDenKham" => "Đã đến khám",
                "DaHuy" => "Đã hủy",
                _ => trangThai
            };
        }
    }
}
