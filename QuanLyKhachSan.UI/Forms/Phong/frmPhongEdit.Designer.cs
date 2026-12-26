namespace QuanLyKhachSan.UI.Forms
{
    partial class frmPhongEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private TextBox txtMaPhong = null!;
        private Label lblField2 = null!;
        private TextBox txtSoPhong = null!;
        private Label lblField3 = null!;
        private NumericUpDown numSoNguoiO = null!;
        private Label lblField4 = null!;
        private NumericUpDown numDonGia = null!;
        private Label lblField5 = null!;
        private ComboBox cboKhuVuc = null!;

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
            this.txtMaPhong = new TextBox();
            this.lblField2 = new Label();
            this.txtSoPhong = new TextBox();
            this.lblField3 = new Label();
            this.numSoNguoiO = new NumericUpDown();
            this.lblField4 = new Label();
            this.numDonGia = new NumericUpDown();
            this.lblField5 = new Label();
            this.cboKhuVuc = new ComboBox();

            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNguoiO)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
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
            this.lblTitle.Text = "THÊM PHÒNG KHÁCH SẠN";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.txtMaPhong);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.txtSoPhong);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.numSoNguoiO);
            this.grpFields.Controls.Add(this.lblField4);
            this.grpFields.Controls.Add(this.numDonGia);
            this.grpFields.Controls.Add(this.lblField5);
            this.grpFields.Controls.Add(this.cboKhuVuc);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 246);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Mã phòng (*):";
            this.txtMaPhong.Location = new Point(170, 32);
            this.txtMaPhong.Name = "txtMaPhong";
            this.txtMaPhong.Size = new Size(290, 25);
            this.txtMaPhong.TabIndex = 0;
            this.txtMaPhong.Validating += this.txtMaPhong_Validating;
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 76);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Số phòng (*):";
            this.txtSoPhong.Location = new Point(170, 72);
            this.txtSoPhong.Name = "txtSoPhong";
            this.txtSoPhong.Size = new Size(290, 25);
            this.txtSoPhong.TabIndex = 1;
            this.txtSoPhong.PlaceholderText = "VD: 204";
            this.txtSoPhong.Validating += this.txtSoPhong_Validating;
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 116);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Số người ở tối đa:";
            this.numSoNguoiO.Location = new Point(170, 112);
            this.numSoNguoiO.Name = "numSoNguoiO";
            this.numSoNguoiO.Size = new Size(290, 25);
            this.numSoNguoiO.TabIndex = 2;
            this.numSoNguoiO.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoNguoiO.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numSoNguoiO.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.lblField4.AutoSize = true;
            this.lblField4.Location = new Point(20, 156);
            this.lblField4.Name = "lblField4";
            this.lblField4.Text = "Đơn giá (VNĐ/đêm):";
            this.numDonGia.Location = new Point(170, 152);
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new Size(290, 25);
            this.numDonGia.TabIndex = 3;
            this.numDonGia.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.numDonGia.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
            this.numDonGia.ThousandsSeparator = true;
            this.lblField5.AutoSize = true;
            this.lblField5.Location = new Point(20, 196);
            this.lblField5.Name = "lblField5";
            this.lblField5.Text = "Thuộc khu vực (*):";
            this.cboKhuVuc.Location = new Point(170, 192);
            this.cboKhuVuc.Name = "cboKhuVuc";
            this.cboKhuVuc.Size = new Size(290, 25);
            this.cboKhuVuc.TabIndex = 4;
            this.cboKhuVuc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboKhuVuc.FormattingEnabled = true;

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
            // frmPhongEdit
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
            this.Name = "frmPhongEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "THÊM PHÒNG KHÁCH SẠN";
            this.Load += this.Form_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFields.ResumeLayout(false);
            this.grpFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNguoiO)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
