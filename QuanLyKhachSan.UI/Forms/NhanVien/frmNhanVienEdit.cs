using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmNhanVienEdit : Form
    {
        private readonly DatPhongThanhToanService _service = new();
        private readonly NhanVienView? _editItem;

        public frmNhanVienEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaNV.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmNhanVienEdit(NhanVienView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT NHÂN VIÊN";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            if (_editItem != null)
            {
                txtMaNV.Text = _editItem.MaNV;
                txtMaNV.ReadOnly = true;
                txtHoTen.Text = _editItem.HoTen;
                txtSDT.Text = _editItem.SDT;
            }
            else
            {
                txtMaNV.Text = await _service.NextMaNVAsync();
            }
        }

        private void txtMaNV_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                errorProvider1.SetError(txtMaNV, "Mã nhân viên không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaNV, "");
        }

        private void txtHoTen_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                errorProvider1.SetError(txtHoTen, "Họ tên nhân viên không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtHoTen, "");
        }

        private void txtSDT_Validating(object? sender, CancelEventArgs e)
        {
            if (!DatPhongThanhToanService.IsValidPhone(txtSDT.Text))
            {
                errorProvider1.SetError(txtSDT, "Số điện thoại (mật khẩu) phải gồm từ 9 đến 15 chữ số!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtSDT, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveNhanVienAsync(new NhanVien
                {
                    MaNV = txtMaNV.Text.Trim(),
                    HoTen = txtHoTen.Text.Trim(),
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
