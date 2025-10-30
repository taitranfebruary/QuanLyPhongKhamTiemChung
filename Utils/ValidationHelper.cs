using System.Text.RegularExpressions;

namespace QuanLyPhongKhamTiemChung.Utils
{
    /// <summary>
    /// Lớp tiện ích để validate dữ liệu đầu vào
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Kiểm tra chuỗi có rỗng không
        /// </summary>
        public static bool IsNotEmpty(string? value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Kiểm tra số điện thoại hợp lệ (10-11 chữ số)
        /// </summary>
        public static bool IsValidPhoneNumber(string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            return Regex.IsMatch(phoneNumber, @"^[0-9]{10,11}$");
        }

        /// <summary>
        /// Kiểm tra số nguyên dương
        /// </summary>
        public static bool IsPositiveInteger(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return int.TryParse(value, out int number) && number > 0;
        }

        /// <summary>
        /// Hiển thị lỗi validation trên ErrorProvider
        /// </summary>
        public static void ShowError(ErrorProvider errorProvider, Control control, string message)
        {
            errorProvider.SetError(control, message);
        }

        /// <summary>
        /// Xóa lỗi validation trên ErrorProvider
        /// </summary>
        public static void ClearError(ErrorProvider errorProvider, Control control)
        {
            errorProvider.SetError(control, string.Empty);
        }
    }
}
