namespace QuanLyKhachSan.UI.Forms
{
    partial class frmCauHinhKetNoi
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSub = null!;
        private GroupBox grpConfig = null!;
        private Label lblServer = null!;
        private TextBox txtServer = null!;
        private Label lblDatabase = null!;
        private TextBox txtDatabase = null!;
        private RadioButton rbWindowsAuth = null!;
        private RadioButton rbSqlAuth = null!;
        private Label lblUser = null!;
        private TextBox txtUser = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkTrustCert = null!;
        private Label lblStatus = null!;
        private Button btnKiemTra = null!;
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
            this.lblSub = new Label();
            this.grpConfig = new GroupBox();
            this.lblServer = new Label();
            this.txtServer = new TextBox();
            this.lblDatabase = new Label();
            this.txtDatabase = new TextBox();
            this.rbWindowsAuth = new RadioButton();
            this.rbSqlAuth = new RadioButton();
            this.lblUser = new Label();
            this.txtUser = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.chkTrustCert = new CheckBox();
            this.lblStatus = new Label();
            this.btnKiemTra = new Button();
            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.grpConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = Color.FromArgb(23, 58, 68);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(540, 72);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(330, 25);
            this.lblTitle.Text = "Kết nối SQL Server";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new Font("Segoe UI", 9F);
            this.lblSub.ForeColor = Color.FromArgb(203, 213, 225);
            this.lblSub.Location = new Point(20, 42);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new Size(380, 15);
            this.lblSub.Text = "Chọn máy chủ và cơ sở dữ liệu khách sạn.";
            // 
            // grpConfig
            // 
            this.grpConfig.BackColor = Color.White;
            this.grpConfig.Controls.Add(this.lblServer);
            this.grpConfig.Controls.Add(this.txtServer);
            this.grpConfig.Controls.Add(this.lblDatabase);
            this.grpConfig.Controls.Add(this.txtDatabase);
            this.grpConfig.Controls.Add(this.rbWindowsAuth);
            this.grpConfig.Controls.Add(this.rbSqlAuth);
            this.grpConfig.Controls.Add(this.lblUser);
            this.grpConfig.Controls.Add(this.txtUser);
            this.grpConfig.Controls.Add(this.lblPassword);
            this.grpConfig.Controls.Add(this.txtPassword);
            this.grpConfig.Controls.Add(this.chkTrustCert);
            this.grpConfig.Font = new Font("Segoe UI", 9.5F);
            this.grpConfig.Location = new Point(20, 86);
            this.grpConfig.Name = "grpConfig";
            this.grpConfig.Size = new Size(500, 260);
            this.grpConfig.TabIndex = 1;
            this.grpConfig.TabStop = false;
            this.grpConfig.Text = "Thông số máy chủ SQL Server";
            // 
            // lblServer
            // 
            this.lblServer.AutoSize = true;
            this.lblServer.Location = new Point(20, 34);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new Size(125, 17);
            this.lblServer.Text = "Server / Instance (*):";
            // 
            // txtServer
            // 
            this.txtServer.Location = new Point(165, 30);
            this.txtServer.Name = "txtServer";
            this.txtServer.PlaceholderText = "VD: localhost hoặc .\\SQLEXPRESS";
            this.txtServer.Size = new Size(305, 24);
            this.txtServer.TabIndex = 0;
            this.txtServer.Validating += this.txtServer_Validating;
            // 
            // lblDatabase
            // 
            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new Point(20, 72);
            this.lblDatabase.Name = "lblDatabase";
            this.lblDatabase.Size = new Size(118, 17);
            this.lblDatabase.Text = "Cơ sở dữ liệu (*):";
            // 
            // txtDatabase
            // 
            this.txtDatabase.Location = new Point(165, 68);
            this.txtDatabase.Name = "txtDatabase";
            this.txtDatabase.Size = new Size(305, 24);
            this.txtDatabase.TabIndex = 1;
            this.txtDatabase.Validating += this.txtDatabase_Validating;
            // 
            // rbWindowsAuth
            // 
            this.rbWindowsAuth.AutoSize = true;
            this.rbWindowsAuth.Checked = true;
            this.rbWindowsAuth.Location = new Point(165, 104);
            this.rbWindowsAuth.Name = "rbWindowsAuth";
            this.rbWindowsAuth.Size = new Size(176, 21);
            this.rbWindowsAuth.TabIndex = 2;
            this.rbWindowsAuth.TabStop = true;
            this.rbWindowsAuth.Text = "Windows Authentication";
            this.rbWindowsAuth.CheckedChanged += this.AuthMode_CheckedChanged;
            // 
            // rbSqlAuth
            // 
            this.rbSqlAuth.AutoSize = true;
            this.rbSqlAuth.Location = new Point(345, 104);
            this.rbSqlAuth.Name = "rbSqlAuth";
            this.rbSqlAuth.Size = new Size(140, 21);
            this.rbSqlAuth.TabIndex = 3;
            this.rbSqlAuth.Text = "SQL Server Login";
            this.rbSqlAuth.CheckedChanged += this.AuthMode_CheckedChanged;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new Point(20, 142);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new Size(105, 17);
            this.lblUser.Text = "Tài khoản:";
            // 
            // txtUser
            // 
            this.txtUser.Enabled = false;
            this.txtUser.Location = new Point(165, 138);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new Size(305, 24);
            this.txtUser.TabIndex = 4;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new Point(20, 180);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(118, 17);
            this.lblPassword.Text = "Mật khẩu SQL:";
            // 
            // txtPassword
            // 
            this.txtPassword.Enabled = false;
            this.txtPassword.Location = new Point(165, 176);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new Size(305, 24);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // chkTrustCert
            // 
            this.chkTrustCert.AutoSize = true;
            this.chkTrustCert.Checked = true;
            this.chkTrustCert.CheckState = CheckState.Checked;
            this.chkTrustCert.Location = new Point(165, 216);
            this.chkTrustCert.Name = "chkTrustCert";
            this.chkTrustCert.Size = new Size(275, 21);
            this.chkTrustCert.TabIndex = 6;
            this.chkTrustCert.Text = "Tin cậy chứng chỉ SSL (TrustServerCertificate)";
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            this.lblStatus.Location = new Point(20, 356);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(500, 36);
            this.lblStatus.Text = "Khi lưu, ứng dụng sẽ tạo hoặc cập nhật cơ sở dữ liệu.";
            // 
            // btnKiemTra
            // 
            this.btnKiemTra.Location = new Point(20, 402);
            this.btnKiemTra.Name = "btnKiemTra";
            this.btnKiemTra.Size = new Size(155, 36);
            this.btnKiemTra.TabIndex = 7;
            this.btnKiemTra.Text = "Kiểm tra kết nối";
            this.btnKiemTra.Click += this.btnKiemTra_Click;
            // 
            // btnLuu
            // 
            this.btnLuu.Location = new Point(240, 402);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(145, 36);
            this.btnLuu.TabIndex = 8;
            this.btnLuu.Text = "Lưu cấu hình";
            this.btnLuu.Click += this.btnLuu_Click;
            // 
            // btnHuy
            // 
            this.btnHuy.CausesValidation = false;
            this.btnHuy.Location = new Point(395, 402);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(125, 36);
            this.btnHuy.TabIndex = 9;
            this.btnHuy.Text = "Đóng";
            this.btnHuy.Click += this.btnHuy_Click;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmCauHinhKetNoi
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.ClientSize = new Size(540, 455);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnKiemTra);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grpConfig);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCauHinhKetNoi";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cấu hình kết nối SQL Server";
            this.Load += this.frmCauHinhKetNoi_Load;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpConfig.ResumeLayout(false);
            this.grpConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
