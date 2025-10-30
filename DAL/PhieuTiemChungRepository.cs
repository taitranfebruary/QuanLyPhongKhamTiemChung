using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.DAL
{
    /// <summary>
    /// Repository cho PhieuTiemChung
    /// </summary>
    public class PhieuTiemChungRepository : Repository<PhieuTiemChung>
    {
        public PhieuTiemChungRepository() : base("PhieuTiemChungs") { }

        /// <summary>
        /// Lấy phiếu tiêm theo lịch hẹn
        /// </summary>
        public async Task<PhieuTiemChung?> GetByLichHenIdAsync(string lichHenId)
        {
            var list = await FindAsync(p => p.LichHenId == lichHenId);
            return list.FirstOrDefault();
        }
    }
}
