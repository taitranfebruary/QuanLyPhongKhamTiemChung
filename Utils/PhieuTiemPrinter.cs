using System.Drawing.Printing;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.Utils
{
    /// <summary>
    /// Lớp tiện ích để in phiếu tiêm chủng
    /// </summary>
    public class PhieuTiemPrinter
    {
        private PhieuTiemChung _phieuTiem;
        private LichHen _lichHen;
        private BenhNhan _benhNhan;
        private Vaccine _vaccine;

        public PhieuTiemPrinter(PhieuTiemChung phieuTiem, LichHen lichHen, BenhNhan benhNhan, Vaccine vaccine)
        {
            _phieuTiem = phieuTiem;
            _lichHen = lichHen;
            _benhNhan = benhNhan;
            _vaccine = vaccine;
        }

        /// <summary>
        /// Hiển thị dialog in
        /// </summary>
        public void Print()
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(PrintPage);

            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDoc;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
            }
        }

        /// <summary>
        /// Xem trước khi in
        /// </summary>
        public void PrintPreview()
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += new PrintPageEventHandler(PrintPage);

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = printDoc;
            previewDialog.ShowDialog();
        }

        /// <summary>
        /// Vẽ nội dung phiếu tiêm
        /// </summary>
        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font headerFont = new Font("Arial", 12, FontStyle.Bold);
            Font normalFont = new Font("Arial", 11);
            Font smallFont = new Font("Arial", 9);
            
            int x = 50;
            int y = 50;
            int lineHeight = 30;

            // Header
            g.DrawString("PHÒNG KHÁM TIÊM CHỦNG", titleFont, Brushes.Blue, x + 150, y);
            y += 40;
            g.DrawString("PHIẾU TIÊM CHỦNG", titleFont, Brushes.Black, x + 180, y);
            y += 40;

            // Đường kẻ phân cách
            g.DrawLine(Pens.Black, x, y, 750, y);
            y += 20;

            // Thông tin bệnh nhân
            g.DrawString("THÔNG TIN BỆNH NHÂN", headerFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Họ và tên: {_benhNhan.HoTen}", normalFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Ngày sinh: {_benhNhan.NgaySinh:dd/MM/yyyy}", normalFont, Brushes.Black, x, y);
            g.DrawString($"Giới tính: {_benhNhan.GioiTinh}", normalFont, Brushes.Black, x + 300, y);
            y += lineHeight;
            
            g.DrawString($"Địa chỉ: {_benhNhan.DiaChi}", normalFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Số điện thoại: {_benhNhan.SoDienThoai}", normalFont, Brushes.Black, x, y);
            y += lineHeight + 10;

            // Đường kẻ
            g.DrawLine(Pens.Gray, x, y, 750, y);
            y += 20;

            // Thông tin tiêm chủng
            g.DrawString("THÔNG TIN TIÊM CHỦNG", headerFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Tên vaccine: {_vaccine.TenVaccine}", normalFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Nhà sản xuất: {_vaccine.NhaSanXuat}", normalFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Số lô vaccine: {_phieuTiem.SoLoVaccine}", normalFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Ngày tiêm: {_phieuTiem.NgayTiem:dd/MM/yyyy HH:mm}", normalFont, Brushes.Black, x, y);
            y += lineHeight;
            
            g.DrawString($"Bác sĩ thực hiện: {_phieuTiem.TenBacSi}", normalFont, Brushes.Black, x, y);
            y += lineHeight;
            
            if (!string.IsNullOrEmpty(_phieuTiem.GhiChu))
            {
                g.DrawString($"Ghi chú: {_phieuTiem.GhiChu}", normalFont, Brushes.Black, x, y);
                y += lineHeight;
            }
            
            y += 30;

            // Đường kẻ
            g.DrawLine(Pens.Gray, x, y, 750, y);
            y += 20;

            // Lưu ý
            g.DrawString("LƯU Ý:", headerFont, Brushes.Red, x, y);
            y += lineHeight;
            g.DrawString("- Theo dõi sức khỏe sau tiêm trong vòng 30 phút", smallFont, Brushes.Black, x, y);
            y += 20;
            g.DrawString("- Báo ngay với bác sĩ nếu có phản ứng bất thường", smallFont, Brushes.Black, x, y);
            y += 20;
            g.DrawString("- Giữ phiếu này để theo dõi lịch sử tiêm chủng", smallFont, Brushes.Black, x, y);
            y += 40;

            // Chữ ký
            g.DrawString($"Ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}", normalFont, Brushes.Black, x + 400, y);
            y += lineHeight;
            g.DrawString("Bác sĩ", normalFont, Brushes.Black, x + 500, y);
            y += lineHeight;
            g.DrawString("(Ký và ghi rõ họ tên)", smallFont, Brushes.Black, x + 450, y);
        }
    }
}
