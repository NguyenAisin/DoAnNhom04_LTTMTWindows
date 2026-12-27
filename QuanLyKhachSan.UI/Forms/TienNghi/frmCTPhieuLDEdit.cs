using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmCTPhieuLDEdit : Form
    {
        private readonly TienNghiLapDatService _service = new();
        private readonly CTPhieuLDView? _editItem;

        public frmCTPhieuLDEdit()
        {
            InitializeComponent();
            UiTheme.StyleEditor(this);
            UiTheme.StylePrimaryButton(btnLuu);
            UiTheme.StyleSecondaryButton(btnHuy);
        }

        public frmCTPhieuLDEdit(CTPhieuLDView item) : this()
        {
            _editItem = item;
            lblTitle.Text = "SỬA CHI TIẾT PHIẾU LẮP ĐẶT";
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            UiTheme.BindLookup(cboPhieuLD, await _service.GetPhieuLapDatLookupAsync(), _editItem?.MaPLD);
            UiTheme.BindLookup(cboTienNghi, await _service.GetTienNghiLookupAsync(), _editItem?.MaTN);
        }

        private async void btnLuu_Click(object? sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;
            try
            {
                await _service.SaveCTPhieuLDAsync(new CTPhieuLD
                {
                    MaPLD = UiTheme.GetLookupValue(cboPhieuLD),
                    MaTN = UiTheme.GetLookupValue(cboTienNghi)
                }, _editItem == null, _editItem?.MaPLD, _editItem?.MaTN);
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
