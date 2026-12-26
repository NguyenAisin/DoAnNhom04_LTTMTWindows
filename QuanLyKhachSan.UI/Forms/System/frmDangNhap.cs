using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmDangNhap : Form
    {
        private readonly AuthService _authService = new();

        public frmDangNhap()
        {
            InitializeComponent();
            lblDemoInfo.Visible = false;
            lblBrandTitle.BackColor = lblBrandSub.BackColor = Color.Transparent;
            pnlBrand.Paint += DrawHotel;
            UiTheme.StylePrimaryButton(btnDangNhap);
            UiTheme.StyleInfoButton(btnCauHinhSQL);
            UiTheme.StyleSecondaryButton(btnThoat);
        }

        private void chkShowPass_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private void txtMaNV_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                errorProvider1.SetError(txtMaNV, "Vui lòng nhập Mã nhân viên!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaNV, "");
        }

        private void txtMatKhau_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                errorProvider1.SetError(txtMatKhau, "Vui lòng nhập Mật khẩu (Số điện thoại)!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMatKhau, "");
        }

        private async void btnDangNhap_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            try
            {
                btnDangNhap.Enabled = false;
                btnDangNhap.Text = "Đang xác thực...";
                await _authService.LoginAsync(txtMaNV.Text, txtMatKhau.Text);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Đăng nhập không thành công");
            }
            finally
            {
                btnDangNhap.Enabled = true;
                btnDangNhap.Text = "Đăng nhập";
            }
        }

        private void btnCauHinhSQL_Click(object? sender, EventArgs e)
        {
            using var frm = new frmCauHinhKetNoi();
            frm.ShowDialog(this);
        }

        private void btnThoat_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void DrawHotel(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.ScaleTransform(pnlBrand.Width / 300f, pnlBrand.Height / 415f);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var sky = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,300,415),
                UiTheme.SidebarBg, Color.FromArgb(33, 108, 112), 90f);
            g.FillRectangle(sky, 0,0,300,415);
            using var light = new SolidBrush(Color.FromArgb(248, 210, 149));
            using var stone = new SolidBrush(Color.FromArgb(20, 50, 63));
            using var ink = new SolidBrush(UiTheme.SidebarBg);
            using var line = new Pen(Color.FromArgb(123, 182, 179), 1);
            g.FillEllipse(light, 188, 167, 70, 70);
            for (int i = 0; i < 4; i++)
            {
                int x = i * 86 - 20, y = 278 - (i % 3) * 32;
                g.FillRectangle(stone, x, y, 86, 415-y);
                g.DrawRectangle(line, x, y, 86, 415-y);
                for (int j=0; j<3; j++)
                    for (int k=0; k<4; k++)
                    {
                        int a=x+10+j*24, h=y+16+k*44;
                        var fill = (i+j+k)%3 == 0 ? light : ink;
                        g.FillEllipse(fill,a,h,16,16);
                        g.FillRectangle(fill,a,h+8,16,22);
                        g.DrawLine(line,a-1,h+30,a+17,h+30);
                    }
            }
        }
    }
}
