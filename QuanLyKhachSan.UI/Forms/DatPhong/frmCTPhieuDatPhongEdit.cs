using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmCTPhieuDatPhongEdit : Form
    {
        private readonly DatPhongThanhToanService _service = new();
        private readonly PhongKhuVucService _phongService = new();
        private readonly DichVuSuDungService _dvService = new();
        private readonly CTPhieuDatPhongView? _editItem;

        public frmCTPhieuDatPhongEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmCTPhieuDatPhongEdit(CTPhieuDatPhongView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT CHI TIẾT ĐẶT PHÒNG";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            UiTheme.BindLookup(cboPhieuDP, await _service.GetPhieuDatPhongLookupAsync(), _editItem?.MaPDP);
            UiTheme.BindLookup(cboKhachHang, await _service.GetKhachHangLookupAsync(), _editItem?.MaKH);
            UiTheme.BindLookup(cboPhieuSD, await _dvService.GetPhieuSuDungLookupAsync(), _editItem?.MaPhieuSD);

            await ReloadPhongListAsync();

            if (_editItem != null)
            {
                chkAutoPSD.Checked = false;
                chkAutoPSD.Enabled = false;
                cboPhieuSD.Enabled = true;
            }
            else
            {
                chkAutoPSD.Checked = true;
                cboPhieuSD.Enabled = false;
                var pdp = UiTheme.GetLookupItem(cboPhieuDP);
                if (pdp != null) dtpNgayLapPSD.Value = pdp.ExtraDate1;
            }
        }

        private async void cboPhieuDP_SelectedIndexChanged(object? sender, EventArgs e)
        {
            await ReloadPhongListAsync();
        }

        private async Task ReloadPhongListAsync()
        {
            var pdp = UiTheme.GetLookupItem(cboPhieuDP);
            if (pdp == null) return;
            dtpNgayLapPSD.Value = pdp.ExtraDate1;
            lblBookingInfo.Text = $"Phiếu {pdp.Value}: Nhận {pdp.ExtraDate1:dd/MM/yyyy} -> Trả {pdp.ExtraDate2:dd/MM/yyyy} | Cọc: {pdp.ExtraDeposit:N0} VNĐ";
            var phongs = await _phongService.GetAvailablePhongLookupAsync(pdp.ExtraDate1, pdp.ExtraDate2, _editItem?.MaPhong);
            UiTheme.BindLookup(cboPhong, phongs, _editItem?.MaPhong);
        }

        private void chkAutoPSD_CheckedChanged(object? sender, EventArgs e)
        {
            cboPhieuSD.Enabled = !chkAutoPSD.Checked;
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveCTPhieuDatPhongAsync(
                    new CTPhieuDatPhong
                    {
                        MaPDP = UiTheme.GetLookupValue(cboPhieuDP),
                        MaPhong = UiTheme.GetLookupValue(cboPhong),
                        MaKH = UiTheme.GetLookupValue(cboKhachHang),
                        MaPhieuSD = UiTheme.GetLookupValue(cboPhieuSD)
                    },
                    isNew: _editItem == null,
                    autoCreatePSD: _editItem == null && chkAutoPSD.Checked,
                    ngayLapPSD: dtpNgayLapPSD.Value.Date,
                    oldPhong: _editItem?.MaPhong,
                    oldPDP: _editItem?.MaPDP);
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
