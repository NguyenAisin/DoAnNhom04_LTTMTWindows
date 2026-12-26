namespace QuanLyKhachSan.UI.Forms
{
    partial class frmPhieuThuDVEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private TextBox txtMaPhieuThu = null!;
        private Label lblField2 = null!;
        private DateTimePicker dtpNgayThu = null!;
        private Label lblField3 = null!;
        private ComboBox cboPhieuSD = null!;
        private Label lblSummaryDV = null!;
        private Label lblField4 = null!;
        private NumericUpDown numThanhTien = null!;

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
            this.txtMaPhieuThu = new TextBox();
            this.lblField2 = new Label();
            this.dtpNgayThu = new DateTimePicker();
            this.lblField3 = new Label();
            this.cboPhieuSD = new ComboBox();
            this.lblSummaryDV = new Label();
            this.lblField4 = new Label();
            this.numThanhTien = new NumericUpDown();

            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThanhTien)).BeginInit();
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
            this.pnlHeader.Size = new Size(520, 58);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "LẬP PHIẾU THU DỊCH VỤ";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.txtMaPhieuThu);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.dtpNgayThu);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.cboPhieuSD);
            this.grpFields.Controls.Add(this.lblSummaryDV);
            this.grpFields.Controls.Add(this.lblField4);
            this.grpFields.Controls.Add(this.numThanhTien);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 252);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Mã phiếu thu (*):";
            this.txtMaPhieuThu.Location = new Point(170, 32);
            this.txtMaPhieuThu.Name = "txtMaPhieuThu";
            this.txtMaPhieuThu.Size = new Size(290, 25);
            this.txtMaPhieuThu.TabIndex = 0;
            this.txtMaPhieuThu.Validating += this.txtMaPhieuThu_Validating;
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 76);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Ngày thu (*):";
            this.dtpNgayThu.Location = new Point(170, 72);
            this.dtpNgayThu.Name = "dtpNgayThu";
            this.dtpNgayThu.Size = new Size(290, 25);
            this.dtpNgayThu.TabIndex = 1;
            this.dtpNgayThu.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayThu.Format = DateTimePickerFormat.Custom;
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 116);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Phiếu sử dụng (*):";
            this.cboPhieuSD.Location = new Point(170, 112);
            this.cboPhieuSD.Name = "cboPhieuSD";
            this.cboPhieuSD.Size = new Size(290, 25);
            this.cboPhieuSD.TabIndex = 2;
            this.cboPhieuSD.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhieuSD.FormattingEnabled = true;
            this.cboPhieuSD.SelectedIndexChanged += this.cboPhieuSD_SelectedIndexChanged;
            this.lblSummaryDV.BackColor = Color.FromArgb(239, 246, 255);
            this.lblSummaryDV.BorderStyle = BorderStyle.FixedSingle;
            this.lblSummaryDV.Font = new Font("Segoe UI", 8.75F);
            this.lblSummaryDV.ForeColor = Color.FromArgb(14, 82, 79);
            this.lblSummaryDV.Location = new Point(20, 152);
            this.lblSummaryDV.Name = "lblSummaryDV";
            this.lblSummaryDV.Padding = new Padding(6);
            this.lblSummaryDV.Size = new Size(440, 36);
            this.lblSummaryDV.Text = "Tổng DV: 0 đ | Đã thu: 0 đ | Còn lại: 0 đ";
            this.lblField4.AutoSize = true;
            this.lblField4.Location = new Point(20, 202);
            this.lblField4.Name = "lblField4";
            this.lblField4.Text = "Số tiền thu (*):";
            this.numThanhTien.Location = new Point(170, 198);
            this.numThanhTien.Name = "numThanhTien";
            this.numThanhTien.Size = new Size(290, 25);
            this.numThanhTien.TabIndex = 3;
            this.numThanhTien.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.numThanhTien.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
            this.numThanhTien.ThousandsSeparator = true;

            // 
            // btnLuu
            // 
            this.btnLuu.Location = new Point(240, 340);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(135, 36);
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += this.btnLuu_Click;
            // 
            // btnHuy
            // 
            this.btnHuy.CausesValidation = false;
            this.btnHuy.Location = new Point(385, 340);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(115, 36);
            this.btnHuy.TabIndex = 5;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += this.btnHuy_Click;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmPhieuThuDVEdit
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(520, 392);

            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpFields);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPhieuThuDVEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "LẬP PHIẾU THU DỊCH VỤ";
            this.Load += this.Form_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFields.ResumeLayout(false);
            this.grpFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numThanhTien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
