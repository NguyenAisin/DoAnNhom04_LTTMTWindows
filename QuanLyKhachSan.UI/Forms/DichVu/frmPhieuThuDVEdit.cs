using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmPhieuThuDVEdit : Form
    {
        private readonly DichVuSuDungService _service = new();
        private readonly PhieuThuDVView? _editItem;
        private bool _isLoading = true;

        public frmPhieuThuDVEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaPhieuThu.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmPhieuThuDVEdit(PhieuThuDVView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT PHIẾU THU DỊCH VỤ";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            _isLoading = true;
            UiTheme.BindLookup(cboPhieuSD, await _service.GetPhieuSuDungLookupAsync(), _editItem?.MaPhieuSD);

            if (_editItem != null)
            {
                txtMaPhieuThu.Text = _editItem.MaPhieuThu;
                txtMaPhieuThu.ReadOnly = true;
                dtpNgayThu.Value = _editItem.NgayThu;
                numThanhTien.Value = Math.Max(0m, _editItem.ThanhTien);
            }
            else
            {
                txtMaPhieuThu.Text = await _service.NextMaPhieuThuAsync();
                dtpNgayThu.Value = DateTime.Today;
            }
            _isLoading = false;
            await RefreshServiceTotalsAsync(autoFillAmount: _editItem == null);
        }

        private async void cboPhieuSD_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            await RefreshServiceTotalsAsync(autoFillAmount: _editItem == null);
        }

        private async Task RefreshServiceTotalsAsync(bool autoFillAmount)
        {
            string maPSD = UiTheme.GetLookupValue(cboPhieuSD);
            if (string.IsNullOrWhiteSpace(maPSD)) return;
            var (tong, daThu) = await _service.GetPhieuSuDungTotalsAsync(maPSD);
            decimal conLai = Math.Max(0m, tong - daThu);
            lblSummaryDV.Text = $"Tổng DV: {tong:N0} đ  |  Đã thu: {daThu:N0} đ  |  Còn lại: {conLai:N0} đ";
            if (autoFillAmount && conLai > 0m)
                numThanhTien.Value = conLai;
        }

        private void txtMaPhieuThu_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieuThu.Text))
            {
                errorProvider1.SetError(txtMaPhieuThu, "Mã phiếu thu không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaPhieuThu, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SavePhieuThuDVAsync(new PhieuThuDV
                {
                    MaPhieuThu = txtMaPhieuThu.Text.Trim(),
                    NgayThu = dtpNgayThu.Value.Date,
                    MaPhieuSD = UiTheme.GetLookupValue(cboPhieuSD),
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
