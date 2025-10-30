using QuanLyPhongKhamTiemChung.Models;

namespace QuanLyPhongKhamTiemChung.GUI
{
    /// <summary>
    /// Form chính của ứng dụng
    /// </summary>
    public partial class frmMain : Form
    {
        private NguoiDung _nguoiDungHienTai;

        public frmMain(NguoiDung nguoiDung)
        {
            InitializeComponent();
            _nguoiDungHienTai = nguoiDung;
            ConfigureMenuByRole();
            UpdateStatusBar();
        }

        /// <summary>
        /// Cấu hình menu theo vai trò
        /// </summary>
        private void ConfigureMenuByRole()
        {
            // Mặc định ẩn tất cả
            mnuQuanLyVaccine.Visible = false;
            mnuQuanLyBenhNhan.Visible = false;
            mnuQuanLyLichHen.Visible = false;
            mnuTiemChung.Visible = false;
            mnuBaoCao.Visible = false;

            // Hiển thị menu theo vai trò
            switch (_nguoiDungHienTai.VaiTro)
            {
                case "Admin":
                    mnuQuanLyVaccine.Visible = true;
                    mnuQuanLyBenhNhan.Visible = true;
                    mnuQuanLyLichHen.Visible = true;
                    mnuTiemChung.Visible = true;
                    mnuBaoCao.Visible = true;
                    break;

                case "LeTan":
                    mnuQuanLyBenhNhan.Visible = true;
                    mnuQuanLyLichHen.Visible = true;
                    mnuBaoCao.Visible = true;
                    break;

                case "BacSi":
                    mnuTiemChung.Visible = true;
                    mnuBaoCao.Visible = true;
                    break;
            }
        }

        /// <summary>
        /// Cập nhật thông tin trên status bar
        /// </summary>
        private void UpdateStatusBar()
        {
            lblNguoiDung.Text = $"Người dùng: {_nguoiDungHienTai.HoTen ?? _nguoiDungHienTai.TenDangNhap}";
            lblVaiTro.Text = $"Vai trò: {GetVaiTroText(_nguoiDungHienTai.VaiTro)}";
        }

        /// <summary>
        /// Lấy tên vai trò tiếng Việt
        /// </summary>
        private string GetVaiTroText(string vaiTro)
        {
            return vaiTro switch
            {
                "Admin" => "Quản trị viên",
                "BacSi" => "Bác sĩ",
                "LeTan" => "Lễ tân",
                _ => vaiTro
            };
        }

        /// <summary>
        /// Đăng xuất
        /// </summary>
        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                var loginForm = new frmLogin();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    _nguoiDungHienTai = loginForm.NguoiDungHienTai!;
                    ConfigureMenuByRole();
                    UpdateStatusBar();
                    this.Show();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        /// <summary>
        /// Thoát ứng dụng
        /// </summary>
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        /// <summary>
        /// Mở form quản lý vaccine
        /// </summary>
        private void mnuQuanLyVaccine_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyVaccine());
        }

        /// <summary>
        /// Mở form quản lý bệnh nhân
        /// </summary>
        private void mnuQuanLyBenhNhan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyBenhNhan());
        }

        /// <summary>
        /// Mở form quản lý lịch hẹn
        /// </summary>
        private void mnuQuanLyLichHen_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyLichHen());
        }

        /// <summary>
        /// Mở form tiêm chủng
        /// </summary>
        private void mnuTiemChung_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTiemChung(_nguoiDungHienTai));
        }

        /// <summary>
        /// Mở form báo cáo
        /// </summary>
        private void mnuBaoCao_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBaoCao());
        }

        /// <summary>
        /// Mở form con trong panel chính
        /// </summary>
        private void OpenChildForm(Form childForm)
        {
            // Xóa các control cũ trong panel
            panelMain.Controls.Clear();

            // Cấu hình form con
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Thêm vào panel và hiển thị
            panelMain.Controls.Add(childForm);
            childForm.Show();
        }
    }
}
