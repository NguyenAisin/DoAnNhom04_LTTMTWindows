using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmTienNghiEdit : Form
    {
        private readonly TienNghiLapDatService _service = new();
        private readonly TienNghiView? _editItem;

        public frmTienNghiEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaTN.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmTienNghiEdit(TienNghiView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT TIỆN NGHI PHÒNG";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            var loais = await _service.GetLoaiLookupAsync();
            UiTheme.BindLookup(cboLoaiTN, loais, _editItem?.MaLoai);

            if (_editItem != null)
            {
                txtMaTN.Text = _editItem.MaTN;
                txtMaTN.ReadOnly = true;
                txtTenTN.Text = _editItem.TenTN;
                numSTT.Value = Math.Max(0, _editItem.STT);
            }
            else
            {
                txtMaTN.Text = await _service.NextMaTNAsync();
                numSTT.Value = 1;
            }
        }

        private void txtMaTN_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaTN.Text))
            {
                errorProvider1.SetError(txtMaTN, "Mã tiện nghi không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaTN, "");
        }

        private void txtTenTN_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenTN.Text))
            {
                errorProvider1.SetError(txtTenTN, "Tên tiện nghi không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtTenTN, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveTienNghiAsync(new TienNghi
                {
                    MaTN = txtMaTN.Text.Trim(),
                    TenTN = txtTenTN.Text.Trim(),
                    STT = (int)numSTT.Value,
                    MaLoai = UiTheme.GetLookupValue(cboLoaiTN)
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
