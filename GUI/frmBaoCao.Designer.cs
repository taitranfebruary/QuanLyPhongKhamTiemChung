namespace QuanLyPhongKhamTiemChung.GUI
{
    partial class frmBaoCao
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            groupBoxTongQuan = new GroupBox();
            lblTongVaccine = new Label();
            lblTongBenhNhan = new Label();
            lblTongLichHen = new Label();
            lblTongLuotTiem = new Label();
            lblDaDatLich = new Label();
            lblDaDenKham = new Label();
            lblDaHuy = new Label();
            lblTonKho = new Label();
            groupBoxTheoThang = new GroupBox();
            cboNam = new ComboBox();
            btnXemThongKe = new Button();
            dgvThongKeThang = new DataGridView();
            groupBoxTop10 = new GroupBox();
            dgvTop10Vaccine = new DataGridView();
            groupBoxSapHet = new GroupBox();
            dgvVaccineSapHet = new DataGridView();
            btnLamMoi = new Button();
            btnExportExcel = new Button();
            
            groupBoxTongQuan.SuspendLayout();
            groupBoxTheoThang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKeThang).BeginInit();
            groupBoxTop10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTop10Vaccine).BeginInit();
            groupBoxSapHet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVaccineSapHet).BeginInit();
            SuspendLayout();
            
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 122, 204);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 30);
            lblTitle.Text = "BÁO CÁO & THỐNG KÊ";
            
            // groupBoxTongQuan
            groupBoxTongQuan.Controls.AddRange(new Control[] { 
                lblTongVaccine, lblTongBenhNhan, lblTongLichHen, lblTongLuotTiem,
                lblDaDatLich, lblDaDenKham, lblDaHuy, lblTonKho
            });
            groupBoxTongQuan.Location = new Point(20, 70);
            groupBoxTongQuan.Name = "groupBoxTongQuan";
            groupBoxTongQuan.Size = new Size(960, 120);
            groupBoxTongQuan.TabIndex = 1;
            groupBoxTongQuan.Text = "Thống kê tổng quan";
            
            // Labels thống kê
            int x = 20, y = 30;
            lblTongVaccine = CreateStatLabel("Tổng số Vaccine: 0", x, y);
            lblTongBenhNhan = CreateStatLabel("Tổng số Bệnh nhân: 0", x + 240, y);
            lblTongLichHen = CreateStatLabel("Tổng số Lịch hẹn: 0", x + 480, y);
            lblTongLuotTiem = CreateStatLabel("Tổng số Lượt tiêm: 0", x + 720, y);
            
            y += 30;
            lblDaDatLich = CreateStatLabel("Đã đặt lịch: 0", x, y);
            lblDaDenKham = CreateStatLabel("Đã đến khám: 0", x + 240, y);
            lblDaHuy = CreateStatLabel("Đã hủy: 0", x + 480, y);
            lblTonKho = CreateStatLabel("Tổng tồn kho: 0", x + 720, y);
            
            // groupBoxTheoThang
            groupBoxTheoThang.Controls.AddRange(new Control[] { 
                new Label { Text = "Năm:", Location = new Point(20, 30), AutoSize = true },
                cboNam, btnXemThongKe, dgvThongKeThang
            });
            groupBoxTheoThang.Location = new Point(20, 200);
            groupBoxTheoThang.Size = new Size(470, 350);
            groupBoxTheoThang.Text = "Thống kê theo tháng";
            
            cboNam.Location = new Point(60, 27);
            cboNam.Size = new Size(100, 23);
            cboNam.DropDownStyle = ComboBoxStyle.DropDownList;
            for (int i = DateTime.Now.Year - 5; i <= DateTime.Now.Year + 1; i++)
                cboNam.Items.Add(i);
            cboNam.SelectedItem = DateTime.Now.Year;
            
            btnXemThongKe.Text = "Xem thống kê";
            btnXemThongKe.Location = new Point(180, 25);
            btnXemThongKe.Size = new Size(120, 27);
            btnXemThongKe.Click += btnXemThongKe_Click;
            
            dgvThongKeThang.Location = new Point(20, 70);
            dgvThongKeThang.Size = new Size(430, 260);
            dgvThongKeThang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKeThang.ReadOnly = true;
            dgvThongKeThang.AllowUserToAddRows = false;
            
            // groupBoxTop10
            groupBoxTop10.Controls.Add(dgvTop10Vaccine);
            groupBoxTop10.Location = new Point(510, 200);
            groupBoxTop10.Size = new Size(470, 350);
            groupBoxTop10.Text = "Top 10 Vaccine được sử dụng nhiều nhất";
            
            dgvTop10Vaccine.Location = new Point(20, 30);
            dgvTop10Vaccine.Size = new Size(430, 300);
            dgvTop10Vaccine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTop10Vaccine.ReadOnly = true;
            dgvTop10Vaccine.AllowUserToAddRows = false;
            
            // groupBoxSapHet
            groupBoxSapHet.Controls.Add(dgvVaccineSapHet);
            groupBoxSapHet.Location = new Point(20, 570);
            groupBoxSapHet.Size = new Size(960, 200);
            groupBoxSapHet.Text = "Vaccine sắp hết hàng (≤ 20)";
            
            dgvVaccineSapHet.Location = new Point(20, 30);
            dgvVaccineSapHet.Size = new Size(920, 150);
            dgvVaccineSapHet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVaccineSapHet.ReadOnly = true;
            dgvVaccineSapHet.AllowUserToAddRows = false;
            
            // Buttons
            btnLamMoi = new Button {
                Text = "Làm mới",
                Location = new Point(750, 790),
                Size = new Size(110, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLamMoi.Click += btnLamMoi_Click;
            
            btnExportExcel = new Button {
                Text = "Export Excel",
                Location = new Point(870, 790),
                Size = new Size(110, 35),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnExportExcel.Click += btnExportExcel_Click;
            
            // frmBaoCao
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 850);
            Controls.AddRange(new Control[] {
                lblTitle, groupBoxTongQuan, groupBoxTheoThang, 
                groupBoxTop10, groupBoxSapHet, btnLamMoi, btnExportExcel
            });
            Name = "frmBaoCao";
            Text = "Báo cáo & Thống kê";
            Load += frmBaoCao_Load;
            
            groupBoxTongQuan.ResumeLayout(false);
            groupBoxTongQuan.PerformLayout();
            groupBoxTheoThang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThongKeThang).EndInit();
            groupBoxTop10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTop10Vaccine).EndInit();
            groupBoxSapHet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVaccineSapHet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label CreateStatLabel(string text, int x, int y)
        {
            return new Label {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 122, 204)
            };
        }

        private Label lblTitle;
        private GroupBox groupBoxTongQuan;
        private Label lblTongVaccine, lblTongBenhNhan, lblTongLichHen, lblTongLuotTiem;
        private Label lblDaDatLich, lblDaDenKham, lblDaHuy, lblTonKho;
        private GroupBox groupBoxTheoThang;
        private ComboBox cboNam;
        private Button btnXemThongKe;
        private DataGridView dgvThongKeThang;
        private GroupBox groupBoxTop10;
        private DataGridView dgvTop10Vaccine;
        private GroupBox groupBoxSapHet;
        private DataGridView dgvVaccineSapHet;
        private Button btnLamMoi, btnExportExcel;
    }
}
