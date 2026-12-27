using System.ComponentModel;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmPhieuSuDungEdit : Form
    {
        private readonly DichVuSuDungService _service = new();
        private readonly PhieuSuDungView? _editItem;

        public frmPhieuSuDungEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            txtMaPhieuSD.ReadOnly = true;
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmPhieuSuDungEdit(PhieuSuDungView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "CẬP NHẬT PHIẾU SỬ DỤNG DV";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            if (_editItem != null)
            {
                txtMaPhieuSD.Text = _editItem.MaPhieuSD;
                txtMaPhieuSD.ReadOnly = true;
                dtpNgayLap.Value = _editItem.NgayLap;
                numSL.Value = Math.Max(0, _editItem.SL);
            }
            else
            {
                txtMaPhieuSD.Text = await _service.NextMaPhieuSDAsync();
                dtpNgayLap.Value = DateTime.Today;
                numSL.Value = 0;
            }
        }

        private void txtMaPhieuSD_Validating(object? sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPhieuSD.Text))
            {
                errorProvider1.SetError(txtMaPhieuSD, "Mã phiếu sử dụng không được để trống!");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtMaPhieuSD, "");
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SavePhieuSuDungAsync(new PhieuSuDung
                {
                    MaPhieuSD = txtMaPhieuSD.Text.Trim(),
                    NgayLap = dtpNgayLap.Value.Date,
                    SL = (int)numSL.Value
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
