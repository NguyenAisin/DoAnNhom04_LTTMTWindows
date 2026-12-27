using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmHoaDonEdit : Form
    {
        private readonly DatPhongThanhToanService _service = new();
        private readonly HoaDonView? _editItem;
        private bool _isLoading = true;

        private readonly string? _room;
        private int _request;
        public frmHoaDonEdit(string room) : this() => _room = room;

        public frmHoaDonEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaHD.ReadOnly = true;
            numDonGia.Enabled = numThanhTien.Enabled = btnLuu.Enabled = false;
            btnLuu.Text = "Thanh toán";
            FormClosed += (_, _) => picQr.Image?.Dispose();
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
            UiTheme.StyleInfoButton(btnLuuQr);
        }

        public frmHoaDonEdit(HoaDonView item) : this()
        {
            _editItem = item;
            btnLuu.Text = "Lưu hóa đơn";
            lblTitle.Text = "CẬP NHẬT HÓA ĐƠN & MÃ QR";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            _isLoading = true;
            string? inc = _editItem != null ? $"{_editItem.MaPhong}|{_editItem.MaPDP}" : null;
            var cts = await _service.GetCTDatPhongLookupAsync(onlyUnbilled: true, includeCompositeKey: inc);
            UiTheme.BindLookup(cboCTDatPhong, cts, inc ?? _room);
            if (_room != null && UiTheme.GetLookupValue(cboCTDatPhong) != _room)
            {
                DialogHelper.Warn("Phòng đã trả hoặc chưa nhận. Vui lòng tải lại sơ đồ.");
                Close();
                return;
            }
            cboCTDatPhong.Enabled = _room == null && _editItem == null;

            string defaultNV = _editItem?.MaNV ?? (AppSession.IsLoggedIn ? AppSession.MaNV : null) ?? "";
            UiTheme.BindLookup(cboNhanVien, await _service.GetNhanVienLookupAsync(), defaultNV);

            if (_editItem != null)
            {
                txtMaHD.Text = _editItem.MaHD;
                txtMaHD.ReadOnly = true;
                dtpNgayLap.Value = _editItem.NgayLap;
                numDonGia.Value = Math.Max(0m, _editItem.DonGia);
                numThanhTien.Value = Math.Max(0m, _editItem.ThanhTien);
            }
            else
            {
                txtMaHD.Text = await _service.NextMaHDAsync();
                dtpNgayLap.Value = DateTime.Today;
            }
            _isLoading = false;
            await RecalculateInvoiceAsync(applySuggestedTotal: _editItem == null);
        }

        private async void TriggerRecalc(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            await RecalculateInvoiceAsync(applySuggestedTotal: true);
        }

        private void numThanhTien_ValueChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            UpdateQrImage();
        }

        private async Task RecalculateInvoiceAsync(bool applySuggestedTotal)
        {
            var opt = UiTheme.GetLookupItem(cboCTDatPhong);
            if (opt == null)
            {
                lblGoiY.Text = "Không còn phòng đang lưu trú nào chưa lập hóa đơn.";
                UpdateQrImage();
                return;
            }

            int request = ++_request;
            btnLuu.Enabled = false;
            try
            {
                var preview = await _service.XemHoaDonAsync(opt.ExtraCode1, opt.ExtraCode2, dtpNgayLap.Value);
                if (IsDisposed || request != _request) return;
                numDonGia.Value = opt.ExtraPrice;
                numThanhTien.Value = preview.ThanhTienGoiY;
                lblGoiY.Text = $"Phòng ({preview.SoNgay} đêm)  {preview.TienPhong:N0}   •   Dịch vụ  {preview.DichVuChuaThu:N0}\r\n" +
                    $"Đền bù  {preview.TienDenBu:N0}   •   Cọc  {preview.TienCocTru:N0}   •   Hoàn  {preview.TienHoan:N0} đ";
                UpdateQrImage();
                btnLuu.Enabled = true;
            }
            catch (Exception ex) { if (!IsDisposed) DialogHelper.ShowException(ex); }
        }

        private string CurrentQrPayload()
        {
            var opt = UiTheme.GetLookupItem(cboCTDatPhong);
            string maPhong = opt?.ExtraCode1 ?? _editItem?.MaPhong ?? "";
            string maPDP = opt?.ExtraCode2 ?? _editItem?.MaPDP ?? "";
            string tenKH = _editItem?.TenKH ?? (opt?.Display ?? "");
            return QrCodeHelper.BuildInvoiceQrPayload(
                txtMaHD.Text.Trim(), dtpNgayLap.Value.Date, maPhong, maPDP, tenKH, numThanhTien.Value);
        }

        private void UpdateQrImage()
        {
            var old = picQr.Image;
            picQr.Image = QrCodeHelper.GenerateBitmap(CurrentQrPayload(), 9);
            old?.Dispose();
        }

        private void btnLuuQr_Click(object? sender, EventArgs e)
        {
            QrCodeHelper.SaveQrPngWithDialog(CurrentQrPayload(), $"QR_HoaDon_{txtMaHD.Text.Trim()}.png");
        }

        private void txtMaHD_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                errorProvider1.SetError(txtMaHD, "Mã hóa đơn không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaHD, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            var opt = UiTheme.GetLookupItem(cboCTDatPhong);
            if (opt == null)
            {
                DialogHelper.Warn("Vui lòng chọn Phòng & Phiếu đặt cần thanh toán!");
                return;
            }

            try
            {
                btnLuu.Enabled = false;
                await _service.SaveHoaDonAsync(new HoaDon
                {
                    MaHD = txtMaHD.Text.Trim(),
                    NgayLap = dtpNgayLap.Value.Date,
                    DonGia = numDonGia.Value,
                    ThanhTien = numThanhTien.Value,
                    MaNV = UiTheme.GetLookupValue(cboNhanVien),
                    MaPhong = opt.ExtraCode1,
                    MaPDP = opt.ExtraCode2
                }, _editItem == null);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                btnLuu.Enabled = true;
                DialogHelper.ShowException(ex);
            }
        }

        private void btnHuy_Click(object? sender, EventArgs e) => this.DialogResult = DialogResult.Cancel;
    }
}
