using QuanLyPhongKhamTiemChung.DAL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.BLL
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến vaccine
    /// </summary>
    public class VaccineService
    {
        private readonly VaccineRepository _repository;

        public VaccineService()
        {
            _repository = new VaccineRepository();
        }

        /// <summary>
        /// Lấy tất cả vaccine
        /// </summary>
        public async Task<List<Vaccine>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        /// <summary>
        /// Lấy vaccine theo ID
        /// </summary>
        public async Task<Vaccine?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        /// <summary>
        /// Thêm vaccine mới
        /// </summary>
        public async Task ThemVaccineAsync(Vaccine vaccine)
        {
            await _repository.InsertAsync(vaccine);
        }

        /// <summary>
        /// Cập nhật vaccine
        /// </summary>
        public async Task CapNhatVaccineAsync(string id, Vaccine vaccine)
        {
            await _repository.UpdateAsync(id, vaccine);
        }

        /// <summary>
        /// Xóa vaccine
        /// </summary>
        public async Task XoaVaccineAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }

        /// <summary>
        /// Tìm kiếm vaccine theo tên
        /// </summary>
        public async Task<List<Vaccine>> TimKiemAsync(string tenVaccine)
        {
            return await _repository.TimKiemTheoTenAsync(tenVaccine);
        }

        /// <summary>
        /// Giảm số lượng tồn kho
        /// </summary>
        public async Task GiamTonKhoAsync(string vaccineId, int soLuong)
        {
            var vaccine = await _repository.GetByIdAsync(vaccineId);
            if (vaccine != null)
            {
                vaccine.SoLuongTonKho -= soLuong;
                if (vaccine.SoLuongTonKho < 0)
                    vaccine.SoLuongTonKho = 0;
                    
                await _repository.UpdateAsync(vaccineId, vaccine);
            }
        }
    }
}
