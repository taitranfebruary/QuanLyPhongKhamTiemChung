using QuanLyPhongKhamTiemChung.BLL;
using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.Utils
{
    /// <summary>
    /// Lớp tạo dữ liệu mẫu cho hệ thống
    /// </summary>
    public static class DataSeeder
    {
        /// <summary>
        /// Tạo dữ liệu mẫu
        /// </summary>
        public static async Task SeedDataAsync()
        {
            try
            {
                await SeedNguoiDungAsync();
                await SeedVaccinesAsync();
                await SeedBenhNhansAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tạo dữ liệu mẫu: {ex.Message}");
            }
        }

        /// <summary>
        /// Tạo người dùng mẫu
        /// </summary>
        private static async Task SeedNguoiDungAsync()
        {
            var nguoiDungService = new NguoiDungService();
            var existingUsers = await nguoiDungService.GetAllAsync();

            // Kiểm tra xem đã có người dùng chưa
            if (existingUsers.Count == 0)
            {
                // Tạo tài khoản Admin
                await nguoiDungService.ThemNguoiDungAsync(new NguoiDung
                {
                    TenDangNhap = "admin",
                    MatKhau = "admin123", // Sẽ được hash trong service
                    VaiTro = "Admin",
                    HoTen = "Quản trị viên"
                });

                // Tạo tài khoản Bác sĩ
                await nguoiDungService.ThemNguoiDungAsync(new NguoiDung
                {
                    TenDangNhap = "bacsi",
                    MatKhau = "123456",
                    VaiTro = "BacSi",
                    HoTen = "Bác sĩ Nguyễn Văn A"
                });

                // Tạo tài khoản Lễ tân
                await nguoiDungService.ThemNguoiDungAsync(new NguoiDung
                {
                    TenDangNhap = "letan",
                    MatKhau = "123456",
                    VaiTro = "LeTan",
                    HoTen = "Lễ tân Trần Thị B"
                });
            }
        }

        /// <summary>
        /// Tạo vaccine mẫu
        /// </summary>
        private static async Task SeedVaccinesAsync()
        {
            var vaccineService = new VaccineService();
            var existingVaccines = await vaccineService.GetAllAsync();

            if (existingVaccines.Count == 0)
            {
                var vaccines = new List<Vaccine>
                {
                    new Vaccine
                    {
                        TenVaccine = "Vắc xin COVID-19 Pfizer",
                        NhaSanXuat = "Pfizer-BioNTech",
                        SoLieu = 2,
                        MoTa = "Vắc xin phòng COVID-19, tiêm 2 mũi cách nhau 21 ngày",
                        SoLuongTonKho = 100
                    },
                    new Vaccine
                    {
                        TenVaccine = "Vắc xin viêm gan B",
                        NhaSanXuat = "GSK",
                        SoLieu = 3,
                        MoTa = "Vắc xin phòng viêm gan B cho trẻ em và người lớn",
                        SoLuongTonKho = 150
                    },
                    new Vaccine
                    {
                        TenVaccine = "Vắc xin sởi - quai bị - rubella (MMR)",
                        NhaSanXuat = "Merck",
                        SoLieu = 2,
                        MoTa = "Vắc xin phòng sởi, quai bị và rubella",
                        SoLuongTonKho = 80
                    },
                    new Vaccine
                    {
                        TenVaccine = "Vắc xin cúm mùa",
                        NhaSanXuat = "Sanofi Pasteur",
                        SoLieu = 1,
                        MoTa = "Vắc xin phòng cúm mùa, tiêm hàng năm",
                        SoLuongTonKho = 200
                    },
                    new Vaccine
                    {
                        TenVaccine = "Vắc xin bại liệt (IPV)",
                        NhaSanXuat = "Vabiotech",
                        SoLieu = 4,
                        MoTa = "Vắc xin phòng bại liệt dạng tiêm",
                        SoLuongTonKho = 120
                    }
                };

                foreach (var vaccine in vaccines)
                {
                    await vaccineService.ThemVaccineAsync(vaccine);
                }
            }
        }

        /// <summary>
        /// Tạo bệnh nhân mẫu
        /// </summary>
        private static async Task SeedBenhNhansAsync()
        {
            var benhNhanService = new BenhNhanService();
            var existingBenhNhans = await benhNhanService.GetAllAsync();

            if (existingBenhNhans.Count == 0)
            {
                var benhNhans = new List<BenhNhan>
                {
                    new BenhNhan
                    {
                        HoTen = "Nguyễn Văn Minh",
                        NgaySinh = new DateTime(1990, 5, 15),
                        GioiTinh = "Nam",
                        DiaChi = "123 Đường Lê Lợi, Q1, TP.HCM",
                        SoDienThoai = "0901234567"
                    },
                    new BenhNhan
                    {
                        HoTen = "Trần Thị Lan",
                        NgaySinh = new DateTime(1985, 8, 20),
                        GioiTinh = "Nữ",
                        DiaChi = "456 Đường Nguyễn Huệ, Q1, TP.HCM",
                        SoDienThoai = "0912345678"
                    },
                    new BenhNhan
                    {
                        HoTen = "Lê Hoàng Nam",
                        NgaySinh = new DateTime(2015, 3, 10),
                        GioiTinh = "Nam",
                        DiaChi = "789 Đường Trần Hưng Đạo, Q5, TP.HCM",
                        SoDienThoai = "0923456789"
                    },
                    new BenhNhan
                    {
                        HoTen = "Phạm Thị Hương",
                        NgaySinh = new DateTime(1992, 11, 25),
                        GioiTinh = "Nữ",
                        DiaChi = "321 Đường Võ Văn Tần, Q3, TP.HCM",
                        SoDienThoai = "0934567890"
                    }
                };

                foreach (var benhNhan in benhNhans)
                {
                    await benhNhanService.ThemBenhNhanAsync(benhNhan);
                }
            }
        }
    }
}
