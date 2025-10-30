namespace QuanLyPhongKhamTiemChung.GUI
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuQuanLyVaccine = new ToolStripMenuItem();
            mnuQuanLyBenhNhan = new ToolStripMenuItem();
            mnuQuanLyLichHen = new ToolStripMenuItem();
            mnuTiemChung = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            lblVaiTro = new ToolStripStatusLabel();
            panelMain = new Panel();
            lblWelcome = new Label();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuTiemChung, mnuBaoCao });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1024, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(69, 20);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(180, 22);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(180, 22);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLyVaccine, mnuQuanLyBenhNhan, mnuQuanLyLichHen });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(60, 20);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuBaoCao
            // 
            mnuBaoCao = new ToolStripMenuItem();
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Size = new Size(66, 20);
            mnuBaoCao.Text = "Báo cáo";
            mnuBaoCao.Click += mnuBaoCao_Click;
            // 
            // mnuQuanLyVaccine
            // 
            mnuQuanLyVaccine.Name = "mnuQuanLyVaccine";
            mnuQuanLyVaccine.Size = new Size(180, 22);
            mnuQuanLyVaccine.Text = "Quản lý Vaccine";
            mnuQuanLyVaccine.Click += mnuQuanLyVaccine_Click;
            // 
            // mnuQuanLyBenhNhan
            // 
            mnuQuanLyBenhNhan.Name = "mnuQuanLyBenhNhan";
            mnuQuanLyBenhNhan.Size = new Size(180, 22);
            mnuQuanLyBenhNhan.Text = "Quản lý Bệnh nhân";
            mnuQuanLyBenhNhan.Click += mnuQuanLyBenhNhan_Click;
            // 
            // mnuQuanLyLichHen
            // 
            mnuQuanLyLichHen.Name = "mnuQuanLyLichHen";
            mnuQuanLyLichHen.Size = new Size(180, 22);
            mnuQuanLyLichHen.Text = "Quản lý Lịch hẹn";
            mnuQuanLyLichHen.Click += mnuQuanLyLichHen_Click;
            // 
            // mnuTiemChung
            // 
            mnuTiemChung.Name = "mnuTiemChung";
            mnuTiemChung.Size = new Size(82, 20);
            mnuTiemChung.Text = "Tiêm chủng";
            mnuTiemChung.Click += mnuTiemChung_Click;
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { lblNguoiDung, lblVaiTro });
            statusStrip.Location = new Point(0, 744);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1024, 24);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(70, 19);
            lblNguoiDung.Text = "Người dùng:";
            // 
            // lblVaiTro
            // 
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Size = new Size(45, 19);
            lblVaiTro.Text = "Vai trò:";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(lblWelcome);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 24);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1024, 720);
            panelMain.TabIndex = 2;
            // 
            // lblWelcome
            // 
            lblWelcome.Anchor = AnchorStyles.None;
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(0, 122, 204);
            lblWelcome.Location = new Point(300, 330);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(424, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "QUẢN LÝ PHÒNG KHÁM TIÊM CHỦNG";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1024, 768);
            Controls.Add(panelMain);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Phòng khám Tiêm chủng";
            WindowState = FormWindowState.Maximized;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuQuanLyVaccine;
        private ToolStripMenuItem mnuQuanLyBenhNhan;
        private ToolStripMenuItem mnuQuanLyLichHen;
        private ToolStripMenuItem mnuTiemChung;
        private ToolStripMenuItem mnuBaoCao;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblNguoiDung;
        private ToolStripStatusLabel lblVaiTro;
        private Panel panelMain;
        private Label lblWelcome;
    }
}
