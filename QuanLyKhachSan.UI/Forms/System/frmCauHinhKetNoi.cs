using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmCauHinhKetNoi : Form
    {
        private readonly ConnectionService _service = new();

        public frmCauHinhKetNoi()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            UiTheme.StyleInfoButton(btnKiemTra);
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        private void frmCauHinhKetNoi_Load(object? sender, EventArgs e)
        {
            var cfg = _service.LoadConfig();
            txtServer.Text = cfg.Server;
            txtDatabase.Text = cfg.Database;
            rbWindowsAuth.Checked = cfg.IntegratedSecurity;
            rbSqlAuth.Checked = !cfg.IntegratedSecurity;
            txtUser.Text = cfg.UserId;
            txtPassword.Text = cfg.Password;
            chkTrustCert.Checked = cfg.TrustServerCertificate;
            UpdateAuthInputs();
        }

        private void AuthMode_CheckedChanged(object? sender, EventArgs e) => UpdateAuthInputs();

        private void UpdateAuthInputs()
        {
            bool sqlAuth = rbSqlAuth.Checked;
            txtUser.Enabled = sqlAuth;
            txtPassword.Enabled = sqlAuth;
        }

        private void txtServer_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServer.Text))
            {
                errorProvider1.SetError(txtServer, "Server Instance không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtServer, "");
        }

        private void txtDatabase_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDatabase.Text))
            {
                errorProvider1.SetError(txtDatabase, "Tên Database không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtDatabase, "");
        }

        private DatabaseConfig BuildCurrentConfig() => new()
        {
            Server = txtServer.Text.Trim(),
            Database = txtDatabase.Text.Trim(),
            IntegratedSecurity = rbWindowsAuth.Checked,
            UserId = txtUser.Text.Trim(),
            Password = txtPassword.Text,
            TrustServerCertificate = chkTrustCert.Checked
        };

        private async void btnKiemTra_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            btnKiemTra.Enabled = false;
            lblStatus.Text = "Đang kiểm tra kết nối bất đồng bộ đến SQL Server qua EF Core...";
            lblStatus.ForeColor = UiTheme.Primary;

            var (ok, msg) = await _service.TestConnectionAsync(BuildCurrentConfig());
            btnKiemTra.Enabled = true;

            lblStatus.Text = msg;
            lblStatus.ForeColor = ok ? UiTheme.Success : UiTheme.Danger;
            if (ok) DialogHelper.Success(msg, "Kết nối thành công");
            else DialogHelper.Warn(msg, "Kết nối thất bại");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            var cfg = BuildCurrentConfig();
            btnLuu.Enabled = false;
            var (ok, msg) = await _service.InitializeAsync(cfg);
            btnLuu.Enabled = true;

            if (!ok)
            {
                lblStatus.Text = msg;
                lblStatus.ForeColor = UiTheme.Danger;
                DialogHelper.Warn($"Chưa thể kết nối với cấu hình này:\n{msg}");
                return;
            }

            _service.SaveConfig(cfg);
            DialogHelper.Success("Đã lưu cấu hình kết nối SQL Server thành công!");
            this.DialogResult = DialogResult.OK;
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
