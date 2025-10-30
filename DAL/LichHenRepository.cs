using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.DAL
{
    /// <summary>
    /// Repository cho LichHen
    /// </summary>
    public class LichHenRepository : Repository<LichHen>
    {
        public LichHenRepository() : base("LichHens") { }

        /// <summary>
        /// Lấy lịch hẹn theo ngày
        /// </summary>
        public async Task<List<LichHen>> GetByNgayAsync(DateTime ngay)
        {
            var startDate = ngay.Date;
            var endDate = startDate.AddDays(1);
            return await FindAsync(l => l.ThoiGianHen >= startDate && l.ThoiGianHen < endDate);
        }

        /// <summary>
        /// Lấy lịch hẹn theo trạng thái
        /// </summary>
        public async Task<List<LichHen>> GetByTrangThaiAsync(string trangThai)
        {
            return await FindAsync(l => l.TrangThai == trangThai);
        }

        /// <summary>
        /// Lấy lịch hẹn theo bệnh nhân
        /// </summary>
        public async Task<List<LichHen>> GetByBenhNhanIdAsync(string benhNhanId)
        {
            return await FindAsync(l => l.BenhNhanId == benhNhanId);
        }
    }
}
