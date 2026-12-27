using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmPhongEdit : Form
    {
        private readonly PhongKhuVucService _service = new();
        private readonly PhongView? _editItem;

        public frmPhongEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaPhong.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmPhongEdit(PhongView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT THÔNG TIN PHÒNG";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            var khuVucs = await _service.GetKhuVucLookupAsync();
            UiTheme.BindLookup(cboKhuVuc, khuVucs, _editItem?.MaKV);

            if (_editItem != null)
            {
                txtMaPhong.Text = _editItem.MaPhong;
                txtMaPhong.ReadOnly = true;
                txtSoPhong.Text = _editItem.SoPhong;
                numSoNguoiO.Value = Math.Clamp(_editItem.SoNguoiO, 1, 20);
                numDonGia.Value = Math.Max(0m, _editItem.DonGia);
            }
            else
            {
                txtMaPhong.Text = await _service.NextMaPhongAsync();
                numSoNguoiO.Value = 2;
                numDonGia.Value = 650000m;
            }
        }

        private void txtMaPhong_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhong.Text))
            {
                errorProvider1.SetError(txtMaPhong, "Mã phòng không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaPhong, "");
        }

        private void txtSoPhong_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSoPhong.Text))
            {
                errorProvider1.SetError(txtSoPhong, "Số phòng không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtSoPhong, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SavePhongAsync(new Phong
                {
                    MaPhong = txtMaPhong.Text.Trim(),
                    SoPhong = txtSoPhong.Text.Trim(),
                    SoNguoiO = (int)numSoNguoiO.Value,
                    DonGia = numDonGia.Value,
                    MaKV = UiTheme.GetLookupValue(cboKhuVuc)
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
