using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmKhachHangEdit : Form
    {
        private readonly DatPhongThanhToanService _service = new();
        private readonly KhachHangView? _editItem;

        public string MaDaLuu() => txtMaKH.Text.Trim();

        public frmKhachHangEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaKH.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmKhachHangEdit(KhachHangView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT KHÁCH HÀNG";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            if (_editItem != null)
            {
                txtMaKH.Text = _editItem.MaKH;
                txtMaKH.ReadOnly = true;
                txtTenKH.Text = _editItem.TenKH;
                txtSDT.Text = _editItem.SDT;
            }
            else
            {
                txtMaKH.Text = await _service.NextMaKHAsync();
            }
        }

        private void txtMaKH_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                errorProvider1.SetError(txtMaKH, "Mã khách hàng không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaKH, "");
        }

        private void txtTenKH_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                errorProvider1.SetError(txtTenKH, "Họ tên khách hàng không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtTenKH, "");
        }

        private void txtSDT_Validating(object? sender, CancelEventArgs e)
        {
            if (!DatPhongThanhToanService.IsValidPhone(txtSDT.Text))
            {
                errorProvider1.SetError(txtSDT, "Số điện thoại phải gồm từ 9 đến 15 chữ số!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtSDT, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveKhachHangAsync(new KhachHang
                {
                    MaKH = txtMaKH.Text.Trim(),
                    TenKH = txtTenKH.Text.Trim(),
                    SDT = txtSDT.Text.Trim()
                }, _editItem == null);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex);
            }
        }

        private void btnHuy_Click(object? sender, EventArgs e) => this.DialogResult = DialogResult.Cancel;
    }
}
