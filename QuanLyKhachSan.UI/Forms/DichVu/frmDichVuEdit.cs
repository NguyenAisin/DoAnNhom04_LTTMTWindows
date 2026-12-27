using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmDichVuEdit : Form
    {
        private readonly DichVuSuDungService _service = new();
        private readonly DichVuView? _editItem;

        public frmDichVuEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaDV.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmDichVuEdit(DichVuView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT DỊCH VỤ";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            if (_editItem != null)
            {
                txtMaDV.Text = _editItem.MaDV;
                txtMaDV.ReadOnly = true;
                txtTenDV.Text = _editItem.TenDV;
                cboDVT.Text = _editItem.DVT;
                numDonGia.Value = Math.Max(0m, _editItem.DonGia);
            }
            else
            {
                txtMaDV.Text = await _service.NextMaDVAsync();
                cboDVT.SelectedIndex = 0;
                numDonGia.Value = 50000m;
            }
        }

        private void txtMaDV_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDV.Text))
            {
                errorProvider1.SetError(txtMaDV, "Mã dịch vụ không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaDV, "");
        }

        private void txtTenDV_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDV.Text))
            {
                errorProvider1.SetError(txtTenDV, "Tên dịch vụ không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtTenDV, "");
        }

        private void cboDVT_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboDVT.Text))
            {
                errorProvider1.SetError(cboDVT, "Đơn vị tính không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(cboDVT, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveDichVuAsync(new DichVu
                {
                    MaDV = txtMaDV.Text.Trim(),
                    TenDV = txtTenDV.Text.Trim(),
                    DVT = cboDVT.Text.Trim(),
                    DonGia = numDonGia.Value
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
