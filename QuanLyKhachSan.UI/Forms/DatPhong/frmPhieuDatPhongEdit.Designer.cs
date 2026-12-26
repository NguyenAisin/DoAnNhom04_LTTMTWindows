namespace QuanLyKhachSan.UI.Forms
{
    partial class frmPhieuDatPhongEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private TextBox txtMaPDP = null!;
        private Label lblField2 = null!;
        private NumericUpDown numSoPDP = null!;
        private Label lblField3 = null!;
        private DateTimePicker dtpNgayNhan = null!;
        private Label lblField4 = null!;
        private DateTimePicker dtpNgayTra = null!;
        private Label lblField5 = null!;
        private NumericUpDown numTienCoc = null!;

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
            this.txtMaPDP = new TextBox();
            this.lblField2 = new Label();
            this.numSoPDP = new NumericUpDown();
            this.lblField3 = new Label();
            this.dtpNgayNhan = new DateTimePicker();
            this.lblField4 = new Label();
            this.dtpNgayTra = new DateTimePicker();
            this.lblField5 = new Label();
            this.numTienCoc = new NumericUpDown();

            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoPDP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTienCoc)).BeginInit();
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
            this.lblTitle.Text = "LẬP PHIẾU ĐẶT PHÒNG";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.txtMaPDP);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.numSoPDP);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.dtpNgayNhan);
            this.grpFields.Controls.Add(this.lblField4);
            this.grpFields.Controls.Add(this.dtpNgayTra);
            this.grpFields.Controls.Add(this.lblField5);
            this.grpFields.Controls.Add(this.numTienCoc);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 246);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Mã phiếu đặt (*):";
            this.txtMaPDP.Location = new Point(170, 32);
            this.txtMaPDP.Name = "txtMaPDP";
            this.txtMaPDP.Size = new Size(290, 25);
            this.txtMaPDP.TabIndex = 0;
            this.txtMaPDP.Validating += this.txtMaPDP_Validating;
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 76);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Số lượng phòng:";
            this.numSoPDP.Location = new Point(170, 72);
            this.numSoPDP.Name = "numSoPDP";
            this.numSoPDP.Size = new Size(290, 25);
            this.numSoPDP.TabIndex = 1;
            this.numSoPDP.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoPDP.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numSoPDP.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 116);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Ngày nhận phòng (*):";
            this.dtpNgayNhan.Location = new Point(170, 112);
            this.dtpNgayNhan.Name = "dtpNgayNhan";
            this.dtpNgayNhan.Size = new Size(290, 25);
            this.dtpNgayNhan.TabIndex = 2;
            this.dtpNgayNhan.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayNhan.Format = DateTimePickerFormat.Custom;
            this.lblField4.AutoSize = true;
            this.lblField4.Location = new Point(20, 156);
            this.lblField4.Name = "lblField4";
            this.lblField4.Text = "Ngày trả dự kiến (*):";
            this.dtpNgayTra.Location = new Point(170, 152);
            this.dtpNgayTra.Name = "dtpNgayTra";
            this.dtpNgayTra.Size = new Size(290, 25);
            this.dtpNgayTra.TabIndex = 3;
            this.dtpNgayTra.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayTra.Format = DateTimePickerFormat.Custom;
            this.dtpNgayTra.Validating += this.dtpNgayTra_Validating;
            this.lblField5.AutoSize = true;
            this.lblField5.Location = new Point(20, 196);
            this.lblField5.Name = "lblField5";
            this.lblField5.Text = "Tiền đặt cọc (VNĐ):";
            this.numTienCoc.Location = new Point(170, 192);
            this.numTienCoc.Name = "numTienCoc";
            this.numTienCoc.Size = new Size(290, 25);
            this.numTienCoc.TabIndex = 4;
            this.numTienCoc.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.numTienCoc.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
            this.numTienCoc.ThousandsSeparator = true;

            // 
            // btnLuu
            // 
            this.btnLuu.Location = new Point(240, 334);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(135, 36);
            this.btnLuu.TabIndex = 5;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += this.btnLuu_Click;
            // 
            // btnHuy
            // 
            this.btnHuy.CausesValidation = false;
            this.btnHuy.Location = new Point(385, 334);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(115, 36);
            this.btnHuy.TabIndex = 6;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += this.btnHuy_Click;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmPhieuDatPhongEdit
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(520, 386);

            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpFields);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPhieuDatPhongEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "LẬP PHIẾU ĐẶT PHÒNG";
            this.Load += this.Form_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFields.ResumeLayout(false);
            this.grpFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoPDP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTienCoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
