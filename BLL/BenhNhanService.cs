using QuanLyPhongKhamTiemChung.DAL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.BLL
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến bệnh nhân
    /// </summary>
    public class BenhNhanService
    {
        private readonly BenhNhanRepository _repository;

        public BenhNhanService()
        {
            _repository = new BenhNhanRepository();
        }

        /// <summary>
        /// Lấy tất cả bệnh nhân
        /// </summary>
        public async Task<List<BenhNhan>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        /// <summary>
        /// Lấy bệnh nhân theo ID
        /// </summary>
        public async Task<BenhNhan?> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        /// <summary>
        /// Thêm bệnh nhân mới
        /// </summary>
        public async Task ThemBenhNhanAsync(BenhNhan benhNhan)
        {
            await _repository.InsertAsync(benhNhan);
        }

        /// <summary>
        /// Cập nhật bệnh nhân
        /// </summary>
        public async Task CapNhatBenhNhanAsync(string id, BenhNhan benhNhan)
        {
            await _repository.UpdateAsync(id, benhNhan);
        }

        /// <summary>
        /// Xóa bệnh nhân
        /// </summary>
        public async Task XoaBenhNhanAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }

        /// <summary>
        /// Tìm kiếm bệnh nhân
        /// </summary>
        public async Task<List<BenhNhan>> TimKiemAsync(string keyword)
        {
            return await _repository.TimKiemAsync(keyword);
        }
    }
}
