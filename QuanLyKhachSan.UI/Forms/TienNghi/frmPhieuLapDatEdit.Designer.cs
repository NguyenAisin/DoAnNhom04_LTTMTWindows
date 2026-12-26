namespace QuanLyKhachSan.UI.Forms
{
    partial class frmPhieuLapDatEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private TextBox txtMaPLD = null!;
        private Label lblField2 = null!;
        private DateTimePicker dtpNgayLD = null!;
        private Label lblField3 = null!;
        private ComboBox cboPhong = null!;
        private Label lblField4 = null!;
        private ComboBox cboTrangThai = null!;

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
            this.txtMaPLD = new TextBox();
            this.lblField2 = new Label();
            this.dtpNgayLD = new DateTimePicker();
            this.lblField3 = new Label();
            this.cboPhong = new ComboBox();
            this.lblField4 = new Label();
            this.cboTrangThai = new ComboBox();

            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFields.SuspendLayout();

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
            this.lblTitle.Text = "LẬP PHIẾU LẮP ĐẶT TIỆN NGHI";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.txtMaPLD);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.dtpNgayLD);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.cboPhong);
            this.grpFields.Controls.Add(this.lblField4);
            this.grpFields.Controls.Add(this.cboTrangThai);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 206);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Mã phiếu LĐ (*):";
            this.txtMaPLD.Location = new Point(170, 32);
            this.txtMaPLD.Name = "txtMaPLD";
            this.txtMaPLD.Size = new Size(290, 25);
            this.txtMaPLD.TabIndex = 0;
            this.txtMaPLD.Validating += this.txtMaPLD_Validating;
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 76);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Ngày lắp đặt (*):";
            this.dtpNgayLD.Location = new Point(170, 72);
            this.dtpNgayLD.Name = "dtpNgayLD";
            this.dtpNgayLD.Size = new Size(290, 25);
            this.dtpNgayLD.TabIndex = 1;
            this.dtpNgayLD.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayLD.Format = DateTimePickerFormat.Custom;
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 116);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Phòng lắp đặt (*):";
            this.cboPhong.Location = new Point(170, 112);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new Size(290, 25);
            this.cboPhong.TabIndex = 2;
            this.cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhong.FormattingEnabled = true;
            this.lblField4.AutoSize = true;
            this.lblField4.Location = new Point(20, 156);
            this.lblField4.Name = "lblField4";
            this.lblField4.Text = "Trạng thái (*):";
            this.cboTrangThai.Location = new Point(170, 152);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new Size(290, 25);
            this.cboTrangThai.TabIndex = 3;
            this.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDown;
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] { "Hoàn thành", "Đang lắp đặt", "Bảo trì" });
            this.cboTrangThai.Validating += this.cboTrangThai_Validating;

            // 
            // btnLuu
            // 
            this.btnLuu.Location = new Point(240, 294);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(135, 36);
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += this.btnLuu_Click;
            // 
            // btnHuy
            // 
            this.btnHuy.CausesValidation = false;
            this.btnHuy.Location = new Point(385, 294);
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
            // frmPhieuLapDatEdit
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(520, 346);

            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpFields);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPhieuLapDatEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "LẬP PHIẾU LẮP ĐẶT TIỆN NGHI";
            this.Load += this.Form_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFields.ResumeLayout(false);
            this.grpFields.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
