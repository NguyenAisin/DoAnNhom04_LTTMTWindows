using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmLoaiTNEdit : Form
    {
        private readonly TienNghiLapDatService _service = new();
        private readonly LoaiTNView? _editItem;

        public frmLoaiTNEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaLoai.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmLoaiTNEdit(LoaiTNView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT LOẠI TIỆN NGHI";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            if (_editItem != null)
            {
                txtMaLoai.Text = _editItem.MaLoai;
                txtMaLoai.ReadOnly = true;
                txtTenLoai.Text = _editItem.TenLoai;
            }
            else
            {
                txtMaLoai.Text = await _service.NextMaLoaiAsync();
            }
        }

        private void txtMaLoai_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
            {
                errorProvider1.SetError(txtMaLoai, "Mã loại không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaLoai, "");
        }

        private void txtTenLoai_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                errorProvider1.SetError(txtTenLoai, "Tên loại tiện nghi không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtTenLoai, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveLoaiTNAsync(new LoaiTN
                {
                    MaLoai = txtMaLoai.Text.Trim(),
                    TenLoai = txtTenLoai.Text.Trim()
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
