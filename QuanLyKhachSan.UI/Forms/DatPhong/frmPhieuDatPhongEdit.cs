using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmPhieuDatPhongEdit : Form
    {
        private readonly DatPhongThanhToanService _service = new();
        private readonly PhieuDatPhongView? _editItem;

        public frmPhieuDatPhongEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaPDP.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmPhieuDatPhongEdit(PhieuDatPhongView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT PHIẾU ĐẶT PHÒNG";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            if (_editItem != null)
            {
                txtMaPDP.Text = _editItem.MaPDP;
                txtMaPDP.ReadOnly = true;
                numSoPDP.Value = Math.Clamp(_editItem.SoPDP, 1, 50);
                dtpNgayNhan.Value = _editItem.NgayNhanPhong;
                dtpNgayTra.Value = _editItem.NgayTraPhong;
                numTienCoc.Value = Math.Max(0m, _editItem.TienCoc);
            }
            else
            {
                txtMaPDP.Text = await _service.NextMaPDPAsync();
                numSoPDP.Value = 1;
                dtpNgayNhan.Value = DateTime.Today;
                dtpNgayTra.Value = DateTime.Today.AddDays(1);
                numTienCoc.Value = 300000m;
            }
        }

        private void txtMaPDP_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPDP.Text))
            {
                errorProvider1.SetError(txtMaPDP, "Mã phiếu đặt phòng không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaPDP, "");
        }

        private void dtpNgayTra_Validating(object? sender, CancelEventArgs e)
        {
            if (dtpNgayTra.Value.Date < dtpNgayNhan.Value.Date)
            {
                errorProvider1.SetError(dtpNgayTra, "Ngày trả phòng không được nhỏ hơn Ngày nhận phòng!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(dtpNgayTra, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SavePhieuDatPhongAsync(new PhieuDatPhong
                {
                    MaPDP = txtMaPDP.Text.Trim(),
                    SoPDP = (int)numSoPDP.Value,
                    NgayNhanPhong = dtpNgayNhan.Value.Date,
                    NgayTraPhong = dtpNgayTra.Value.Date,
                    TienCoc = numTienCoc.Value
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
