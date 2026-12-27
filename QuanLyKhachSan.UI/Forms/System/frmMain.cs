using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmMain : Form
    {
        private readonly Dictionary<string, Button> _sidebarButtons = new();
        private Form? _activeChild;
        private string _currentKey = "";

        public bool IsLoggedOut { get; private set; }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool SuppressCloseConfirmation { get; set; }

        public static readonly (string Key, string Title)[] AllScreens =
        {
            ("DASHBOARD", "Tổng quan"),
            ("ROOMS", "Sơ đồ phòng"),
            ("PHIEUDP",   "Phiếu đặt phòng"),
            ("CTPHIEUDP", "Chi tiết đặt phòng"),
            ("KHACHHANG", "Khách hàng"),
            ("PHONG",     "Phòng"),
            ("KHUVUC",    "Khu vực"),
            ("LOAITN",    "Loại tiện nghi"),
            ("TIENNGHI",  "Tiện nghi"),
            ("PHIEULD",   "Phiếu lắp đặt"),
            ("CTPHIEULD", "CT phiếu lắp đặt"),
            ("DICHVU",    "Dịch vụ"),
            ("PHIEUSD",   "Phiếu sử dụng DV"),
            ("CTPHIEUSD", "CT sử dụng DV"),
            ("PHIEUTHU",  "Phiếu thu DV"),
            ("PHIEUDB",   "Phiếu đền bù"),
            ("HOADON",    "Hóa đơn"),
            ("NHANVIEN",  "Nhân viên")
        };

        private static readonly (string GroupTitle, string[] Keys)[] SidebarGroups =
        {
            ("TỔNG QUAN",            new[] { "DASHBOARD", "ROOMS" }),
            ("LỄ TÂN & ĐẶT PHÒNG",   new[] { "PHIEUDP", "CTPHIEUDP", "KHACHHANG" }),
            ("PHÒNG & TIỆN NGHI",    new[] { "PHONG", "KHUVUC", "LOAITN", "TIENNGHI", "PHIEULD", "CTPHIEULD" }),
            ("DỊCH VỤ & THANH TOÁN", new[] { "DICHVU", "PHIEUSD", "CTPHIEUSD", "PHIEUTHU", "PHIEUDB", "HOADON" }),
            ("HỆ THỐNG",             new[] { "NHANVIEN" })
        };

        public frmMain()
        {
            InitializeComponent();
            UiTheme.StyleDangerButton(btnLogoutHeader);
            var rooms = new ToolStripButton("Sơ đồ phòng", null, (_, _) => OpenScreen("ROOMS"));
            toolStrip1.Items.Insert(1, rooms);
            mnuDanhMuc.DropDownItems.Insert(1, new ToolStripMenuItem("Sơ đồ phòng", null, (_, _) => OpenScreen("ROOMS")) { ShortcutKeys = Keys.Control | Keys.R });
            UiTheme.StyleNavigation(menuStrip1, toolStrip1, statusStrip1, pnlHeader);
            pnlContent.BackColor = UiTheme.PageBg;
            lblScreenTitle.Font = UiTheme.FontTitle;
            BuildSidebarButtons();
            WireMenuAndToolbarEvents();
        }

        private void BuildSidebarButtons()
        {
            var titleMap = AllScreens.ToDictionary(x => x.Key, x => x.Title);
            int y = 6;
            foreach (var (groupTitle, keys) in SidebarGroups)
            {
                var lblGroup = new Label
                {
                    Text = groupTitle,
                    Location = new Point(14, y + 6),
                    Size = new Size(212, 20),
                    ForeColor = Color.FromArgb(148, 163, 184),
                    Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                lblGroup.ForeColor = Color.FromArgb(180, 203, 215);
                if (y > 6) UiTheme.Divider(lblGroup, top: true);
                pnlNavScroll.Controls.Add(lblGroup);
                y += 28;

                foreach (string key in keys)
                {
                    if (!titleMap.TryGetValue(key, out string? title)) continue;
                    var btn = new Button
                    {
                        Name = $"btnNav_{key}",
                        Text = "         " + title,
                        Tag = key,
                        Location = new Point(8, y),
                        Size = new Size(222, 32),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = UiTheme.SidebarBg,
                        ForeColor = Color.FromArgb(226, 232, 240),
                        Font = new Font("Segoe UI", 9.25F, FontStyle.Regular),
                        TextAlign = ContentAlignment.MiddleLeft,
                        Cursor = Cursors.Hand
                    };
                    string[] glyphs = { "\uE80F", "\uECA5", "\uE787", "\uE8FD", "\uE716", "\uE8B7", "\uE707", "\uE8A9", "\uE7F4", "\uE90F", "\uE9D5", "\uE719", "\uE8A1", "\uE8BC", "\uE8C7", "\uE7BA", "\uE8A5", "\uE77B" };
                    var icon = glyphs[Array.FindIndex(AllScreens, x => x.Key == key)];
                    btn.Paint += (_, e) =>
                    {
                        using var font = new Font("Segoe MDL2 Assets", 11);
                        TextRenderer.DrawText(e.Graphics, icon, font, new Rectangle(4, 0, btn.Height, btn.Height),
                            Color.FromArgb(192, 232, 228), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    };
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
                    btn.Click += (_, _) => OpenScreen(key);
                    pnlNavScroll.Controls.Add(btn);
                    _sidebarButtons[key] = btn;
                    y += 34;
                }

                y += 4;
            }
        }

        private void WireMenuAndToolbarEvents()
        {
            // MenuStrip & ToolStrip gọi về cùng một hàm OpenScreen(key) (Bài 4 - Mục 4.3.3 Giáo trình)
            mnuDashboard.Click += (_, _) => OpenScreen("DASHBOARD");
            mnuKhuVuc.Click += (_, _) => OpenScreen("KHUVUC");
            mnuPhong.Click += (_, _) => OpenScreen("PHONG");
            mnuLoaiTN.Click += (_, _) => OpenScreen("LOAITN");
            mnuTienNghi.Click += (_, _) => OpenScreen("TIENNGHI");
            mnuPhieuLapDat.Click += (_, _) => OpenScreen("PHIEULD");
            mnuCTLapDat.Click += (_, _) => OpenScreen("CTPHIEULD");
            mnuDichVu.Click += (_, _) => OpenScreen("DICHVU");
            mnuPhieuSuDung.Click += (_, _) => OpenScreen("PHIEUSD");
            mnuCTSuDung.Click += (_, _) => OpenScreen("CTPHIEUSD");
            mnuKhachHang.Click += (_, _) => OpenScreen("KHACHHANG");
            mnuPhieuDatPhong.Click += (_, _) => OpenScreen("PHIEUDP");
            mnuCTDatPhong.Click += (_, _) => OpenScreen("CTPHIEUDP");
            mnuPhieuDenBu.Click += (_, _) => OpenScreen("PHIEUDB");
            mnuPhieuThuDV.Click += (_, _) => OpenScreen("PHIEUTHU");
            mnuHoaDon.Click += (_, _) => OpenScreen("HOADON");
            mnuNhanVien.Click += (_, _) => OpenScreen("NHANVIEN");

            tsbDashboard.Click += (_, _) => OpenScreen("DASHBOARD");
            tsbPhong.Click += (_, _) => OpenScreen("PHONG");
            tsbKhachHang.Click += (_, _) => OpenScreen("KHACHHANG");
            tsbDatPhong.Click += (_, _) => OpenScreen("PHIEUDP");
            tsbCTDatPhong.Click += (_, _) => OpenScreen("CTPHIEUDP");
            tsbSuDungDV.Click += (_, _) => OpenScreen("PHIEUSD");
            tsbHoaDon.Click += (_, _) => OpenScreen("HOADON");

            mnuCauHinhSQL.Click += (_, _) => OpenSqlConfig();
            tsbCauHinhSQL.Click += (_, _) => OpenSqlConfig();

            mnuDangXuat.Click += (_, _) => PerformLogout();
            tsbDangXuat.Click += (_, _) => PerformLogout();
            btnLogoutHeader.Click += (_, _) => PerformLogout();

            mnuThoat.Click += (_, _) => this.Close();

            mnuToggleSidebar.Click += (_, _) => pnlSidebar.Visible = mnuToggleSidebar.Checked;
            mnuToggleToolStrip.Click += (_, _) => toolStrip1.Visible = mnuToggleToolStrip.Checked;
            mnuToggleStatusStrip.Click += (_, _) => statusStrip1.Visible = mnuToggleStatusStrip.Checked;

            mnuGioiThieu.Click += (_, _) => DialogHelper.Info(
                "ĐỒ ÁN MÔN LẬP TRÌNH TRÊN MÔI TRƯỜNG WINDOWS (ẤN BẢN 2026)\n\n" +
                "• Đề tài: Hệ thống Quản lý Khách sạn (16 bảng ERD - QLKhachSan)\n" +
                "• Nền tảng: .NET 8.0 LTS | Kiến trúc: 3-Layer (3 Projects: DAL, BLL, UI)\n" +
                "• ORM: Entity Framework Core 8.0 (Async/Await, Include, Transaction)\n" +
                "• Thư viện NuGet: ClosedXML (Excel), QuestPDF (PDF), ScottPlot (Biểu đồ), QRCoder (Mã QR)",
                "Giới thiệu Hệ thống");
        }

        private void frmMain_Load(object? sender, EventArgs e)
        {
            string nvDisplay = AppSession.IsLoggedIn
                ? $"{AppSession.HoTen} ({AppSession.MaNV})"
                : "Quản trị viên";
            lblUserBadge.Text = $"Nhân viên: {nvDisplay}";
            tsslUser.Text = $"NV: {nvDisplay}";
            tsslClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            OpenScreen("DASHBOARD");
        }

        private void timerClock_Tick(object? sender, EventArgs e)
        {
            tsslClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        public void OpenScreen(string key)
        {
            var meta = AllScreens.FirstOrDefault(x => x.Key == key);
            string title = string.IsNullOrEmpty(meta.Title) ? key : meta.Title;

            Form nextForm = key switch
            {
                "DASHBOARD" => new frmDashboard(),
                "ROOMS" => new frmSoDoPhong(),
                "KHUVUC"    => new frmKhuVuc(),
                "PHONG"     => new frmPhong(),
                "LOAITN"    => new frmLoaiTN(),
                "TIENNGHI"  => new frmTienNghi(),
                "PHIEULD"   => new frmPhieuLapDat(),
                "CTPHIEULD" => new frmCTPhieuLD(),
                "DICHVU"    => new frmDichVu(),
                "PHIEUSD"   => new frmPhieuSuDung(),
                "CTPHIEUSD" => new frmCTPhieuSuDung(),
                "KHACHHANG" => new frmKhachHang(),
                "PHIEUDP"   => new frmPhieuDatPhong(),
                "CTPHIEUDP" => new frmCTPhieuDatPhong(),
                "PHIEUDB"   => new frmPhieuDenBu(),
                "PHIEUTHU"  => new frmPhieuThuDV(),
                "HOADON"    => new frmHoaDon(),
                "NHANVIEN"  => new frmNhanVien(),
                _           => new frmDashboard()
            };

            _currentKey = key;
            lblScreenTitle.Text = title;
            tsslScreen.Text = $"Đang mở: {title}";

            foreach (var (k, btn) in _sidebarButtons)
            {
                bool active = k == key;
                btn.BackColor = active ? UiTheme.SidebarActive : UiTheme.SidebarBg;
                btn.ForeColor = Color.White;
                btn.Font = active ? UiTheme.FontButton : UiTheme.FontBody;
            }

            if (_activeChild != null)
            {
                pnlContent.Controls.Remove(_activeChild);
                _activeChild.Close();
                _activeChild.Dispose();
                _activeChild = null;
            }

            nextForm.TopLevel = false;
            nextForm.FormBorderStyle = FormBorderStyle.None;
            nextForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(nextForm);
            _activeChild = nextForm;
            nextForm.Show();
        }

        private void OpenSqlConfig()
        {
            using var frm = new frmCauHinhKetNoi();
            if (frm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(_currentKey))
            {
                OpenScreen(_currentKey);
            }
        }

        private void PerformLogout()
        {
            if (!SuppressCloseConfirmation &&
                !DialogHelper.Confirm("Bạn có muốn đăng xuất khỏi phiên làm việc hiện tại?", "Xác nhận đăng xuất"))
                return;

            AppSession.Clear();
            IsLoggedOut = true;
            this.Close();
        }

        private void frmMain_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (IsLoggedOut || SuppressCloseConfirmation) return;

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn đóng ứng dụng Quản lý Khách sạn?",
                "Xác nhận thoát chương trình",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
