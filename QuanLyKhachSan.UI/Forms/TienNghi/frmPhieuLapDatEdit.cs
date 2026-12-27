using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmPhieuLapDatEdit : Form
    {
        private readonly TienNghiLapDatService _service = new();
        private readonly PhongKhuVucService _phongService = new();
        private readonly PhieuLapDatView? _editItem;

        public frmPhieuLapDatEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaPLD.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmPhieuLapDatEdit(PhieuLapDatView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT PHIẾU LẮP ĐẶT";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            var phongs = await _phongService.GetPhongLookupAsync();
            UiTheme.BindLookup(cboPhong, phongs, _editItem?.MaPhong);

            if (_editItem != null)
            {
                txtMaPLD.Text = _editItem.MaPLD;
                txtMaPLD.ReadOnly = true;
                dtpNgayLD.Value = _editItem.NgayLD;
                cboTrangThai.Text = _editItem.TrangThai;
            }
            else
            {
                txtMaPLD.Text = await _service.NextMaPLDAsync();
                dtpNgayLD.Value = DateTime.Today;
                cboTrangThai.SelectedIndex = 0;
            }
        }

        private void txtMaPLD_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPLD.Text))
            {
                errorProvider1.SetError(txtMaPLD, "Mã phiếu lắp đặt không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaPLD, "");
        }

        private void cboTrangThai_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboTrangThai.Text))
            {
                errorProvider1.SetError(cboTrangThai, "Trạng thái không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(cboTrangThai, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SavePhieuLapDatAsync(new PhieuLapDat
                {
                    MaPLD = txtMaPLD.Text.Trim(),
                    NgayLD = dtpNgayLD.Value.Date,
                    MaPhong = UiTheme.GetLookupValue(cboPhong),
                    TrangThai = cboTrangThai.Text.Trim()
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
