using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmCTPhieuSuDungEdit : Form
    {
        private readonly DichVuSuDungService _service = new();
        private readonly CTPhieuSuDungView? _editItem;
        private bool _isLoading = true;

        private readonly string? _phieu;
        public frmCTPhieuSuDungEdit(string phieu) : this() => _phieu = phieu;

        public frmCTPhieuSuDungEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmCTPhieuSuDungEdit(CTPhieuSuDungView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT CHI TIẾT SỬ DỤNG DV";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            _isLoading = true;
            UiTheme.BindLookup(cboPhieuSD, await _service.GetPhieuSuDungLookupAsync(), _editItem?.MaPhieuSD ?? _phieu);
            if (_phieu != null)
            {
                cboPhieuSD.Enabled = false;
                if (UiTheme.GetLookupValue(cboPhieuSD) != _phieu) { DialogHelper.Warn("Phiếu dịch vụ không còn tồn tại."); Close(); return; }
            }
            UiTheme.BindLookup(cboDichVu, await _service.GetDichVuLookupAsync(), _editItem?.MaDV);

            if (_editItem != null)
            {
                numSL.Value = Math.Max(1, _editItem.SL);
                numDonGia.Value = Math.Max(0m, _editItem.DonGia);
            }
            else
            {
                numSL.Value = 1;
                var dv = UiTheme.GetLookupItem(cboDichVu);
                if (dv != null) numDonGia.Value = dv.ExtraPrice;
            }
            _isLoading = false;
            UpdateThanhTien();
        }

        private void cboDichVu_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            var dv = UiTheme.GetLookupItem(cboDichVu);
            if (dv != null) numDonGia.Value = dv.ExtraPrice;
            UpdateThanhTien();
        }

        private void Recalc_ValueChanged(object? sender, EventArgs e) => UpdateThanhTien();

        private void UpdateThanhTien()
        {
            decimal total = numSL.Value > 0 ? DichVuSuDungService.TinhTienDichVu((int)numSL.Value, numDonGia.Value) : 0;
            lblThanhTien.Text = $"Thành tiền dịch vụ dự kiến: {total:N0} VNĐ";
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveCTPhieuSuDungAsync(new CTPhieuSuDung
                {
                    MaPhieuSD = UiTheme.GetLookupValue(cboPhieuSD),
                    MaDV = UiTheme.GetLookupValue(cboDichVu),
                    SL = (int)numSL.Value,
                    DonGia = numDonGia.Value
                }, _editItem == null, _editItem?.MaPhieuSD, _editItem?.MaDV);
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
