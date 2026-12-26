namespace QuanLyKhachSan.UI.Forms
{
    partial class frmDangNhap
    {
        private System.ComponentModel.IContainer components = null!;
        private Panel pnlBrand = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSub = null!;
        private Label lblDemoInfo = null!;
        private Panel pnlLogin = null!;
        private Label lblLoginHeader = null!;
        private Label lblLoginHint = null!;
        private Label lblMaNV = null!;
        private TextBox txtMaNV = null!;
        private Label lblMatKhau = null!;
        private TextBox txtMatKhau = null!;
        private CheckBox chkShowPass = null!;
        private Button btnDangNhap = null!;
        private Button btnCauHinhSQL = null!;
        private Button btnThoat = null!;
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
            this.pnlBrand = new Panel();
            this.lblBrandTitle = new Label();
            this.lblBrandSub = new Label();
            this.lblDemoInfo = new Label();
            this.pnlLogin = new Panel();
            this.lblLoginHeader = new Label();
            this.lblLoginHint = new Label();
            this.lblMaNV = new Label();
            this.txtMaNV = new TextBox();
            this.lblMatKhau = new Label();
            this.txtMatKhau = new TextBox();
            this.chkShowPass = new CheckBox();
            this.btnDangNhap = new Button();
            this.btnCauHinhSQL = new Button();
            this.btnThoat = new Button();
            this.errorProvider1 = new ErrorProvider(this.components);
            this.pnlBrand.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = Color.FromArgb(23, 43, 58);
            this.pnlBrand.Controls.Add(this.lblDemoInfo);
            this.pnlBrand.Controls.Add(this.lblBrandSub);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Dock = DockStyle.Left;
            this.pnlBrand.Location = new Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new Size(300, 415);
            this.pnlBrand.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Font = new Font("Segoe UI Semibold", 19F, FontStyle.Bold);
            this.lblBrandTitle.ForeColor = Color.White;
            this.lblBrandTitle.Location = new Point(24, 48);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new Size(252, 54);
            this.lblBrandTitle.Text = "Quản lý khách sạn";
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new Font("Segoe UI", 9.5F);
            this.lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
            this.lblBrandSub.Location = new Point(24, 104);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new Size(252, 30);
            this.lblBrandSub.Text = "H Ệ   T H Ố N G   L Ễ   T Â N";
            // 
            // lblDemoInfo
            // 
            this.lblDemoInfo.BackColor = Color.FromArgb(30, 41, 59);
            this.lblDemoInfo.Font = new Font("Segoe UI", 9F);
            this.lblDemoInfo.ForeColor = Color.FromArgb(226, 232, 240);
            this.lblDemoInfo.Location = new Point(24, 285);
            this.lblDemoInfo.Name = "lblDemoInfo";
            this.lblDemoInfo.Padding = new Padding(10);
            this.lblDemoInfo.Size = new Size(252, 95);
            this.lblDemoInfo.Text = "";
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = Color.White;
            this.pnlLogin.Controls.Add(this.btnThoat);
            this.pnlLogin.Controls.Add(this.btnCauHinhSQL);
            this.pnlLogin.Controls.Add(this.btnDangNhap);
            this.pnlLogin.Controls.Add(this.chkShowPass);
            this.pnlLogin.Controls.Add(this.txtMatKhau);
            this.pnlLogin.Controls.Add(this.lblMatKhau);
            this.pnlLogin.Controls.Add(this.txtMaNV);
            this.pnlLogin.Controls.Add(this.lblMaNV);
            this.pnlLogin.Controls.Add(this.lblLoginHint);
            this.pnlLogin.Controls.Add(this.lblLoginHeader);
            this.pnlLogin.Dock = DockStyle.Fill;
            this.pnlLogin.Location = new Point(300, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new Size(420, 415);
            this.pnlLogin.TabIndex = 1;
            // 
            // lblLoginHeader
            // 
            this.lblLoginHeader.AutoSize = true;
            this.lblLoginHeader.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            this.lblLoginHeader.ForeColor = Color.FromArgb(15, 23, 42);
            this.lblLoginHeader.Location = new Point(42, 42);
            this.lblLoginHeader.Name = "lblLoginHeader";
            this.lblLoginHeader.Size = new Size(235, 30);
            this.lblLoginHeader.Text = "Đăng nhập";
            // 
            // lblLoginHint
            // 
            this.lblLoginHint.AutoSize = true;
            this.lblLoginHint.Font = new Font("Segoe UI", 9.25F);
            this.lblLoginHint.ForeColor = Color.FromArgb(76, 96, 113);
            this.lblLoginHint.Location = new Point(42, 76);
            this.lblLoginHint.Name = "lblLoginHint";
            this.lblLoginHint.Size = new Size(315, 17);
            this.lblLoginHint.Text = "Dùng mã nhân viên và số điện thoại đã đăng ký.";
            // 
            // lblMaNV
            // 
            this.lblMaNV.AutoSize = true;
            this.lblMaNV.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.lblMaNV.Location = new Point(42, 118);
            this.lblMaNV.Name = "lblMaNV";
            this.lblMaNV.Size = new Size(105, 17);
            this.lblMaNV.Text = "Mã nhân viên";
            // 
            // txtMaNV
            // 
            this.txtMaNV.Font = new Font("Segoe UI", 10.5F);
            this.txtMaNV.Location = new Point(42, 141);
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.PlaceholderText = "Nhập mã nhân viên (VD: NV01)";
            this.txtMaNV.Size = new Size(325, 26);
            this.txtMaNV.TabIndex = 0;
            this.txtMaNV.Text = "";
            this.txtMaNV.Validating += this.txtMaNV_Validating;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            this.lblMatKhau.Location = new Point(42, 186);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new Size(185, 17);
            this.lblMatKhau.Text = "Mật khẩu";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Font = new Font("Segoe UI", 10.5F);
            this.txtMatKhau.Location = new Point(42, 209);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.PlaceholderText = "Nhập mật khẩu";
            this.txtMatKhau.Size = new Size(325, 26);
            this.txtMatKhau.TabIndex = 1;
            this.txtMatKhau.Text = "";
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.Validating += this.txtMatKhau_Validating;
            // 
            // chkShowPass
            // 
            this.chkShowPass.AutoSize = true;
            this.chkShowPass.Font = new Font("Segoe UI", 9F);
            this.chkShowPass.Location = new Point(42, 245);
            this.chkShowPass.Name = "chkShowPass";
            this.chkShowPass.Size = new Size(118, 19);
            this.chkShowPass.TabIndex = 2;
            this.chkShowPass.Text = "Hiển thị mật khẩu";
            this.chkShowPass.CheckedChanged += this.chkShowPass_CheckedChanged;
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.Location = new Point(42, 282);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new Size(325, 40);
            this.btnDangNhap.TabIndex = 3;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.Click += this.btnDangNhap_Click;
            // 
            // btnCauHinhSQL
            // 
            this.btnCauHinhSQL.CausesValidation = false;
            this.btnCauHinhSQL.Location = new Point(42, 336);
            this.btnCauHinhSQL.Name = "btnCauHinhSQL";
            this.btnCauHinhSQL.Size = new Size(190, 34);
            this.btnCauHinhSQL.TabIndex = 4;
            this.btnCauHinhSQL.Text = "Cấu hình SQL Server";
            this.btnCauHinhSQL.Click += this.btnCauHinhSQL_Click;
            // 
            // btnThoat
            // 
            this.btnThoat.CausesValidation = false;
            this.btnThoat.Location = new Point(242, 336);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new Size(125, 34);
            this.btnThoat.TabIndex = 5;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Click += this.btnThoat_Click;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmDangNhap
            // 
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(720, 415);
            this.Controls.Add(this.pnlLogin);
            this.Controls.Add(this.pnlBrand);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDangNhap";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập — Quản lý Khách sạn";
            this.pnlBrand.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
