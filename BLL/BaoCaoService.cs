using QuanLyPhongKhamTiemChung.DAL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.BLL
{
    /// <summary>
    /// Service xử lý báo cáo và thống kê
    /// </summary>
    public class BaoCaoService
    {
        private readonly VaccineRepository _vaccineRepo;
        private readonly BenhNhanRepository _benhNhanRepo;
        private readonly LichHenRepository _lichHenRepo;
        private readonly PhieuTiemChungRepository _phieuTiemRepo;

        public BaoCaoService()
        {
            _vaccineRepo = new VaccineRepository();
            _benhNhanRepo = new BenhNhanRepository();
            _lichHenRepo = new LichHenRepository();
            _phieuTiemRepo = new PhieuTiemChungRepository();
        }

        /// <summary>
        /// Thống kê tổng quan hệ thống
        /// </summary>
        public async Task<ThongKeTongQuan> GetThongKeTongQuanAsync()
        {
            var vaccines = await _vaccineRepo.GetAllAsync();
            var benhNhans = await _benhNhanRepo.GetAllAsync();
            var lichHens = await _lichHenRepo.GetAllAsync();
            var phieuTiems = await _phieuTiemRepo.GetAllAsync();

            return new ThongKeTongQuan
            {
                TongSoVaccine = vaccines.Count,
                TongSoBenhNhan = benhNhans.Count,
                TongSoLichHen = lichHens.Count,
                TongSoLuotTiem = phieuTiems.Count,
                SoLichHenDaDatLich = lichHens.Count(l => l.TrangThai == "DaDatLich"),
                SoLichHenDaDenKham = lichHens.Count(l => l.TrangThai == "DaDenKham"),
                SoLichHenDaHuy = lichHens.Count(l => l.TrangThai == "DaHuy"),
                TongTonKhoVaccine = vaccines.Sum(v => v.SoLuongTonKho)
            };
        }

        /// <summary>
        /// Thống kê theo tháng
        /// </summary>
        public async Task<List<ThongKeTheoThang>> GetThongKeTheoThangAsync(int nam)
        {
            var phieuTiems = await _phieuTiemRepo.GetAllAsync();
            
            var thongKe = new List<ThongKeTheoThang>();
            for (int thang = 1; thang <= 12; thang++)
            {
                var soLuot = phieuTiems.Count(p => 
                    p.NgayTiem.Year == nam && p.NgayTiem.Month == thang);
                
                thongKe.Add(new ThongKeTheoThang
                {
                    Thang = thang,
                    Nam = nam,
                    SoLuotTiem = soLuot
                });
            }
            
            return thongKe;
        }

        /// <summary>
        /// Thống kê vaccine được sử dụng nhiều nhất
        /// </summary>
        public async Task<List<ThongKeVaccine>> GetTop10VaccineAsync()
        {
            var lichHens = await _lichHenRepo.GetAllAsync();
            var vaccines = await _vaccineRepo.GetAllAsync();

            var thongKe = lichHens
                .Where(l => l.TrangThai == "DaDenKham")
                .GroupBy(l => l.VaccineId)
                .Select(g => new ThongKeVaccine
                {
                    VaccineId = g.Key,
                    TenVaccine = vaccines.FirstOrDefault(v => v.Id == g.Key)?.TenVaccine ?? "Unknown",
                    SoLuotSuDung = g.Count()
                })
                .OrderByDescending(t => t.SoLuotSuDung)
                .Take(10)
                .ToList();

            return thongKe;
        }

        /// <summary>
        /// Danh sách vaccine sắp hết hàng
        /// </summary>
        public async Task<List<Vaccine>> GetVaccineSapHetAsync(int nguongCanh = 20)
        {
            var vaccines = await _vaccineRepo.GetAllAsync();
            return vaccines.Where(v => v.SoLuongTonKho <= nguongCanh).ToList();
        }
    }

    /// <summary>
    /// Model thống kê tổng quan
    /// </summary>
    public class ThongKeTongQuan
    {
        public int TongSoVaccine { get; set; }
        public int TongSoBenhNhan { get; set; }
        public int TongSoLichHen { get; set; }
        public int TongSoLuotTiem { get; set; }
        public int SoLichHenDaDatLich { get; set; }
        public int SoLichHenDaDenKham { get; set; }
        public int SoLichHenDaHuy { get; set; }
        public int TongTonKhoVaccine { get; set; }
    }

    /// <summary>
    /// Model thống kê theo tháng
    /// </summary>
    public class ThongKeTheoThang
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public int SoLuotTiem { get; set; }
    }

    /// <summary>
    /// Model thống kê vaccine
    /// </summary>
    public class ThongKeVaccine
    {
        public string VaccineId { get; set; } = string.Empty;
        public string TenVaccine { get; set; } = string.Empty;
        public int SoLuotSuDung { get; set; }
    }
}
