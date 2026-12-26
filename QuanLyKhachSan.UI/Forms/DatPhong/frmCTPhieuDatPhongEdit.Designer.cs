namespace QuanLyKhachSan.UI.Forms
{
    partial class frmCTPhieuDatPhongEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private ComboBox cboPhieuDP = null!;
        private Label lblBookingInfo = null!;
        private Label lblField2 = null!;
        private ComboBox cboPhong = null!;
        private Label lblField3 = null!;
        private ComboBox cboKhachHang = null!;
        private CheckBox chkAutoPSD = null!;
        private Label lblField4 = null!;
        private ComboBox cboPhieuSD = null!;
        private Label lblField5 = null!;
        private DateTimePicker dtpNgayLapPSD = null!;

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
            this.cboPhieuDP = new ComboBox();
            this.lblBookingInfo = new Label();
            this.lblField2 = new Label();
            this.cboPhong = new ComboBox();
            this.lblField3 = new Label();
            this.cboKhachHang = new ComboBox();
            this.chkAutoPSD = new CheckBox();
            this.lblField4 = new Label();
            this.cboPhieuSD = new ComboBox();
            this.lblField5 = new Label();
            this.dtpNgayLapPSD = new DateTimePicker();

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
            this.lblTitle.Text = "GÁN PHÒNG & KHÁCH LƯU TRÚ";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.cboPhieuDP);
            this.grpFields.Controls.Add(this.lblBookingInfo);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.cboPhong);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.cboKhachHang);
            this.grpFields.Controls.Add(this.chkAutoPSD);
            this.grpFields.Controls.Add(this.lblField4);
            this.grpFields.Controls.Add(this.cboPhieuSD);
            this.grpFields.Controls.Add(this.lblField5);
            this.grpFields.Controls.Add(this.dtpNgayLapPSD);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 324);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Phiếu đặt phòng (*):";
            this.cboPhieuDP.Location = new Point(170, 32);
            this.cboPhieuDP.Name = "cboPhieuDP";
            this.cboPhieuDP.Size = new Size(290, 25);
            this.cboPhieuDP.TabIndex = 0;
            this.cboPhieuDP.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhieuDP.FormattingEnabled = true;
            this.cboPhieuDP.SelectedIndexChanged += this.cboPhieuDP_SelectedIndexChanged;
            this.lblBookingInfo.BackColor = Color.FromArgb(239, 246, 255);
            this.lblBookingInfo.BorderStyle = BorderStyle.FixedSingle;
            this.lblBookingInfo.Font = new Font("Segoe UI", 8.75F);
            this.lblBookingInfo.ForeColor = Color.FromArgb(14, 82, 79);
            this.lblBookingInfo.Location = new Point(20, 72);
            this.lblBookingInfo.Name = "lblBookingInfo";
            this.lblBookingInfo.Padding = new Padding(6);
            this.lblBookingInfo.Size = new Size(440, 34);
            this.lblBookingInfo.Text = "Thông tin ngày nhận/trả của phiếu đặt phòng";
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 120);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Phòng khả dụng (*):";
            this.cboPhong.Location = new Point(170, 116);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new Size(290, 25);
            this.cboPhong.TabIndex = 1;
            this.cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhong.FormattingEnabled = true;
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 160);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Khách lưu trú (*):";
            this.cboKhachHang.Location = new Point(170, 156);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new Size(290, 25);
            this.cboKhachHang.TabIndex = 2;
            this.cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboKhachHang.FormattingEnabled = true;
            this.chkAutoPSD.AutoSize = true;
            this.chkAutoPSD.Checked = true;
            this.chkAutoPSD.Location = new Point(170, 198);
            this.chkAutoPSD.Name = "chkAutoPSD";
            this.chkAutoPSD.Size = new Size(280, 21);
            this.chkAutoPSD.TabIndex = 3;
            this.chkAutoPSD.Text = "Tự động tạo Phiếu sử dụng DV mới (EF Transaction)";
            this.chkAutoPSD.CheckedChanged += this.chkAutoPSD_CheckedChanged;
            this.lblField4.AutoSize = true;
            this.lblField4.Location = new Point(20, 234);
            this.lblField4.Name = "lblField4";
            this.lblField4.Text = "Hoặc chọn Phiếu SD:";
            this.cboPhieuSD.Location = new Point(170, 230);
            this.cboPhieuSD.Name = "cboPhieuSD";
            this.cboPhieuSD.Size = new Size(290, 25);
            this.cboPhieuSD.TabIndex = 4;
            this.cboPhieuSD.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhieuSD.FormattingEnabled = true;
            this.lblField5.AutoSize = true;
            this.lblField5.Location = new Point(20, 274);
            this.lblField5.Name = "lblField5";
            this.lblField5.Text = "Ngày lập Phiếu SD:";
            this.dtpNgayLapPSD.Location = new Point(170, 270);
            this.dtpNgayLapPSD.Name = "dtpNgayLapPSD";
            this.dtpNgayLapPSD.Size = new Size(290, 25);
            this.dtpNgayLapPSD.TabIndex = 5;
            this.dtpNgayLapPSD.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayLapPSD.Format = DateTimePickerFormat.Custom;

            // 
            // btnLuu
            // 
            this.btnLuu.Location = new Point(240, 412);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(135, 36);
            this.btnLuu.TabIndex = 6;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += this.btnLuu_Click;
            // 
            // btnHuy
            // 
            this.btnHuy.CausesValidation = false;
            this.btnHuy.Location = new Point(385, 412);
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
            // frmCTPhieuDatPhongEdit
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(520, 464);

            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpFields);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCTPhieuDatPhongEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "GÁN PHÒNG & KHÁCH LƯU TRÚ";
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
