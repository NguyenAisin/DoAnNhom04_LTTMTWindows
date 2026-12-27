using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmKhuVucEdit : Form
    {
        private readonly PhongKhuVucService _service = new();
        private readonly KhuVucView? _editItem;

        public frmKhuVucEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaKV.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmKhuVucEdit(KhuVucView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT KHU VỰC";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            if (_editItem != null)
            {
                txtMaKV.Text = _editItem.MaKV;
                txtMaKV.ReadOnly = true;
                txtTenKV.Text = _editItem.TenKV;
            }
            else
            {
                txtMaKV.Text = await _service.NextMaKVAsync();
            }
        }

        private void txtMaKV_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKV.Text))
            {
                errorProvider1.SetError(txtMaKV, "Mã khu vực không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaKV, "");
        }

        private void txtTenKV_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKV.Text))
            {
                errorProvider1.SetError(txtTenKV, "Tên khu vực không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtTenKV, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveKhuVucAsync(new KhuVuc
                {
                    MaKV = txtMaKV.Text.Trim(),
                    TenKV = txtTenKV.Text.Trim()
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
