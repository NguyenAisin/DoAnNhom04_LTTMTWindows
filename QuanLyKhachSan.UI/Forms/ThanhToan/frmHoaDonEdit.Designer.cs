namespace QuanLyKhachSan.UI.Forms
{
    partial class frmHoaDonEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private TextBox txtMaHD = null!;
        private Label lblField2 = null!;
        private DateTimePicker dtpNgayLap = null!;
        private Label lblField3 = null!;
        private ComboBox cboCTDatPhong = null!;
        private Label lblField4 = null!;
        private ComboBox cboNhanVien = null!;
        private Label lblField5 = null!;
        private NumericUpDown numDonGia = null!;
        private Label lblGoiY = null!;
        private Label lblField6 = null!;
        private NumericUpDown numThanhTien = null!;
        private GroupBox grpQrPreview = null!;
        private PictureBox picQr = null!;
        private Button btnLuuQr = null!;
        private Button btnLuu = null!;
        private Button btnHuy = null!;
        private ErrorProvider errorProvider1 = null!;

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
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.grpFields = new GroupBox();
            this.lblField1 = new Label();
            this.txtMaHD = new TextBox();
            this.lblField2 = new Label();
            this.dtpNgayLap = new DateTimePicker();
            this.lblField3 = new Label();
            this.cboCTDatPhong = new ComboBox();
            this.lblField4 = new Label();
            this.cboNhanVien = new ComboBox();
            this.lblField5 = new Label();
            this.numDonGia = new NumericUpDown();
            this.lblGoiY = new Label();
            this.lblField6 = new Label();
            this.numThanhTien = new NumericUpDown();
            this.grpQrPreview = new GroupBox();
            this.picQr = new PictureBox();
            this.btnLuuQr = new Button();
            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThanhTien)).BeginInit();
            this.grpQrPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = Color.FromArgb(23, 58, 68);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(770, 58);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "LẬP HÓA ĐƠN THANH TOÁN";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.txtMaHD);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.dtpNgayLap);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.cboCTDatPhong);
            this.grpFields.Controls.Add(this.lblField4);
            this.grpFields.Controls.Add(this.cboNhanVien);
            this.grpFields.Controls.Add(this.lblField5);
            this.grpFields.Controls.Add(this.numDonGia);
            this.grpFields.Controls.Add(this.lblGoiY);
            this.grpFields.Controls.Add(this.lblField6);
            this.grpFields.Controls.Add(this.numThanhTien);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 346);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Mã hóa đơn (*):";
            this.txtMaHD.Location = new Point(170, 32);
            this.txtMaHD.Name = "txtMaHD";
            this.txtMaHD.Size = new Size(290, 25);
            this.txtMaHD.TabIndex = 0;
            this.txtMaHD.Validating += this.txtMaHD_Validating;
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 76);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Ngày thanh toán (*):";
            this.dtpNgayLap.Location = new Point(170, 72);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new Size(290, 25);
            this.dtpNgayLap.TabIndex = 1;
            this.dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayLap.Format = DateTimePickerFormat.Custom;
            this.dtpNgayLap.ValueChanged += this.TriggerRecalc;
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 116);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Phòng trả (*):";
            this.cboCTDatPhong.Location = new Point(170, 112);
            this.cboCTDatPhong.Name = "cboCTDatPhong";
            this.cboCTDatPhong.Size = new Size(290, 25);
            this.cboCTDatPhong.TabIndex = 2;
            this.cboCTDatPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboCTDatPhong.FormattingEnabled = true;
            this.cboCTDatPhong.SelectedIndexChanged += this.TriggerRecalc;
            this.lblField4.AutoSize = true;
            this.lblField4.Location = new Point(20, 156);
            this.lblField4.Name = "lblField4";
            this.lblField4.Text = "Nhân viên lập (*):";
            this.cboNhanVien.Location = new Point(170, 152);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new Size(290, 25);
            this.cboNhanVien.TabIndex = 3;
            this.cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.lblField5.AutoSize = true;
            this.lblField5.Location = new Point(20, 196);
            this.lblField5.Name = "lblField5";
            this.lblField5.Text = "Đơn giá phòng:";
            this.numDonGia.Location = new Point(170, 192);
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new Size(290, 25);
            this.numDonGia.TabIndex = 4;
            this.numDonGia.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.numDonGia.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
            this.numDonGia.ThousandsSeparator = true;
            this.numDonGia.ValueChanged += this.TriggerRecalc;
            this.lblGoiY.BackColor = Color.FromArgb(239, 246, 255);
            this.lblGoiY.BorderStyle = BorderStyle.FixedSingle;
            this.lblGoiY.Font = new Font("Segoe UI", 8.75F);
            this.lblGoiY.ForeColor = Color.FromArgb(14, 82, 79);
            this.lblGoiY.Location = new Point(20, 232);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Padding = new Padding(6);
            this.lblGoiY.Size = new Size(440, 50);
            this.lblGoiY.Text = "Tự động tính tiền phòng + dịch vụ chưa thu + đền bù - tiền cọc";
            this.lblField6.AutoSize = true;
            this.lblField6.Location = new Point(20, 296);
            this.lblField6.Name = "lblField6";
            this.lblField6.Text = "Cần thu (đ)";
            this.numThanhTien.Location = new Point(170, 292);
            this.numThanhTien.Name = "numThanhTien";
            this.numThanhTien.Size = new Size(290, 25);
            this.numThanhTien.TabIndex = 5;
            this.numThanhTien.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.numThanhTien.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
            this.numThanhTien.ThousandsSeparator = true;
            this.numThanhTien.ValueChanged += this.numThanhTien_ValueChanged;
            // 
            // grpQrPreview
            // 
            this.grpQrPreview.BackColor = Color.White;
            this.grpQrPreview.Controls.Add(this.btnLuuQr);
            this.grpQrPreview.Controls.Add(this.picQr);
            this.grpQrPreview.Font = new Font("Segoe UI", 9.5F);
            this.grpQrPreview.Location = new Point(512, 74);
            this.grpQrPreview.Name = "grpQrPreview";
            this.grpQrPreview.Size = new Size(238, 346);
            this.grpQrPreview.TabStop = false;
            this.grpQrPreview.Text = "Mã QR đối soát";
            // 
            // picQr
            // 
            this.picQr.BorderStyle = BorderStyle.FixedSingle;
            this.picQr.Location = new Point(18, 32);
            this.picQr.Name = "picQr";
            this.picQr.Size = new Size(202, 202);
            this.picQr.SizeMode = PictureBoxSizeMode.Zoom;
            this.picQr.TabStop = false;
            // 
            // btnLuuQr
            // 
            this.btnLuuQr.CausesValidation = false;
            this.btnLuuQr.Location = new Point(18, 246);
            this.btnLuuQr.Name = "btnLuuQr";
            this.btnLuuQr.Size = new Size(202, 34);
            this.btnLuuQr.Text = "Lưu ảnh Mã QR (.png)";
            this.btnLuuQr.Click += this.btnLuuQr_Click;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new Point(490, 434);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(135, 36);
            this.btnLuu.TabIndex = 6;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += this.btnLuu_Click;
            // 
            // btnHuy
            // 
            this.btnHuy.CausesValidation = false;
            this.btnHuy.Location = new Point(635, 434);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(115, 36);
            this.btnHuy.TabIndex = 7;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += this.btnHuy_Click;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmHoaDonEdit
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(770, 486);
            this.Controls.Add(this.grpQrPreview);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpFields);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmHoaDonEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "LẬP HÓA ĐƠN THANH TOÁN";
            this.Load += this.Form_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFields.ResumeLayout(false);
            this.grpFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numThanhTien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQr)).EndInit();
            this.grpQrPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
