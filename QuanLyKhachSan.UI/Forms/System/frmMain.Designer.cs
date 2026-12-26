namespace QuanLyKhachSan.UI.Forms
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null!;
        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem mnuHeThong = null!;
        private ToolStripMenuItem mnuCauHinhSQL = null!;
        private ToolStripMenuItem mnuDangXuat = null!;
        private ToolStripSeparator sepHeThong1 = null!;
        private ToolStripMenuItem mnuThoat = null!;
        private ToolStripMenuItem mnuDanhMuc = null!;
        private ToolStripMenuItem mnuDashboard = null!;
        private ToolStripSeparator sepDanhMuc1 = null!;
        private ToolStripMenuItem mnuKhuVuc = null!;
        private ToolStripMenuItem mnuPhong = null!;
        private ToolStripMenuItem mnuLoaiTN = null!;
        private ToolStripMenuItem mnuTienNghi = null!;
        private ToolStripMenuItem mnuDichVu = null!;
        private ToolStripMenuItem mnuKhachHang = null!;
        private ToolStripMenuItem mnuNhanVien = null!;
        private ToolStripMenuItem mnuNghiepVu = null!;
        private ToolStripMenuItem mnuPhieuDatPhong = null!;
        private ToolStripMenuItem mnuCTDatPhong = null!;
        private ToolStripSeparator sepNV1 = null!;
        private ToolStripMenuItem mnuPhieuSuDung = null!;
        private ToolStripMenuItem mnuCTSuDung = null!;
        private ToolStripMenuItem mnuPhieuThuDV = null!;
        private ToolStripSeparator sepNV2 = null!;
        private ToolStripMenuItem mnuPhieuLapDat = null!;
        private ToolStripMenuItem mnuCTLapDat = null!;
        private ToolStripSeparator sepNV3 = null!;
        private ToolStripMenuItem mnuPhieuDenBu = null!;
        private ToolStripMenuItem mnuHoaDon = null!;
        private ToolStripMenuItem mnuGiaoDien = null!;
        private ToolStripMenuItem mnuToggleSidebar = null!;
        private ToolStripMenuItem mnuToggleToolStrip = null!;
        private ToolStripMenuItem mnuToggleStatusStrip = null!;
        private ToolStripMenuItem mnuTroGiup = null!;
        private ToolStripMenuItem mnuGioiThieu = null!;
        private ToolStrip toolStrip1 = null!;
        private ToolStripButton tsbDashboard = null!;
        private ToolStripSeparator tss1 = null!;
        private ToolStripButton tsbPhong = null!;
        private ToolStripButton tsbKhachHang = null!;
        private ToolStripButton tsbDatPhong = null!;
        private ToolStripButton tsbCTDatPhong = null!;
        private ToolStripButton tsbSuDungDV = null!;
        private ToolStripButton tsbHoaDon = null!;
        private ToolStripSeparator tss2 = null!;
        private ToolStripButton tsbCauHinhSQL = null!;
        private ToolStripButton tsbDangXuat = null!;
        private StatusStrip statusStrip1 = null!;
        private ToolStripStatusLabel tsslScreen = null!;
        private ToolStripStatusLabel tsslUser = null!;
        private ToolStripStatusLabel tsslDatabase = null!;
        private ToolStripStatusLabel tsslClock = null!;
        private System.Windows.Forms.Timer timerClock = null!;
        private Panel pnlSidebar = null!;
        private Panel pnlBrand = null!;
        private Label lblAppName = null!;
        private Label lblAppVersion = null!;
        private Panel pnlNavScroll = null!;
        private Panel pnlHeader = null!;
        private Label lblScreenTitle = null!;
        private Label lblUserBadge = null!;
        private Button btnLogoutHeader = null!;
        private Panel pnlContent = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new MenuStrip();
            this.mnuHeThong = new ToolStripMenuItem("Hệ thống");
            this.mnuCauHinhSQL = new ToolStripMenuItem("Cấu hình kết nối SQL Server...");
            this.mnuDangXuat = new ToolStripMenuItem("Đăng xuất phiên làm việc");
            this.sepHeThong1 = new ToolStripSeparator();
            this.mnuThoat = new ToolStripMenuItem("Thoát chương trình");

            this.mnuDanhMuc = new ToolStripMenuItem("Danh mục");
            this.mnuDashboard = new ToolStripMenuItem("Trang chủ / Dashboard");
            this.sepDanhMuc1 = new ToolStripSeparator();
            this.mnuKhuVuc = new ToolStripMenuItem("Quản lý Khu vực");
            this.mnuPhong = new ToolStripMenuItem("Quản lý Phòng");
            this.mnuLoaiTN = new ToolStripMenuItem("Quản lý Loại tiện nghi");
            this.mnuTienNghi = new ToolStripMenuItem("Quản lý Tiện nghi");
            this.mnuDichVu = new ToolStripMenuItem("Quản lý Dịch vụ");
            this.mnuKhachHang = new ToolStripMenuItem("Quản lý Khách hàng");
            this.mnuNhanVien = new ToolStripMenuItem("Quản lý Nhân viên");

            this.mnuNghiepVu = new ToolStripMenuItem("Nghiệp vụ Khách sạn");
            this.mnuPhieuDatPhong = new ToolStripMenuItem("Quản lý Phiếu đặt phòng");
            this.mnuCTDatPhong = new ToolStripMenuItem("Quản lý Chi tiết đặt phòng");
            this.sepNV1 = new ToolStripSeparator();
            this.mnuPhieuSuDung = new ToolStripMenuItem("Quản lý Phiếu sử dụng dịch vụ");
            this.mnuCTSuDung = new ToolStripMenuItem("Quản lý Chi tiết sử dụng dịch vụ");
            this.mnuPhieuThuDV = new ToolStripMenuItem("Quản lý Phiếu thu dịch vụ");
            this.sepNV2 = new ToolStripSeparator();
            this.mnuPhieuLapDat = new ToolStripMenuItem("Quản lý Phiếu lắp đặt");
            this.mnuCTLapDat = new ToolStripMenuItem("Quản lý Chi tiết phiếu lắp đặt");
            this.sepNV3 = new ToolStripSeparator();
            this.mnuPhieuDenBu = new ToolStripMenuItem("Quản lý Phiếu đền bù");
            this.mnuHoaDon = new ToolStripMenuItem("Quản lý Hóa đơn thanh toán");

            this.mnuGiaoDien = new ToolStripMenuItem("Giao diện");
            this.mnuToggleSidebar = new ToolStripMenuItem("Hiển thị Thanh điều hướng trái (Sidebar)") { CheckOnClick = true, Checked = true };
            this.mnuToggleToolStrip = new ToolStripMenuItem("Hiển thị Thanh công cụ nhanh (ToolStrip)") { CheckOnClick = true, Checked = true };
            this.mnuToggleStatusStrip = new ToolStripMenuItem("Hiển thị Thanh trạng thái (StatusStrip)") { CheckOnClick = true, Checked = true };

            this.mnuTroGiup = new ToolStripMenuItem("Trợ giúp");
            this.mnuGioiThieu = new ToolStripMenuItem("Thông tin Đồ án & Giáo trình");

            this.toolStrip1 = new ToolStrip();
            this.tsbDashboard = new ToolStripButton("Trang chủ");
            this.tss1 = new ToolStripSeparator();
            this.tsbPhong = new ToolStripButton("Phòng");
            this.tsbKhachHang = new ToolStripButton("Khách hàng");
            this.tsbDatPhong = new ToolStripButton("Đặt phòng");
            this.tsbCTDatPhong = new ToolStripButton("Chi tiết đặt");
            this.tsbSuDungDV = new ToolStripButton("Sử dụng DV");
            this.tsbHoaDon = new ToolStripButton("Hóa đơn");
            this.tss2 = new ToolStripSeparator();
            this.tsbCauHinhSQL = new ToolStripButton("Cấu hình SQL");
            this.tsbDangXuat = new ToolStripButton("Đăng xuất");

            this.statusStrip1 = new StatusStrip();
            this.tsslScreen = new ToolStripStatusLabel("Màn hình: Trang chủ / Dashboard") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            this.tsslUser = new ToolStripStatusLabel("Nhân viên: ---") { BorderSides = ToolStripStatusLabelBorderSides.Left };
            this.tsslDatabase = new ToolStripStatusLabel("CSDL: QLKhachSan (EF Core)") { BorderSides = ToolStripStatusLabelBorderSides.Left };
            this.tsslClock = new ToolStripStatusLabel("00:00:00") { BorderSides = ToolStripStatusLabelBorderSides.Left };
            this.timerClock = new System.Windows.Forms.Timer(this.components);

            this.pnlSidebar = new Panel();
            this.pnlNavScroll = new Panel();
            this.pnlBrand = new Panel();
            this.lblAppName = new Label();
            this.lblAppVersion = new Label();
            this.pnlHeader = new Panel();
            this.lblScreenTitle = new Label();
            this.lblUserBadge = new Label();
            this.btnLogoutHeader = new Button();
            this.pnlContent = new Panel();

            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // ShortcutKeys chuẩn Bài 4 Giáo trình
            this.mnuDashboard.ShortcutKeys = Keys.Control | Keys.D;
            this.mnuPhong.ShortcutKeys = Keys.Control | Keys.P;
            this.mnuKhachHang.ShortcutKeys = Keys.Control | Keys.K;
            this.mnuPhieuDatPhong.ShortcutKeys = Keys.Control | Keys.B;
            this.mnuHoaDon.ShortcutKeys = Keys.Control | Keys.H;
            this.mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;

            this.mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] {
                this.mnuCauHinhSQL, this.mnuDangXuat, this.sepHeThong1, this.mnuThoat
            });
            this.mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] {
                this.mnuDashboard, this.sepDanhMuc1, this.mnuKhuVuc, this.mnuPhong,
                this.mnuLoaiTN, this.mnuTienNghi, this.mnuDichVu, this.mnuKhachHang, this.mnuNhanVien
            });
            this.mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] {
                this.mnuPhieuDatPhong, this.mnuCTDatPhong, this.sepNV1,
                this.mnuPhieuSuDung, this.mnuCTSuDung, this.mnuPhieuThuDV, this.sepNV2,
                this.mnuPhieuLapDat, this.mnuCTLapDat, this.sepNV3,
                this.mnuPhieuDenBu, this.mnuHoaDon
            });
            this.mnuGiaoDien.DropDownItems.AddRange(new ToolStripItem[] {
                this.mnuToggleSidebar, this.mnuToggleToolStrip, this.mnuToggleStatusStrip
            });
            this.mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { this.mnuGioiThieu });

            this.menuStrip1.BackColor = Color.White;
            this.menuStrip1.Font = new Font("Segoe UI", 9.25F);
            this.menuStrip1.Items.AddRange(new ToolStripItem[] {
                this.mnuHeThong, this.mnuDanhMuc, this.mnuNghiepVu, this.mnuGiaoDien, this.mnuTroGiup
            });
            this.menuStrip1.Location = new Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new Size(1360, 25);

            // ToolStrip
            this.toolStrip1.BackColor = Color.FromArgb(248, 250, 252);
            this.toolStrip1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            this.toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new ToolStripItem[] {
                this.tsbDashboard, this.tss1, this.tsbPhong, this.tsbKhachHang,
                this.tsbDatPhong, this.tsbCTDatPhong, this.tsbSuDungDV, this.tsbHoaDon,
                this.tss2, this.tsbCauHinhSQL, this.tsbDangXuat
            });
            this.toolStrip1.Location = new Point(0, 25);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new Padding(6, 2, 6, 2);
            this.toolStrip1.Size = new Size(1360, 29);

            // StatusStrip
            this.statusStrip1.BackColor = Color.White;
            this.statusStrip1.Font = new Font("Segoe UI", 9F);
            this.statusStrip1.Items.AddRange(new ToolStripItem[] {
                this.tsslScreen, this.tsslUser, this.tsslDatabase, this.tsslClock
            });
            this.statusStrip1.Location = new Point(0, 746);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new Size(1360, 24);

            this.timerClock.Enabled = true;
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += this.timerClock_Tick;

            // Sidebar
            this.pnlSidebar.BackColor = Color.FromArgb(23, 43, 58);
            this.pnlSidebar.Controls.Add(this.pnlNavScroll);
            this.pnlSidebar.Controls.Add(this.pnlBrand);
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Location = new Point(0, 54);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new Size(255, 692);

            this.pnlBrand.BackColor = Color.FromArgb(16, 36, 49);
            this.pnlBrand.Controls.Add(this.lblAppVersion);
            this.pnlBrand.Controls.Add(this.lblAppName);
            this.pnlBrand.Dock = DockStyle.Top;
            this.pnlBrand.Location = new Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new Size(255, 62);

            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            this.lblAppName.ForeColor = Color.White;
            this.lblAppName.Location = new Point(16, 10);
            this.lblAppName.Text = "QUẢN LÝ KHÁCH SẠN";

            this.lblAppVersion.AutoSize = true;
            this.lblAppVersion.Font = new Font("Segoe UI", 8.5F);
            this.lblAppVersion.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblAppVersion.Location = new Point(16, 36);
            this.lblAppVersion.Text = "Hệ thống lễ tân";

            this.pnlNavScroll.AutoScroll = true;
            this.pnlNavScroll.Dock = DockStyle.Fill;
            this.pnlNavScroll.Location = new Point(0, 62);
            this.pnlNavScroll.Name = "pnlNavScroll";
            this.pnlNavScroll.Padding = new Padding(8, 8, 8, 16);
            this.pnlNavScroll.Size = new Size(255, 630);

            // Header
            this.pnlHeader.BackColor = Color.White;
            this.pnlHeader.Controls.Add(this.btnLogoutHeader);
            this.pnlHeader.Controls.Add(this.lblUserBadge);
            this.pnlHeader.Controls.Add(this.lblScreenTitle);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(255, 54);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1105, 56);

            this.lblScreenTitle.AutoSize = true;
            this.lblScreenTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            this.lblScreenTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblScreenTitle.Location = new Point(18, 14);
            this.lblScreenTitle.Text = "1. Trang chủ / Dashboard";

            this.lblUserBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblUserBadge.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.lblUserBadge.ForeColor = Color.FromArgb(51, 65, 85);
            this.lblUserBadge.Location = new Point(690, 18);
            this.lblUserBadge.Size = new Size(290, 20);
            this.lblUserBadge.Text = "Xin chào: NV01";
            this.lblUserBadge.TextAlign = ContentAlignment.MiddleRight;

            this.btnLogoutHeader.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnLogoutHeader.Location = new Point(992, 12);
            this.btnLogoutHeader.Name = "btnLogoutHeader";
            this.btnLogoutHeader.Size = new Size(98, 32);
            this.btnLogoutHeader.Text = "Đăng xuất";

            // Content Fill (added FIRST to Controls so DockStyle.Fill occupies remaining workspace cleanly)
            this.pnlContent.BackColor = Color.FromArgb(245, 247, 250);
            this.pnlContent.Dock = DockStyle.Fill;
            this.pnlContent.Location = new Point(255, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new Size(1105, 636);

            // frmMain
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1360, 770);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new Size(1120, 680);
            this.Name = "frmMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý khách sạn";
            this.WindowState = FormWindowState.Maximized;
            this.FormClosing += this.frmMain_FormClosing;
            this.Load += this.frmMain_Load;

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
