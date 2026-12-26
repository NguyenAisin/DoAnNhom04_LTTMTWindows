namespace QuanLyKhachSan.UI.Forms
{
    partial class frmCTPhieuSuDungEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private ComboBox cboPhieuSD = null!;
        private Label lblField2 = null!;
        private ComboBox cboDichVu = null!;
        private Label lblField3 = null!;
        private NumericUpDown numSL = null!;
        private Label lblField4 = null!;
        private NumericUpDown numDonGia = null!;
        private Label lblThanhTien = null!;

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
            this.cboPhieuSD = new ComboBox();
            this.lblField2 = new Label();
            this.cboDichVu = new ComboBox();
            this.lblField3 = new Label();
            this.numSL = new NumericUpDown();
            this.lblField4 = new Label();
            this.numDonGia = new NumericUpDown();
            this.lblThanhTien = new Label();

            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).BeginInit();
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
            this.lblTitle.Text = "THÊM CHI TIẾT SỬ DỤNG DV";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.cboPhieuSD);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.cboDichVu);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.numSL);
            this.grpFields.Controls.Add(this.lblField4);
            this.grpFields.Controls.Add(this.numDonGia);
            this.grpFields.Controls.Add(this.lblThanhTien);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 252);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Phiếu sử dụng (*):";
            this.cboPhieuSD.Location = new Point(170, 32);
            this.cboPhieuSD.Name = "cboPhieuSD";
            this.cboPhieuSD.Size = new Size(290, 25);
            this.cboPhieuSD.TabIndex = 0;
            this.cboPhieuSD.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhieuSD.FormattingEnabled = true;
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 76);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Dịch vụ (*):";
            this.cboDichVu.Location = new Point(170, 72);
            this.cboDichVu.Name = "cboDichVu";
            this.cboDichVu.Size = new Size(290, 25);
            this.cboDichVu.TabIndex = 1;
            this.cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDichVu.FormattingEnabled = true;
            this.cboDichVu.SelectedIndexChanged += this.cboDichVu_SelectedIndexChanged;
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 116);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Số lượng (*):";
            this.numSL.Location = new Point(170, 112);
            this.numSL.Name = "numSL";
            this.numSL.Size = new Size(290, 25);
            this.numSL.TabIndex = 2;
            this.numSL.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSL.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.numSL.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSL.ValueChanged += this.Recalc_ValueChanged;
            this.lblField4.AutoSize = true;
            this.lblField4.Location = new Point(20, 156);
            this.lblField4.Name = "lblField4";
            this.lblField4.Text = "Đơn giá (VNĐ):";
            this.numDonGia.Location = new Point(170, 152);
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new Size(290, 25);
            this.numDonGia.TabIndex = 3;
            this.numDonGia.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.numDonGia.Maximum = new decimal(new int[] { 500000000, 0, 0, 0 });
            this.numDonGia.ThousandsSeparator = true;
            this.numDonGia.ValueChanged += this.Recalc_ValueChanged;
            this.lblThanhTien.BackColor = Color.FromArgb(239, 246, 255);
            this.lblThanhTien.BorderStyle = BorderStyle.FixedSingle;
            this.lblThanhTien.Font = new Font("Segoe UI", 8.75F);
            this.lblThanhTien.ForeColor = Color.FromArgb(14, 82, 79);
            this.lblThanhTien.Location = new Point(20, 192);
            this.lblThanhTien.Name = "lblThanhTien";
            this.lblThanhTien.Padding = new Padding(6);
            this.lblThanhTien.Size = new Size(440, 36);
            this.lblThanhTien.Text = "Thành tiền dịch vụ dự kiến: 0 VNĐ";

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
            // frmCTPhieuSuDungEdit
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
            this.Name = "frmCTPhieuSuDungEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "THÊM CHI TIẾT SỬ DỤNG DV";
            this.Load += this.Form_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFields.ResumeLayout(false);
            this.grpFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
