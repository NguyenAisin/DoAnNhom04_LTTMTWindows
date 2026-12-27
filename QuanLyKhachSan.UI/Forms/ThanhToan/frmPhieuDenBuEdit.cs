using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmPhieuDenBuEdit : Form
    {
        private readonly DatPhongThanhToanService _service = new();
        private readonly PhieuDenBuView? _editItem;

        public frmPhieuDenBuEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaPDB.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmPhieuDenBuEdit(PhieuDenBuView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT PHIẾU ĐỀN BÙ";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            string? inc = _editItem != null ? $"{_editItem.MaPhong}|{_editItem.MaPDP}" : null;
            var cts = await _service.GetCTDatPhongLookupAsync(onlyUnbilled: false, includeCompositeKey: inc);
            UiTheme.BindLookup(cboCTDatPhong, cts, inc);

            if (_editItem != null)
            {
                txtMaPDB.Text = _editItem.MaPDB;
                txtMaPDB.ReadOnly = true;
                dtpNgayLap.Value = _editItem.NgayLap;
                numThanhTien.Value = Math.Max(0m, _editItem.ThanhTien);
            }
            else
            {
                txtMaPDB.Text = await _service.NextMaPDBAsync();
                dtpNgayLap.Value = DateTime.Today;
                numThanhTien.Value = 100000m;
            }
        }

        private void txtMaPDB_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPDB.Text))
            {
                errorProvider1.SetError(txtMaPDB, "Mã phiếu đền bù không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaPDB, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            var opt = UiTheme.GetLookupItem(cboCTDatPhong);
            if (opt == null)
            {
                DialogHelper.Warn("Vui lòng chọn Phòng & Phiếu đặt phòng!");
                return;
            }

            try
            {
                await _service.SavePhieuDenBuAsync(new PhieuDenBu
                {
                    MaPDB = txtMaPDB.Text.Trim(),
                    NgayLap = dtpNgayLap.Value.Date,
                    MaPhong = opt.ExtraCode1,
                    MaPDP = opt.ExtraCode2,
                    ThanhTien = numThanhTien.Value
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
