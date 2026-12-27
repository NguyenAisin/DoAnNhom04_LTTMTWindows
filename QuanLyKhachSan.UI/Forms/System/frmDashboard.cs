using Label = System.Windows.Forms.Label;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;
using ScottPlot;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmDashboard : Form
    {
        private readonly DashboardService _service = new();
        private DashboardStats _stats = new();
        private List<RecentTransactionItem> _recentTransactions = new();
        private bool _isPieMode;
        private bool _monthly = true;
        private List<ChartPoint> months = new();
        private readonly NumericUpDown year = new() { Minimum = 1900, Maximum = 2100, Value = DateTime.Today.Year };

        public frmDashboard()
        {
            InitializeComponent();
            UiTheme.StylePrimaryButton(btnLamMoi);
            UiTheme.StyleSuccessButton(btnXuatExcel);
            UiTheme.StyleDangerButton(btnXuatPdf);

            UiTheme.StylePrimaryButton(btnBieuDoCot);
            UiTheme.StylePurpleButton(btnBieuDoTron);
            UiTheme.StyleInfoButton(btnLuuBieuDo);

            UiTheme.StylePrimaryButton(btnTaoQr);
            UiTheme.StyleSuccessButton(btnLuuQr);

            UiTheme.StyleDataGridView(dgvPhongDangO);
            UiTheme.StyleDataGridView(dgvGiaoDich);
            tabTongQuan.AutoScroll = true;
            tlpGrids.Dock = DockStyle.Top;
            void FitDashboard()
            {
                tlpGrids.Height = Math.Max(485 * DeviceDpi / 96,
                    tabTongQuan.ClientSize.Height - tlpKpi.Height - tabTongQuan.Padding.Vertical);
            }
            tabTongQuan.SizeChanged += (_, _) => FitDashboard();
            FitDashboard();
            BackColor = tabTongQuan.BackColor = tabBieuDoQR.BackColor = UiTheme.PageBg;
            pnlTopActions.BackColor = System.Drawing.Color.FromArgb(246, 250, 252);
            UiTheme.Divider(pnlTopActions, accent: true);
            lblSummaryTitle.ForeColor = UiTheme.SidebarBg;
            foreach (var group in new[] { grpPhongDangO, grpGiaoDich, grpChart, grpQr })
            {
                group.ForeColor = UiTheme.SidebarBg;
                group.Font = UiTheme.FontSection;
            }
            lblSummaryTitle.Text = "Hoạt động khách sạn";
            grpPhongDangO.Text = "Khách đang ở";
            grpGiaoDich.Text = "Giao dịch gần đây";
            grpChart.Text = "Doanh thu và công suất";
            grpQr.Text = "Tạo mã QR";
            txtQrContent.Text = "Quản lý khách sạn";
            int i = 0;
            foreach (Panel card in new[] {cardTongPhong,cardDangO,cardPhongTrong,cardKhachHang,cardHoaDon,cardDoanhThu})
            {
                tlpKpi.ColumnStyles[i++].Width = card == cardDoanhThu ? 25 : 15;
                if (card != cardDoanhThu) UiTheme.Frame(card);
                card.BackColor = card == cardDoanhThu ? UiTheme.SidebarBg : System.Drawing.Color.White;
                foreach (Label label in card.Controls.OfType<Label>())
                    label.ForeColor = card == cardDoanhThu ? System.Drawing.Color.White :
                        label.Font.Size > 12 ? UiTheme.Primary : UiTheme.TextMuted;
            }
            var monthly = new Button { Text = "Theo tháng", Location = new Point(0,3), Size = new Size(100,32) };
            UiTheme.StylePrimaryButton(monthly);
            year.SetBounds(106, 7, 68, 26);
            btnBieuDoCot.Text = "Khu vực";
            btnBieuDoTron.Text = "Công suất";
            btnLuuBieuDo.Text = "Lưu ảnh";
            btnBieuDoCot.SetBounds(181,3,78,32);
            btnBieuDoTron.SetBounds(265,3,90,32);
            btnLuuBieuDo.SetBounds(361,3,82,32);
            pnlChartButtons.Controls.AddRange(new Control[] {monthly,year});
            monthly.Click += (_, _) => { _monthly = true; RenderBarChart(); };
            year.ValueChanged += async (_, _) => { _monthly = true; _isPieMode = false; await LoadDashboardAsync(); };
            FormClosed += (_, _) => picQr.Image?.Dispose();
        }

        private async void frmDashboard_Load(object? sender, EventArgs e)
        {
            RenderQrPreview();
            await LoadDashboardAsync();
        }

        public async Task LoadDashboardAsync()
        {
            try
            {
                btnLamMoi.Enabled = year.Enabled = false;
                var from = new DateTime((int)year.Value, 1, 1);
                months = (await _service.GetDoanhThuAsync(from, from.AddYears(1).AddDays(-1)))
                    .Select(x => new ChartPoint { Label = $"{x.Thang:00}", Value = (double)x.Tong }).ToList();
                _stats = await _service.GetStatsAsync();
                var activeRooms = await _service.GetActiveRoomsAsync();
                _recentTransactions = await _service.GetRecentTransactionsAsync();

                if (IsDisposed) return;
                lblKpiTongPhong.Text = _stats.TongSoPhong.ToString("N0");
                lblKpiDangO.Text = _stats.PhongDangO.ToString("N0");
                lblKpiPhongTrong.Text = _stats.PhongTrong.ToString("N0");
                lblKpiKhachHang.Text = _stats.TongKhachHang.ToString("N0");
                lblKpiHoaDon.Text = _stats.TongHoaDon.ToString("N0");
                lblKpiDoanhThu.Text = $"{_stats.TongDoanhThu:N0} đ";

                bsActiveRooms.DataSource = activeRooms;
                foreach (DataGridViewColumn col in dgvPhongDangO.Columns)
                {
                    col.Visible = col.DataPropertyName is "SoPhong" or "TenKH" or "NgayTra";
                    if (!col.Visible) continue;
                    col.FillWeight = col.DataPropertyName switch { "SoPhong" => 23, "TenKH" => 44, _ => 33 };
                    if (col.DataPropertyName == "SoPhong") col.HeaderText = "Phòng";
                    if (col.DataPropertyName == "NgayTra") col.HeaderText = "Ngày trả";
                }
                bsTransactions.DataSource = _recentTransactions;

                if (_isPieMode) RenderPieChart();
                else RenderBarChart();
            }
            catch (Exception ex)
            {
                if (!IsDisposed) DialogHelper.ShowException(ex, "Lỗi nạp dữ liệu Dashboard");
            }
            finally { if (!IsDisposed) btnLamMoi.Enabled = year.Enabled = true; }
        }

        public void RenderBarChart()
        {
            _isPieMode = false;
            var plt = formsPlot1.Plot;
            plt.Clear();
            plt.Axes.Frameless(false);

            plt.HideLegend();
            plt.ShowGrid();
            var points = _monthly ? months : _stats.DoanhThuTheoKhuVuc;
            if (points.Count == 0)
            {
                points = new List<ChartPoint> { new() { Label = "Chưa có dữ liệu", Value = 0 } };
            }

            double[] values = points.Select(p => p.Value / 1000.0).ToArray();
            double[] positions = Enumerable.Range(0, points.Count).Select(i => (double)i).ToArray();
            string[] labels = points.Select(p => p.Label).ToArray();

            var barPlot = plt.Add.Bars(positions, values);
            foreach (var bar in barPlot.Bars)
            {
                bar.FillColor = ScottPlot.Color.FromHex("#0F766E");
                bar.Label = bar.Value > 0 ? $"{bar.Value:N0}" : "";
            }
            barPlot.ValueLabelStyle.Bold = true;
            barPlot.ValueLabelStyle.FontSize = 11;

            plt.Axes.Bottom.SetTicks(positions, labels);
            plt.Title(_monthly ? $"Tiền thu theo tháng • {year.Value}" : "Tiền hóa đơn theo khu vực");
            plt.YLabel("Nghìn VNĐ");
            plt.Axes.Margins(bottom: 0, top: 0.42);
            plt.Axes.AutoScale();
            formsPlot1.Refresh();
        }

        public void RenderPieChart()
        {
            _isPieMode = true;
            var plt = formsPlot1.Plot;
            plt.Clear();

            int dangO = Math.Max(0, _stats.PhongDangO);
            int trong = Math.Max(0, _stats.PhongTrong);
            if (dangO == 0 && trong == 0)
            {
                plt.HideLegend();
                plt.Title("Chưa có phòng");
                formsPlot1.Refresh();
                return;
            }

            var slices = new List<PieSlice>
            {
                new()
                {
                    Value = dangO,
                    FillColor = ScottPlot.Color.FromHex("#0F766E"),
                    Label = $"Đang ở ({dangO})",
                    LegendText = $"Phòng đang lưu trú: {dangO} phòng"
                },
                new()
                {
                    Value = trong,
                    FillColor = ScottPlot.Color.FromHex("#386282"),
                    Label = $"Trống ({trong})",
                    LegendText = $"Phòng còn trống: {trong} phòng"
                }
            };

            var pie = plt.Add.Pie(slices);
            pie.ExplodeFraction = 0.04;
            plt.Title("Tỷ lệ Công suất Phòng Khách sạn hiện tại");
            plt.ShowLegend();
            plt.HideGrid();
            plt.Axes.Frameless();
            plt.Axes.AutoScale();
            formsPlot1.Refresh();
        }

        public void SaveChartPngToFile(string filePath)
        {
            formsPlot1.Plot.SavePng(filePath, 960, 560);
        }

        private void RenderQrPreview()
        {
            var old = picQr.Image;
            picQr.Image = QrCodeHelper.GenerateBitmap(txtQrContent.Text, 10);
            old?.Dispose();
        }

        private async void btnLamMoi_Click(object? sender, EventArgs e) => await LoadDashboardAsync();

        private void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            ExcelExportHelper.ExportGridWithDialog(dgvGiaoDich, "Chứng từ Doanh thu Khách sạn", "DoanhThu_QLKhachSan");
        }

        private void btnXuatPdf_Click(object? sender, EventArgs e)
        {
            PdfReportHelper.ExportBaoCaoDoanhThuWithDialog(_stats, _recentTransactions);
        }

        private void btnBieuDoCot_Click(object? sender, EventArgs e) { _monthly = false; RenderBarChart(); }

        private void btnBieuDoTron_Click(object? sender, EventArgs e) => RenderPieChart();

        private void btnLuuBieuDo_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Lưu biểu đồ thống kê (.png)",
                Filter = "PNG Image (*.png)|*.png",
                FileName = $"BieuDo_QLKhachSan_{DateTime.Now:yyyyMMdd_HHmm}.png"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            SaveChartPngToFile(sfd.FileName);
            DialogHelper.Success($"Đã lưu ảnh biểu đồ thành công tại:\n{sfd.FileName}");
        }

        private void btnTaoQr_Click(object? sender, EventArgs e) => RenderQrPreview();

        private void btnLuuQr_Click(object? sender, EventArgs e)
        {
            QrCodeHelper.SaveQrPngWithDialog(txtQrContent.Text, $"MaQR_KhachSan_{DateTime.Now:yyyyMMdd}.png");
        }
    }
}
