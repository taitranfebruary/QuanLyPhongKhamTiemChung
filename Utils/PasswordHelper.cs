using System.Security.Cryptography;
using System.Text;

namespace QuanLyPhongKhamTiemChung.Utils
{
    /// <summary>
    /// Lớp tiện ích để hash mật khẩu
    /// </summary>
    public static class PasswordHelper
    {
        /// <summary>
        /// Hash mật khẩu sử dụng SHA256
        /// </summary>
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Kiểm tra mật khẩu có khớp với hash không
        /// </summary>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            string hashOfInput = HashPassword(password);
            return StringComparer.OrdinalIgnoreCase.Compare(hashOfInput, hashedPassword) == 0;
        }
    }
}
