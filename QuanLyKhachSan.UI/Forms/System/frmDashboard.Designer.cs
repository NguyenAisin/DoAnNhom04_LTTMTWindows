namespace QuanLyKhachSan.UI.Forms
{
    partial class frmDashboard
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlTopActions = null!;
        private Label lblSummaryTitle = null!;
        private Button btnLamMoi = null!;
        private Button btnXuatExcel = null!;
        private Button btnXuatPdf = null!;
        private TabControl tabDashboard = null!;
        private TabPage tabTongQuan = null!;
        private TableLayoutPanel tlpKpi = null!;
        private Panel cardTongPhong = null!;
        private Label lblKpi1Title = null!;
        private Label lblKpiTongPhong = null!;
        private Panel cardDangO = null!;
        private Label lblKpi2Title = null!;
        private Label lblKpiDangO = null!;
        private Panel cardPhongTrong = null!;
        private Label lblKpi3Title = null!;
        private Label lblKpiPhongTrong = null!;
        private Panel cardKhachHang = null!;
        private Label lblKpi4Title = null!;
        private Label lblKpiKhachHang = null!;
        private Panel cardHoaDon = null!;
        private Label lblKpi5Title = null!;
        private Label lblKpiHoaDon = null!;
        private Panel cardDoanhThu = null!;
        private Label lblKpi6Title = null!;
        private Label lblKpiDoanhThu = null!;
        private TableLayoutPanel tlpGrids = null!;
        private GroupBox grpPhongDangO = null!;
        private DataGridView dgvPhongDangO = null!;
        private GroupBox grpGiaoDich = null!;
        private DataGridView dgvGiaoDich = null!;
        private TabPage tabBieuDoQR = null!;
        private TableLayoutPanel tlpVisual = null!;
        private GroupBox grpChart = null!;
        private Panel pnlChartButtons = null!;
        private Button btnBieuDoCot = null!;
        private Button btnBieuDoTron = null!;
        private Button btnLuuBieuDo = null!;
        private ScottPlot.WinForms.FormsPlot formsPlot1 = null!;
        private GroupBox grpQr = null!;
        private Label lblQrPrompt = null!;
        private TextBox txtQrContent = null!;
        private Button btnTaoQr = null!;
        private Button btnLuuQr = null!;
        private PictureBox picQr = null!;
        private BindingSource bsActiveRooms = null!;
        private BindingSource bsTransactions = null!;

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
            this.pnlTopActions = new Panel();
            this.lblSummaryTitle = new Label();
            this.btnLamMoi = new Button();
            this.btnXuatExcel = new Button();
            this.btnXuatPdf = new Button();
            this.tabDashboard = new TabControl();
            this.tabTongQuan = new TabPage();
            this.tlpGrids = new TableLayoutPanel();
            this.grpPhongDangO = new GroupBox();
            this.dgvPhongDangO = new DataGridView();
            this.grpGiaoDich = new GroupBox();
            this.dgvGiaoDich = new DataGridView();
            this.tlpKpi = new TableLayoutPanel();
            this.cardTongPhong = new Panel();
            this.lblKpi1Title = new Label();
            this.lblKpiTongPhong = new Label();
            this.cardDangO = new Panel();
            this.lblKpi2Title = new Label();
            this.lblKpiDangO = new Label();
            this.cardPhongTrong = new Panel();
            this.lblKpi3Title = new Label();
            this.lblKpiPhongTrong = new Label();
            this.cardKhachHang = new Panel();
            this.lblKpi4Title = new Label();
            this.lblKpiKhachHang = new Label();
            this.cardHoaDon = new Panel();
            this.lblKpi5Title = new Label();
            this.lblKpiHoaDon = new Label();
            this.cardDoanhThu = new Panel();
            this.lblKpi6Title = new Label();
            this.lblKpiDoanhThu = new Label();
            this.tabBieuDoQR = new TabPage();
            this.tlpVisual = new TableLayoutPanel();
            this.grpChart = new GroupBox();
            this.formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            this.pnlChartButtons = new Panel();
            this.btnBieuDoCot = new Button();
            this.btnBieuDoTron = new Button();
            this.btnLuuBieuDo = new Button();
            this.grpQr = new GroupBox();
            this.picQr = new PictureBox();
            this.btnLuuQr = new Button();
            this.btnTaoQr = new Button();
            this.txtQrContent = new TextBox();
            this.lblQrPrompt = new Label();
            this.bsActiveRooms = new BindingSource(this.components);
            this.bsTransactions = new BindingSource(this.components);
            this.pnlTopActions.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.tabTongQuan.SuspendLayout();
            this.tlpGrids.SuspendLayout();
            this.grpPhongDangO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongDangO)).BeginInit();
            this.grpGiaoDich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).BeginInit();
            this.tlpKpi.SuspendLayout();
            this.cardTongPhong.SuspendLayout();
            this.cardDangO.SuspendLayout();
            this.cardPhongTrong.SuspendLayout();
            this.cardKhachHang.SuspendLayout();
            this.cardHoaDon.SuspendLayout();
            this.cardDoanhThu.SuspendLayout();
            this.tabBieuDoQR.SuspendLayout();
            this.tlpVisual.SuspendLayout();
            this.grpChart.SuspendLayout();
            this.pnlChartButtons.SuspendLayout();
            this.grpQr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsActiveRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopActions
            // 
            this.pnlTopActions.BackColor = Color.White;
            this.pnlTopActions.Controls.Add(this.btnXuatPdf);
            this.pnlTopActions.Controls.Add(this.btnXuatExcel);
            this.pnlTopActions.Controls.Add(this.btnLamMoi);
            this.pnlTopActions.Controls.Add(this.lblSummaryTitle);
            this.pnlTopActions.Dock = DockStyle.Top;
            this.pnlTopActions.Location = new Point(12, 12);
            this.pnlTopActions.Name = "pnlTopActions";
            this.pnlTopActions.Padding = new Padding(12, 8, 12, 8);
            this.pnlTopActions.Size = new Size(1036, 52);
            this.pnlTopActions.TabIndex = 0;
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblSummaryTitle.Location = new Point(14, 15);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new Size(345, 21);
            this.lblSummaryTitle.Text = "BẢNG ĐIỀU KHIỂN CÔNG SUẤT & DOANH THU";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnLamMoi.Location = new Point(564, 9);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(125, 34);
            this.btnLamMoi.TabIndex = 0;
            this.btnLamMoi.Text = "Làm mới dữ liệu";
            this.btnLamMoi.Click += this.btnLamMoi_Click;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXuatExcel.Location = new Point(697, 9);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new Size(155, 34);
            this.btnXuatExcel.TabIndex = 1;
            this.btnXuatExcel.Text = "Xuất Excel (.xlsx)";
            this.btnXuatExcel.Click += this.btnXuatExcel_Click;
            // 
            // btnXuatPdf
            // 
            this.btnXuatPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXuatPdf.Location = new Point(860, 9);
            this.btnXuatPdf.Name = "btnXuatPdf";
            this.btnXuatPdf.Size = new Size(162, 34);
            this.btnXuatPdf.TabIndex = 2;
            this.btnXuatPdf.Text = "Báo cáo PDF (.pdf)";
            this.btnXuatPdf.Click += this.btnXuatPdf_Click;
            // 
            // tabDashboard
            // 
            this.tabDashboard.Controls.Add(this.tabTongQuan);
            this.tabDashboard.Controls.Add(this.tabBieuDoQR);
            this.tabDashboard.Dock = DockStyle.Fill;
            this.tabDashboard.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.tabDashboard.Location = new Point(12, 64);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.SelectedIndex = 0;
            this.tabDashboard.Size = new Size(1036, 564);
            this.tabDashboard.TabIndex = 1;
            // 
            // tabTongQuan
            // 
            this.tabTongQuan.BackColor = Color.FromArgb(245, 247, 250);
            this.tabTongQuan.Controls.Add(this.tlpGrids);
            this.tabTongQuan.Controls.Add(this.tlpKpi);
            this.tabTongQuan.Location = new Point(4, 26);
            this.tabTongQuan.Name = "tabTongQuan";
            this.tabTongQuan.Padding = new Padding(6);
            this.tabTongQuan.Size = new Size(1028, 534);
            this.tabTongQuan.TabIndex = 0;
            this.tabTongQuan.Text = "Hoạt động";
            // 
            // tlpKpi
            // 
            this.tlpKpi.ColumnCount = 6;
            for (int i = 0; i < 6; i++)
                this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6666F));
            this.tlpKpi.Controls.Add(this.cardTongPhong, 0, 0);
            this.tlpKpi.Controls.Add(this.cardDangO, 1, 0);
            this.tlpKpi.Controls.Add(this.cardPhongTrong, 2, 0);
            this.tlpKpi.Controls.Add(this.cardKhachHang, 3, 0);
            this.tlpKpi.Controls.Add(this.cardHoaDon, 4, 0);
            this.tlpKpi.Controls.Add(this.cardDoanhThu, 5, 0);
            this.tlpKpi.Dock = DockStyle.Top;
            this.tlpKpi.Location = new Point(6, 6);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpKpi.Size = new Size(1016, 94);
            this.tlpKpi.TabIndex = 0;
            // KPI Card helper setup
            this.cardTongPhong.BackColor = Color.FromArgb(15, 118, 110);
            this.cardTongPhong.Controls.Add(this.lblKpiTongPhong);
            this.cardTongPhong.Controls.Add(this.lblKpi1Title);
            this.cardTongPhong.Dock = DockStyle.Fill;
            this.cardTongPhong.Margin = new Padding(4);
            this.cardTongPhong.Padding = new Padding(10);
            this.lblKpi1Title.AutoSize = true;
            this.lblKpi1Title.Font = new Font("Segoe UI", 9F);
            this.lblKpi1Title.ForeColor = Color.FromArgb(209, 242, 235);
            this.lblKpi1Title.Location = new Point(10, 10);
            this.lblKpi1Title.Text = "Tổng số phòng";
            this.lblKpiTongPhong.AutoSize = true;
            this.lblKpiTongPhong.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiTongPhong.ForeColor = Color.White;
            this.lblKpiTongPhong.Location = new Point(10, 38);
            this.lblKpiTongPhong.Text = "0";

            this.cardDangO.BackColor = Color.FromArgb(15, 118, 110);
            this.cardDangO.Controls.Add(this.lblKpiDangO);
            this.cardDangO.Controls.Add(this.lblKpi2Title);
            this.cardDangO.Dock = DockStyle.Fill;
            this.cardDangO.Margin = new Padding(4);
            this.lblKpi2Title.AutoSize = true;
            this.lblKpi2Title.Font = new Font("Segoe UI", 9F);
            this.lblKpi2Title.ForeColor = Color.FromArgb(220, 252, 231);
            this.lblKpi2Title.Location = new Point(10, 10);
            this.lblKpi2Title.Text = "Đang lưu trú";
            this.lblKpiDangO.AutoSize = true;
            this.lblKpiDangO.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiDangO.ForeColor = Color.White;
            this.lblKpiDangO.Location = new Point(10, 38);
            this.lblKpiDangO.Text = "0";

            this.cardPhongTrong.BackColor = Color.FromArgb(32, 86, 108);
            this.cardPhongTrong.Controls.Add(this.lblKpiPhongTrong);
            this.cardPhongTrong.Controls.Add(this.lblKpi3Title);
            this.cardPhongTrong.Dock = DockStyle.Fill;
            this.cardPhongTrong.Margin = new Padding(4);
            this.lblKpi3Title.AutoSize = true;
            this.lblKpi3Title.Font = new Font("Segoe UI", 9F);
            this.lblKpi3Title.ForeColor = Color.FromArgb(207, 250, 254);
            this.lblKpi3Title.Location = new Point(10, 10);
            this.lblKpi3Title.Text = "Chưa có khách";
            this.lblKpiPhongTrong.AutoSize = true;
            this.lblKpiPhongTrong.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiPhongTrong.ForeColor = Color.White;
            this.lblKpiPhongTrong.Location = new Point(10, 38);
            this.lblKpiPhongTrong.Text = "0";

            this.cardKhachHang.BackColor = Color.FromArgb(55, 77, 99);
            this.cardKhachHang.Controls.Add(this.lblKpiKhachHang);
            this.cardKhachHang.Controls.Add(this.lblKpi4Title);
            this.cardKhachHang.Dock = DockStyle.Fill;
            this.cardKhachHang.Margin = new Padding(4);
            this.lblKpi4Title.AutoSize = true;
            this.lblKpi4Title.Font = new Font("Segoe UI", 9F);
            this.lblKpi4Title.ForeColor = Color.FromArgb(237, 233, 254);
            this.lblKpi4Title.Location = new Point(10, 10);
            this.lblKpi4Title.Text = "Khách hàng";
            this.lblKpiKhachHang.AutoSize = true;
            this.lblKpiKhachHang.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiKhachHang.ForeColor = Color.White;
            this.lblKpiKhachHang.Location = new Point(10, 38);
            this.lblKpiKhachHang.Text = "0";

            this.cardHoaDon.BackColor = Color.FromArgb(155, 81, 9);
            this.cardHoaDon.Controls.Add(this.lblKpiHoaDon);
            this.cardHoaDon.Controls.Add(this.lblKpi5Title);
            this.cardHoaDon.Dock = DockStyle.Fill;
            this.cardHoaDon.Margin = new Padding(4);
            this.lblKpi5Title.AutoSize = true;
            this.lblKpi5Title.Font = new Font("Segoe UI", 9F);
            this.lblKpi5Title.ForeColor = Color.FromArgb(254, 243, 199);
            this.lblKpi5Title.Location = new Point(10, 10);
            this.lblKpi5Title.Text = "Hóa đơn";
            this.lblKpiHoaDon.AutoSize = true;
            this.lblKpiHoaDon.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblKpiHoaDon.ForeColor = Color.White;
            this.lblKpiHoaDon.Location = new Point(10, 38);
            this.lblKpiHoaDon.Text = "0";

            this.cardDoanhThu.BackColor = Color.FromArgb(220, 38, 38);
            this.cardDoanhThu.Controls.Add(this.lblKpiDoanhThu);
            this.cardDoanhThu.Controls.Add(this.lblKpi6Title);
            this.cardDoanhThu.Dock = DockStyle.Fill;
            this.cardDoanhThu.Margin = new Padding(4);
            this.lblKpi6Title.AutoSize = true;
            this.lblKpi6Title.Font = new Font("Segoe UI", 9F);
            this.lblKpi6Title.ForeColor = Color.FromArgb(254, 226, 226);
            this.lblKpi6Title.Location = new Point(10, 10);
            this.lblKpi6Title.Text = "Tổng tiền thu";
            this.lblKpiDoanhThu.AutoSize = true;
            this.lblKpiDoanhThu.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblKpiDoanhThu.ForeColor = Color.White;
            this.lblKpiDoanhThu.Location = new Point(10, 43);
            this.lblKpiDoanhThu.Text = "0 VNĐ";
            // 
            // tlpGrids
            // 
            this.tlpGrids.ColumnCount = 1;
            this.tlpGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.tlpGrids.Controls.Add(this.tlpVisual, 0, 0);
            this.tlpGrids.Controls.Add(this.grpGiaoDich, 0, 1);
            this.tlpGrids.Dock = DockStyle.Fill;
            this.tlpGrids.Location = new Point(6, 100);
            this.tlpGrids.Name = "tlpGrids";
            this.tlpGrids.RowCount = 2;
            this.tlpGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            this.tlpGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            this.tlpGrids.Size = new Size(1016, 428);
            this.tlpGrids.TabIndex = 1;
            // 
            // grpPhongDangO
            // 
            this.grpPhongDangO.BackColor = Color.White;
            this.grpPhongDangO.Controls.Add(this.dgvPhongDangO);
            this.grpPhongDangO.Dock = DockStyle.Fill;
            this.grpPhongDangO.Margin = new Padding(4, 4, 4, 4);
            this.grpPhongDangO.Name = "grpPhongDangO";
            this.grpPhongDangO.Padding = new Padding(8);
            this.grpPhongDangO.Size = new Size(400, 248);
            this.grpPhongDangO.TabIndex = 1;
            this.grpPhongDangO.TabStop = false;
            this.grpPhongDangO.Text = "Phòng đang lưu trú (Chưa xuất HĐ)";
            // 
            // dgvPhongDangO
            // 
            this.dgvPhongDangO.DataSource = this.bsActiveRooms;
            this.dgvPhongDangO.Dock = DockStyle.Fill;
            this.dgvPhongDangO.Location = new Point(8, 23);
            this.dgvPhongDangO.Name = "dgvPhongDangO";
            this.dgvPhongDangO.Size = new Size(384, 217);
            this.dgvPhongDangO.TabIndex = 0;
            // 
            // grpGiaoDich
            // 
            this.grpGiaoDich.BackColor = Color.White;
            this.grpGiaoDich.Controls.Add(this.dgvGiaoDich);
            this.grpGiaoDich.Dock = DockStyle.Fill;
            this.grpGiaoDich.Margin = new Padding(4, 4, 4, 4);
            this.grpGiaoDich.Name = "grpGiaoDich";
            this.grpGiaoDich.Padding = new Padding(8);
            this.grpGiaoDich.Size = new Size(1008, 163);
            this.grpGiaoDich.TabIndex = 1;
            this.grpGiaoDich.TabStop = false;
            this.grpGiaoDich.Text = "Chứng từ Doanh thu gần đây (Hóa đơn & Phiếu thu DV)";
            // 
            // dgvGiaoDich
            // 
            this.dgvGiaoDich.DataSource = this.bsTransactions;
            this.dgvGiaoDich.Dock = DockStyle.Fill;
            this.dgvGiaoDich.Location = new Point(8, 23);
            this.dgvGiaoDich.Name = "dgvGiaoDich";
            this.dgvGiaoDich.Size = new Size(992, 132);
            this.dgvGiaoDich.TabIndex = 0;
            // 
            // tabBieuDoQR
            // 
            this.tabBieuDoQR.BackColor = Color.FromArgb(245, 247, 250);
            this.tabBieuDoQR.Controls.Add(this.grpQr);
            this.tabBieuDoQR.Location = new Point(4, 26);
            this.tabBieuDoQR.Name = "tabBieuDoQR";
            this.tabBieuDoQR.Padding = new Padding(6);
            this.tabBieuDoQR.Size = new Size(1028, 534);
            this.tabBieuDoQR.TabIndex = 1;
            this.tabBieuDoQR.Text = "Tạo mã QR";
            // 
            // tlpVisual
            // 
            this.tlpVisual.ColumnCount = 2;
            this.tlpVisual.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.tlpVisual.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.tlpVisual.Controls.Add(this.grpChart, 0, 0);
            this.tlpVisual.Controls.Add(this.grpPhongDangO, 1, 0);
            this.tlpVisual.Dock = DockStyle.Fill;
            this.tlpVisual.Location = new Point(0, 0);
            this.tlpVisual.Margin = new Padding(0);
            this.tlpVisual.Name = "tlpVisual";
            this.tlpVisual.RowCount = 1;
            this.tlpVisual.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.tlpVisual.Size = new Size(1016, 256);
            this.tlpVisual.TabIndex = 0;
            // 
            // grpChart
            // 
            this.grpChart.BackColor = Color.White;
            this.grpChart.Controls.Add(this.formsPlot1);
            this.grpChart.Controls.Add(this.pnlChartButtons);
            this.grpChart.Dock = DockStyle.Fill;
            this.grpChart.Margin = new Padding(4);
            this.grpChart.Name = "grpChart";
            this.grpChart.Padding = new Padding(8);
            this.grpChart.Size = new Size(601, 248);
            this.grpChart.TabIndex = 0;
            this.grpChart.TabStop = false;
            this.grpChart.Text = "Biểu đồ Doanh thu & Công suất (Cuộn chuột để Zoom, kéo để Pan)";
            // 
            // pnlChartButtons
            // 
            this.pnlChartButtons.Controls.Add(this.btnLuuBieuDo);
            this.pnlChartButtons.Controls.Add(this.btnBieuDoTron);
            this.pnlChartButtons.Controls.Add(this.btnBieuDoCot);
            this.pnlChartButtons.Dock = DockStyle.Top;
            this.pnlChartButtons.Location = new Point(8, 23);
            this.pnlChartButtons.Name = "pnlChartButtons";
            this.pnlChartButtons.Size = new Size(585, 38);
            this.pnlChartButtons.TabIndex = 0;
            // 
            // btnBieuDoCot
            // 
            this.btnBieuDoCot.Location = new Point(0, 3);
            this.btnBieuDoCot.Name = "btnBieuDoCot";
            this.btnBieuDoCot.Size = new Size(172, 30);
            this.btnBieuDoCot.TabIndex = 0;
            this.btnBieuDoCot.Text = "Biểu đồ Cột (Khu vực)";
            this.btnBieuDoCot.Click += this.btnBieuDoCot_Click;
            // 
            // btnBieuDoTron
            // 
            this.btnBieuDoTron.Location = new Point(180, 3);
            this.btnBieuDoTron.Name = "btnBieuDoTron";
            this.btnBieuDoTron.Size = new Size(185, 30);
            this.btnBieuDoTron.TabIndex = 1;
            this.btnBieuDoTron.Text = "Biểu đồ Tròn (Công suất)";
            this.btnBieuDoTron.Click += this.btnBieuDoTron_Click;
            // 
            // btnLuuBieuDo
            // 
            this.btnLuuBieuDo.Location = new Point(373, 3);
            this.btnLuuBieuDo.Name = "btnLuuBieuDo";
            this.btnLuuBieuDo.Size = new Size(130, 30);
            this.btnLuuBieuDo.TabIndex = 2;
            this.btnLuuBieuDo.Text = "Lưu ảnh (.png)";
            this.btnLuuBieuDo.Click += this.btnLuuBieuDo_Click;
            // 
            // formsPlot1
            // 
            this.formsPlot1.Dock = DockStyle.Fill;
            this.formsPlot1.Location = new Point(8, 61);
            this.formsPlot1.Name = "formsPlot1";
            this.formsPlot1.Size = new Size(585, 179);
            this.formsPlot1.TabIndex = 1;
            // 
            // grpQr
            // 
            this.grpQr.BackColor = Color.White;
            this.grpQr.Controls.Add(this.picQr);
            this.grpQr.Controls.Add(this.btnLuuQr);
            this.grpQr.Controls.Add(this.btnTaoQr);
            this.grpQr.Controls.Add(this.txtQrContent);
            this.grpQr.Controls.Add(this.lblQrPrompt);
            this.grpQr.Dock = DockStyle.Fill;
            this.grpQr.Margin = new Padding(4);
            this.grpQr.Name = "grpQr";
            this.grpQr.Padding = new Padding(12);
            this.grpQr.Size = new Size(328, 514);
            this.grpQr.TabIndex = 1;
            this.grpQr.TabStop = false;
            this.grpQr.Text = "Tạo Mã QR tra cứu (QRCoder)";
            // 
            // lblQrPrompt
            // 
            this.lblQrPrompt.AutoSize = true;
            this.lblQrPrompt.Font = new Font("Segoe UI", 9F);
            this.lblQrPrompt.Location = new Point(14, 30);
            this.lblQrPrompt.Name = "lblQrPrompt";
            this.lblQrPrompt.Size = new Size(215, 15);
            this.lblQrPrompt.Text = "Nội dung mã hóa QR (Hóa đơn / Wi-Fi):";
            // 
            // txtQrContent
            // 
            this.txtQrContent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtQrContent.Font = new Font("Segoe UI", 9.25F);
            this.txtQrContent.Location = new Point(14, 52);
            this.txtQrContent.Multiline = true;
            this.txtQrContent.Name = "txtQrContent";
            this.txtQrContent.Size = new Size(298, 54);
            this.txtQrContent.TabIndex = 0;
            this.txtQrContent.Text = "KHACHSAN:QLKhachSan|TCVN4391:2015|HOTLINE:0901000001";
            // 
            // btnTaoQr
            // 
            this.btnTaoQr.Location = new Point(14, 114);
            this.btnTaoQr.Name = "btnTaoQr";
            this.btnTaoQr.Size = new Size(142, 32);
            this.btnTaoQr.TabIndex = 1;
            this.btnTaoQr.Text = "Tạo mã QR";
            this.btnTaoQr.Click += this.btnTaoQr_Click;
            // 
            // btnLuuQr
            // 
            this.btnLuuQr.Location = new Point(164, 114);
            this.btnLuuQr.Name = "btnLuuQr";
            this.btnLuuQr.Size = new Size(148, 32);
            this.btnLuuQr.TabIndex = 2;
            this.btnLuuQr.Text = "Lưu ảnh QR (.png)";
            this.btnLuuQr.Click += this.btnLuuQr_Click;
            // 
            // picQr
            // 
            this.picQr.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.picQr.BackColor = Color.White;
            this.picQr.BorderStyle = BorderStyle.FixedSingle;
            this.picQr.Location = new Point(14, 158);
            this.picQr.Name = "picQr";
            this.picQr.Size = new Size(298, 338);
            this.picQr.SizeMode = PictureBoxSizeMode.Zoom;
            this.picQr.TabIndex = 3;
            this.picQr.TabStop = false;
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(1060, 640);
            this.Controls.Add(this.tabDashboard);
            this.Controls.Add(this.pnlTopActions);
            this.Name = "frmDashboard";
            this.Padding = new Padding(12);
            this.Text = "Trang chủ / Dashboard";
            this.Load += this.frmDashboard_Load;
            this.pnlTopActions.ResumeLayout(false);
            this.pnlTopActions.PerformLayout();
            this.tabDashboard.ResumeLayout(false);
            this.tabTongQuan.ResumeLayout(false);
            this.tlpGrids.ResumeLayout(false);
            this.grpPhongDangO.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhongDangO)).EndInit();
            this.grpGiaoDich.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).EndInit();
            this.tlpKpi.ResumeLayout(false);
            this.cardTongPhong.ResumeLayout(false);
            this.cardTongPhong.PerformLayout();
            this.cardDangO.ResumeLayout(false);
            this.cardDangO.PerformLayout();
            this.cardPhongTrong.ResumeLayout(false);
            this.cardPhongTrong.PerformLayout();
            this.cardKhachHang.ResumeLayout(false);
            this.cardKhachHang.PerformLayout();
            this.cardHoaDon.ResumeLayout(false);
            this.cardHoaDon.PerformLayout();
            this.cardDoanhThu.ResumeLayout(false);
            this.cardDoanhThu.PerformLayout();
            this.tabBieuDoQR.ResumeLayout(false);
            this.tlpVisual.ResumeLayout(false);
            this.grpChart.ResumeLayout(false);
            this.pnlChartButtons.ResumeLayout(false);
            this.grpQr.ResumeLayout(false);
            this.grpQr.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsActiveRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsTransactions)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
