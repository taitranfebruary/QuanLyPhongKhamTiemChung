using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.DAL
{
    /// <summary>
    /// Repository cho NguoiDung
    /// </summary>
    public class NguoiDungRepository : Repository<NguoiDung>
    {
        public NguoiDungRepository() : base("NguoiDung") { }

        /// <summary>
        /// Tìm người dùng theo tên đăng nhập
        /// </summary>
        public async Task<NguoiDung?> GetByTenDangNhapAsync(string tenDangNhap)
        {
            var list = await FindAsync(u => u.TenDangNhap == tenDangNhap);
            return list.FirstOrDefault();
        }
    }
}
