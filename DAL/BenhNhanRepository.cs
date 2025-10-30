using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.DAL
{
    /// <summary>
    /// Repository cho BenhNhan
    /// </summary>
    public class BenhNhanRepository : Repository<BenhNhan>
    {
        public BenhNhanRepository() : base("BenhNhans") { }

        /// <summary>
        /// Tìm bệnh nhân theo tên hoặc số điện thoại
        /// </summary>
        public async Task<List<BenhNhan>> TimKiemAsync(string keyword)
        {
            return await FindAsync(b => 
                b.HoTen.Contains(keyword) || 
                (b.SoDienThoai != null && b.SoDienThoai.Contains(keyword)));
        }
    }
}
