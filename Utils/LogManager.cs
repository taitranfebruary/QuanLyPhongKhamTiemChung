using Serilog;

namespace QuanLyPhongKhamTiemChung.Utils
{
    /// <summary>
    /// Lớp quản lý logging cho hệ thống
    /// </summary>
    public static class LogManager
    {
        private static ILogger? _logger;

        /// <summary>
        /// Khởi tạo logger
        /// </summary>
        public static void Initialize()
        {
            _logger = new LoggerConfiguration()
                .WriteTo.File(
                    path: "Logs/app-.log",
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                )
                .CreateLogger();

            _logger.Information("=== Hệ thống khởi động ===");
        }

        /// <summary>
        /// Ghi log thông tin
        /// </summary>
        public static void LogInfo(string message, string? user = null)
        {
            var logMessage = user != null ? $"[{user}] {message}" : message;
            _logger?.Information(logMessage);
        }

        /// <summary>
        /// Ghi log cảnh báo
        /// </summary>
        public static void LogWarning(string message, string? user = null)
        {
            var logMessage = user != null ? $"[{user}] {message}" : message;
            _logger?.Warning(logMessage);
        }

        /// <summary>
        /// Ghi log lỗi
        /// </summary>
        public static void LogError(string message, Exception? ex = null, string? user = null)
        {
            var logMessage = user != null ? $"[{user}] {message}" : message;
            if (ex != null)
                _logger?.Error(ex, logMessage);
            else
                _logger?.Error(logMessage);
        }

        /// <summary>
        /// Ghi log hoạt động người dùng
        /// </summary>
        public static void LogUserActivity(string username, string action, string details = "")
        {
            var message = string.IsNullOrEmpty(details) 
                ? $"Người dùng '{username}' đã {action}"
                : $"Người dùng '{username}' đã {action}: {details}";
            _logger?.Information(message);
        }

        /// <summary>
        /// Đóng logger
        /// </summary>
        public static void Close()
        {
            _logger?.Information("=== Hệ thống đóng ===");
            Log.CloseAndFlush();
        }
    }
}
