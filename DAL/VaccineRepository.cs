using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.DAL
{
    /// <summary>
    /// Repository cho Vaccine
    /// </summary>
    public class VaccineRepository : Repository<Vaccine>
    {
        public VaccineRepository() : base("Vaccines") { }

        /// <summary>
        /// Tìm vaccine theo tên
        /// </summary>
        public async Task<List<Vaccine>> TimKiemTheoTenAsync(string tenVaccine)
        {
            return await FindAsync(v => v.TenVaccine.Contains(tenVaccine));
        }
    }
}
