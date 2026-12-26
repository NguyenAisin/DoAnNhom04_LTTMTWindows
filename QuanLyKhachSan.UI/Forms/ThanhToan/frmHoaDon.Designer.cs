namespace QuanLyKhachSan.UI.Forms
{
    partial class frmHoaDon
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlToolbar = null!;
        private TextBox txtTimKiem = null!;
        private Button btnTimKiem = null!;
        private Button btnLamMoi = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnXuatExcel = null!;
        private Button btnInPdf = null!;
        private Button btnMaQr = null!;
        private Panel pnlFooter = null!;
        private Label lblTongSo = null!;
        private Label lblHint = null!;
        private Panel pnlGridCard = null!;
        private DataGridView dgvData = null!;
        private BindingSource bindingSource1 = null!;
        private ContextMenuStrip contextMenuStrip1 = null!;
        private ToolStripMenuItem mnuCtxXemChiTiet = null!;
        private ToolStripMenuItem mnuCtxSua = null!;
        private ToolStripMenuItem mnuCtxXoa = null!;
        private ToolStripSeparator sepCtx = null!;
        private ToolStripMenuItem mnuCtxXuatExcel = null!;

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
            this.pnlToolbar = new Panel();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.btnLamMoi = new Button();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnXuatExcel = new Button();
            this.btnInPdf = new Button();
            this.btnMaQr = new Button();
            this.pnlFooter = new Panel();
            this.lblTongSo = new Label();
            this.lblHint = new Label();
            this.pnlGridCard = new Panel();
            this.dgvData = new DataGridView();
            this.bindingSource1 = new BindingSource(this.components);
            this.contextMenuStrip1 = new ContextMenuStrip(this.components);
            this.mnuCtxXemChiTiet = new ToolStripMenuItem("Xem chi tiết bản ghi");
            this.mnuCtxSua = new ToolStripMenuItem("Sửa thông tin");
            this.mnuCtxXoa = new ToolStripMenuItem("Xóa bản ghi");
            this.sepCtx = new ToolStripSeparator();
            this.mnuCtxXuatExcel = new ToolStripMenuItem("Xuất danh sách ra Excel (.xlsx)");
            this.pnlToolbar.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = Color.White;
            this.pnlToolbar.Controls.Add(this.btnMaQr);
            this.pnlToolbar.Controls.Add(this.btnInPdf);
            this.pnlToolbar.Controls.Add(this.btnXuatExcel);
            this.pnlToolbar.Controls.Add(this.btnXoa);
            this.pnlToolbar.Controls.Add(this.btnSua);
            this.pnlToolbar.Controls.Add(this.btnThem);
            this.pnlToolbar.Controls.Add(this.btnLamMoi);
            this.pnlToolbar.Controls.Add(this.btnTimKiem);
            this.pnlToolbar.Controls.Add(this.txtTimKiem);
            this.pnlToolbar.Dock = DockStyle.Top;
            this.pnlToolbar.Location = new Point(12, 12);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new Size(1036, 56);
            this.pnlToolbar.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Font = new Font("Segoe UI", 10F);
            this.txtTimKiem.Location = new Point(12, 15);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "Tìm theo Mã HĐ, Phòng, Khách hàng, NV...";
            this.txtTimKiem.Size = new Size(180, 25);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.KeyDown += this.txtTimKiem_KeyDown;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new Point(196, 11);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(76, 34);
            this.btnTimKiem.TabIndex = 1;
            this.btnTimKiem.Text = "Tìm";
            this.btnTimKiem.Click += this.btnTimKiem_Click;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new Point(278, 11);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(76, 34);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "Tải lại";
            this.btnLamMoi.Click += this.btnLamMoi_Click;
            // 
            // btnThem
            // 
            this.btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnThem.Location = new Point(358, 11);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(102, 34);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "+ Thêm mới";
            this.btnThem.Click += this.btnThem_Click;
            // 
            // btnSua
            // 
            this.btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSua.Location = new Point(466, 11);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(82, 34);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += this.btnSua_Click;
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXoa.Location = new Point(554, 11);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(82, 34);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += this.btnXoa_Click;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnXuatExcel.Location = new Point(642, 11);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new Size(124, 34);
            this.btnXuatExcel.TabIndex = 6;
            this.btnXuatExcel.Text = "Xuất Excel (.xlsx)";
            this.btnXuatExcel.Click += this.btnXuatExcel_Click;
            // 
            // btnInPdf
            // 
            this.btnInPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnInPdf.Location = new Point(772, 11);
            this.btnInPdf.Name = "btnInPdf";
            this.btnInPdf.Size = new Size(122, 34);
            this.btnInPdf.TabIndex = 7;
            this.btnInPdf.Text = "In PDF (QuestPDF)";
            this.btnInPdf.Click += this.btnInPdf_Click;
            // 
            // btnMaQr
            // 
            this.btnMaQr.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnMaQr.Location = new Point(900, 11);
            this.btnMaQr.Name = "btnMaQr";
            this.btnMaQr.Size = new Size(122, 34);
            this.btnMaQr.TabIndex = 8;
            this.btnMaQr.Text = "Mã QR Hóa đơn";
            this.btnMaQr.Click += this.btnMaQr_Click;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = Color.White;
            this.pnlFooter.Controls.Add(this.lblHint);
            this.pnlFooter.Controls.Add(this.lblTongSo);
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Location = new Point(12, 596);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new Size(1036, 32);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblTongSo
            // 
            this.lblTongSo.AutoSize = true;
            this.lblTongSo.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
            this.lblTongSo.ForeColor = Color.FromArgb(14, 82, 79);
            this.lblTongSo.Location = new Point(12, 7);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new Size(130, 17);
            this.lblTongSo.Text = "Tổng số: 0 bản ghi";
            // 
            // lblHint
            // 
            this.lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblHint.Font = new Font("Segoe UI", 8.75F, FontStyle.Italic);
            this.lblHint.ForeColor = Color.FromArgb(76, 96, 113);
            this.lblHint.Location = new Point(520, 7);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(504, 17);
            this.lblHint.Text = "Nhấp đúp để sửa   •   Chuột phải để mở tùy chọn";
            this.lblHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new ToolStripItem[] {
                this.mnuCtxXemChiTiet, this.mnuCtxSua, this.mnuCtxXoa, this.sepCtx, this.mnuCtxXuatExcel
            });
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new Size(235, 98);
            this.mnuCtxXemChiTiet.Click += this.mnuCtxXemChiTiet_Click;
            this.mnuCtxSua.Click += this.mnuCtxSua_Click;
            this.mnuCtxXoa.Click += this.mnuCtxXoa_Click;
            this.mnuCtxXuatExcel.Click += this.mnuCtxXuatExcel_Click;
            // 
            // pnlGridCard
            // 
            this.pnlGridCard.BackColor = Color.White;
            this.pnlGridCard.Controls.Add(this.dgvData);
            this.pnlGridCard.Dock = DockStyle.Fill;
            this.pnlGridCard.Location = new Point(12, 68);
            this.pnlGridCard.Name = "pnlGridCard";
            this.pnlGridCard.Padding = new Padding(0, 8, 0, 4);
            this.pnlGridCard.Size = new Size(1036, 528);
            this.pnlGridCard.TabIndex = 1;
            // 
            // dgvData
            // 
            this.dgvData.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvData.DataSource = this.bindingSource1;
            this.dgvData.Dock = DockStyle.Fill;
            this.dgvData.Location = new Point(0, 8);
            this.dgvData.Name = "dgvData";
            this.dgvData.Size = new Size(1036, 516);
            this.dgvData.TabIndex = 0;
            this.dgvData.CellDoubleClick += this.dgvData_CellDoubleClick;
            // 
            // frmHoaDon
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(1060, 640);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlToolbar);
            this.Name = "frmHoaDon";
            this.Padding = new Padding(12);
            this.Text = "Danh sách Hóa đơn Thanh toán";
            this.Load += this.Form_Load;
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
