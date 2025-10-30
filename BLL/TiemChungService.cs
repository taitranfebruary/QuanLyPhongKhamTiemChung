using QuanLyPhongKhamTiemChung.DAL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.BLL
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến tiêm chủng
    /// </summary>
    public class TiemChungService
    {
        private readonly PhieuTiemChungRepository _repository;
        private readonly LichHenService _lichHenService;
        private readonly VaccineService _vaccineService;

        public TiemChungService()
        {
            _repository = new PhieuTiemChungRepository();
            _lichHenService = new LichHenService();
            _vaccineService = new VaccineService();
        }

        /// <summary>
        /// Thực hiện tiêm chủng
        /// </summary>
        public async Task<bool> ThucHienTiemAsync(PhieuTiemChung phieuTiem, string lichHenId, string vaccineId)
        {
            try
            {
                // Tạo phiếu tiêm
                phieuTiem.LichHenId = lichHenId;
                phieuTiem.NgayTiem = DateTime.Now;
                await _repository.InsertAsync(phieuTiem);

                // Cập nhật trạng thái lịch hẹn
                await _lichHenService.CapNhatTrangThaiAsync(lichHenId, "DaDenKham");

                // Giảm tồn kho vaccine
                await _vaccineService.GiamTonKhoAsync(vaccineId, 1);

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Lấy tất cả phiếu tiêm
        /// </summary>
        public async Task<List<PhieuTiemChung>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        /// <summary>
        /// Lấy phiếu tiêm theo lịch hẹn
        /// </summary>
        public async Task<PhieuTiemChung?> GetByLichHenIdAsync(string lichHenId)
        {
            return await _repository.GetByLichHenIdAsync(lichHenId);
        }
    }
}
