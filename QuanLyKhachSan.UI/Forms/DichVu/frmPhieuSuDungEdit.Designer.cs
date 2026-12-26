namespace QuanLyKhachSan.UI.Forms
{
    partial class frmPhieuSuDungEdit
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private GroupBox grpFields = null!;
        private Label lblField1 = null!;
        private TextBox txtMaPhieuSD = null!;
        private Label lblField2 = null!;
        private DateTimePicker dtpNgayLap = null!;
        private Label lblField3 = null!;
        private NumericUpDown numSL = null!;
        private Label lblInfo = null!;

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
            this.txtMaPhieuSD = new TextBox();
            this.lblField2 = new Label();
            this.dtpNgayLap = new DateTimePicker();
            this.lblField3 = new Label();
            this.numSL = new NumericUpDown();
            this.lblInfo = new Label();

            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).BeginInit();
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
            this.lblTitle.Text = "LẬP PHIẾU SỬ DỤNG DỊCH VỤ";
            // 
            // grpFields
            // 
            this.grpFields.BackColor = Color.White;
            this.grpFields.Controls.Add(this.lblField1);
            this.grpFields.Controls.Add(this.txtMaPhieuSD);
            this.grpFields.Controls.Add(this.lblField2);
            this.grpFields.Controls.Add(this.dtpNgayLap);
            this.grpFields.Controls.Add(this.lblField3);
            this.grpFields.Controls.Add(this.numSL);
            this.grpFields.Controls.Add(this.lblInfo);
            this.grpFields.Font = new Font("Segoe UI", 9.5F);
            this.grpFields.Location = new Point(18, 74);
            this.grpFields.Name = "grpFields";
            this.grpFields.Size = new Size(482, 218);
            this.grpFields.TabStop = false;
            this.grpFields.Text = "Thông tin chi tiết";
            this.lblField1.AutoSize = true;
            this.lblField1.Location = new Point(20, 36);
            this.lblField1.Name = "lblField1";
            this.lblField1.Text = "Mã phiếu SD (*):";
            this.txtMaPhieuSD.Location = new Point(170, 32);
            this.txtMaPhieuSD.Name = "txtMaPhieuSD";
            this.txtMaPhieuSD.Size = new Size(290, 25);
            this.txtMaPhieuSD.TabIndex = 0;
            this.txtMaPhieuSD.Validating += this.txtMaPhieuSD_Validating;
            this.lblField2.AutoSize = true;
            this.lblField2.Location = new Point(20, 76);
            this.lblField2.Name = "lblField2";
            this.lblField2.Text = "Ngày lập (*):";
            this.dtpNgayLap.Location = new Point(170, 72);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new Size(290, 25);
            this.dtpNgayLap.TabIndex = 1;
            this.dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayLap.Format = DateTimePickerFormat.Custom;
            this.lblField3.AutoSize = true;
            this.lblField3.Location = new Point(20, 116);
            this.lblField3.Name = "lblField3";
            this.lblField3.Text = "Tổng số lượng DV:";
            this.numSL.Location = new Point(170, 112);
            this.numSL.Name = "numSL";
            this.numSL.Size = new Size(290, 25);
            this.numSL.TabIndex = 2;
            this.numSL.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.numSL.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numSL.Value = new decimal(new int[] { 0, 0, 0, 0 });
            this.lblInfo.BackColor = Color.FromArgb(239, 246, 255);
            this.lblInfo.BorderStyle = BorderStyle.FixedSingle;
            this.lblInfo.Font = new Font("Segoe UI", 8.75F);
            this.lblInfo.ForeColor = Color.FromArgb(14, 82, 79);
            this.lblInfo.Location = new Point(20, 152);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Padding = new Padding(6);
            this.lblInfo.Size = new Size(440, 42);
            this.lblInfo.Text = "Ghi chú: Tổng số lượng (SL) sẽ tự động đồng bộ qua Transaction khi thêm/sửa Chi tiết sử dụng dịch vụ.";

            // 
            // btnLuu
            // 
            this.btnLuu.Location = new Point(240, 306);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(135, 36);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += this.btnLuu_Click;
            // 
            // btnHuy
            // 
            this.btnHuy.CausesValidation = false;
            this.btnHuy.Location = new Point(385, 306);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(115, 36);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += this.btnHuy_Click;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmPhieuSuDungEdit
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(520, 358);

            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.grpFields);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPhieuSuDungEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "LẬP PHIẾU SỬ DỤNG DỊCH VỤ";
            this.Load += this.Form_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpFields.ResumeLayout(false);
            this.grpFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
