using QuanLyPhongKhamTiemChung.BLL;
using QuanLyPhongKhamTiemChung.Models;
using QuanLyPhongKhamTiemChung.Utils;

namespace QuanLyPhongKhamTiemChung.GUI
{
    /// <summary>
    /// Form đăng nhập
    /// </summary>
    public partial class frmLogin : Form
    {
        private readonly NguoiDungService _nguoiDungService;

        public NguoiDung? NguoiDungHienTai { get; private set; }

        public frmLogin()
        {
            InitializeComponent();
            _nguoiDungService = new NguoiDungService();
        }

        /// <summary>
        /// Xử lý sự kiện click nút Đăng nhập
        /// </summary>
        private async void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Validate dữ liệu
            if (!ValidateInput())
                return;

            try
            {
                // Thực hiện đăng nhập
                var nguoiDung = await _nguoiDungService.DangNhapAsync(
                    txtTenDangNhap.Text.Trim(),
                    txtMatKhau.Text);

                if (nguoiDung != null)
                {
                    NguoiDungHienTai = nguoiDung;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!",
                        "Lỗi đăng nhập",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối: {ex.Message}\n\nVui lòng kiểm tra:\n" +
                    "1. MongoDB đã được cài đặt và đang chạy\n" +
                    "2. Chuỗi kết nối trong App.config đúng",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xử lý sự kiện click nút Thoát
        /// </summary>
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        /// <summary>
        /// Validate dữ liệu đầu vào
        /// </summary>
        private bool ValidateInput()
        {
            bool isValid = true;

            // Kiểm tra tên đăng nhập
            if (!ValidationHelper.IsNotEmpty(txtTenDangNhap.Text))
            {
                ValidationHelper.ShowError(errorProvider, txtTenDangNhap, "Vui lòng nhập tên đăng nhập");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtTenDangNhap);
            }

            // Kiểm tra mật khẩu
            if (!ValidationHelper.IsNotEmpty(txtMatKhau.Text))
            {
                ValidationHelper.ShowError(errorProvider, txtMatKhau, "Vui lòng nhập mật khẩu");
                isValid = false;
            }
            else
            {
                ValidationHelper.ClearError(errorProvider, txtMatKhau);
            }

            return isValid;
        }
    }
}
