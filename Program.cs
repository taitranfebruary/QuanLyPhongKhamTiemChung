using QuanLyPhongKhamTiemChung.GUI;
using QuanLyPhongKhamTiemChung.Utils;

namespace QuanLyPhongKhamTiemChung
{
    /// <summary>
    /// Lớp khởi động ứng dụng
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Điểm bắt đầu chính của ứng dụng
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Khởi tạo logging system
            LogManager.Initialize();
            
            ApplicationConfiguration.Initialize();

            // Tạo dữ liệu mẫu nếu cần
            try
            {
                LogManager.LogInfo("Bắt đầu seed dữ liệu mẫu");
                
                // Chạy data seeding đồng bộ
                Task.Run(async () =>
                {
                    await DataSeeder.SeedDataAsync();
                }).GetAwaiter().GetResult();
                
                LogManager.LogInfo("Hoàn thành seed dữ liệu mẫu");
            }
            catch (Exception ex)
            {
                LogManager.LogError("Lỗi khi seed dữ liệu mẫu", ex);
                
                MessageBox.Show(
                    $"Không thể tạo dữ liệu mẫu:\n{ex.Message}\n\n" +
                    "Vui lòng kiểm tra:\n" +
                    "1. MongoDB đã được cài đặt và đang chạy\n" +
                    "2. Chuỗi kết nối trong App.config đúng\n\n" +
                    "Ứng dụng sẽ tiếp tục chạy nhưng có thể không có dữ liệu mẫu.",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            try
            {
                // Hiển thị form đăng nhập
                var loginForm = new frmLogin();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    LogManager.LogUserActivity(
                        loginForm.NguoiDungHienTai!.TenDangNhap, 
                        "đăng nhập hệ thống", 
                        $"Vai trò: {loginForm.NguoiDungHienTai.VaiTro}");
                    
                    // Đăng nhập thành công, mở form chính
                    var mainForm = new frmMain(loginForm.NguoiDungHienTai!);
                    Application.Run(mainForm);
                }
            }
            finally
            {
                // Đóng logging khi ứng dụng kết thúc
                LogManager.Close();
            }
        }
    }
}
