using QuanLyPhongKhamTiemChung.DAL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.BLL
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến lịch hẹn
    /// </summary>
    public class LichHenService
    {
        private readonly LichHenRepository _repository;
        private readonly BenhNhanRepository _benhNhanRepository;
        private readonly VaccineRepository _vaccineRepository;

        public LichHenService()
        {
            _repository = new LichHenRepository();
            _benhNhanRepository = new BenhNhanRepository();
            _vaccineRepository = new VaccineRepository();
        }

        /// <summary>
        /// Lấy tất cả lịch hẹn với thông tin bệnh nhân và vaccine
        /// </summary>
        public async Task<List<LichHen>> GetAllWithDetailsAsync()
        {
            var lichHens = await _repository.GetAllAsync();
            await LoadDetailsAsync(lichHens);
            return lichHens;
        }

        /// <summary>
        /// Lấy lịch hẹn theo ngày
        /// </summary>
        public async Task<List<LichHen>> GetByNgayAsync(DateTime ngay)
        {
            var lichHens = await _repository.GetByNgayAsync(ngay);
            await LoadDetailsAsync(lichHens);
            return lichHens;
        }

        /// <summary>
        /// Lấy lịch hẹn theo trạng thái
        /// </summary>
        public async Task<List<LichHen>> GetByTrangThaiAsync(string trangThai)
        {
            var lichHens = await _repository.GetByTrangThaiAsync(trangThai);
            await LoadDetailsAsync(lichHens);
            return lichHens;
        }

        /// <summary>
        /// Thêm lịch hẹn mới
        /// </summary>
        public async Task ThemLichHenAsync(LichHen lichHen)
        {
            lichHen.TrangThai = "DaDatLich";
            await _repository.InsertAsync(lichHen);
        }

        /// <summary>
        /// Cập nhật lịch hẹn
        /// </summary>
        public async Task CapNhatLichHenAsync(string id, LichHen lichHen)
        {
            await _repository.UpdateAsync(id, lichHen);
        }

        /// <summary>
        /// Cập nhật trạng thái lịch hẹn
        /// </summary>
        public async Task CapNhatTrangThaiAsync(string id, string trangThai)
        {
            var lichHen = await _repository.GetByIdAsync(id);
            if (lichHen != null)
            {
                lichHen.TrangThai = trangThai;
                await _repository.UpdateAsync(id, lichHen);
            }
        }

        /// <summary>
        /// Xóa lịch hẹn
        /// </summary>
        public async Task XoaLichHenAsync(string id)
        {
            await _repository.DeleteAsync(id);
        }

        /// <summary>
        /// Load thông tin chi tiết bệnh nhân và vaccine
        /// </summary>
        private async Task LoadDetailsAsync(List<LichHen> lichHens)
        {
            foreach (var lichHen in lichHens)
            {
                var benhNhan = await _benhNhanRepository.GetByIdAsync(lichHen.BenhNhanId);
                var vaccine = await _vaccineRepository.GetByIdAsync(lichHen.VaccineId);

                lichHen.TenBenhNhan = benhNhan?.HoTen ?? "Không xác định";
                lichHen.TenVaccine = vaccine?.TenVaccine ?? "Không xác định";
            }
        }
    }
}
