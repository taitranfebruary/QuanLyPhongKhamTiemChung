using QuanLyPhongKhamTiemChung.DAL;
using QuanLyPhongKhamTiemChung.Models;
using QuanLyPhongKhamTiemChung.Utils;

namespace QuanLyPhongKhamTiemChung.BLL
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến người dùng
    /// </summary>
    public class NguoiDungService
    {
        private readonly NguoiDungRepository _repository;

        public NguoiDungService()
        {
            _repository = new NguoiDungRepository();
        }

        /// <summary>
        /// Đăng nhập
        /// </summary>
        public async Task<NguoiDung?> DangNhapAsync(string tenDangNhap, string matKhau)
        {
            var nguoiDung = await _repository.GetByTenDangNhapAsync(tenDangNhap);
            
            if (nguoiDung != null && PasswordHelper.VerifyPassword(matKhau, nguoiDung.MatKhau))
            {
                return nguoiDung;
            }

            return null;
        }

        /// <summary>
        /// Thêm người dùng mới
        /// </summary>
        public async Task ThemNguoiDungAsync(NguoiDung nguoiDung)
        {
            // Hash mật khẩu trước khi lưu
            nguoiDung.MatKhau = PasswordHelper.HashPassword(nguoiDung.MatKhau);
            await _repository.InsertAsync(nguoiDung);
        }

        /// <summary>
        /// Lấy tất cả người dùng
        /// </summary>
        public async Task<List<NguoiDung>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
