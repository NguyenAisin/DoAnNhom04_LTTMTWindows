using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmCTPhieuSuDung : Form
    {
        private readonly DichVuSuDungService _service = new();

        public frmCTPhieuSuDung()
        {
            InitializeComponent();
            UiTheme.StylePrimaryButton(btnTimKiem);
            UiTheme.StyleSecondaryButton(btnLamMoi);
            UiTheme.StyleSuccessButton(btnThem);
            UiTheme.StyleWarningButton(btnSua);
            UiTheme.StyleDangerButton(btnXoa);
            UiTheme.StyleInfoButton(btnXuatExcel);

            UiTheme.StyleDataGridView(dgvData);
            UiTheme.AttachRightClickRowSelect(dgvData);
            UiTheme.ArrangeToolbar(pnlToolbar, txtTimKiem, lblHint);
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            try
            {
                List<CTPhieuSuDungView> list = await _service.SearchCTPhieuSuDungAsync(txtTimKiem.Text.Trim());
                bindingSource1.DataSource = list;
                lblTongSo.Text = $"Tổng số: {list.Count:N0} bản ghi — Chi tiết Sử dụng Dịch vụ";
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Lỗi tải dữ liệu");
            }
        }

        private async void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadDataAsync();
            }
        }

        private async void btnTimKiem_Click(object? sender, EventArgs e) => await LoadDataAsync();

        private async void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            await LoadDataAsync();
        }

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            using var frm = new frmCTPhieuSuDungEdit();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                await LoadDataAsync();
            }
        }

        private async void btnSua_Click(object? sender, EventArgs e) => await EditCurrentAsync();

        private async void dgvData_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) await EditCurrentAsync();
        }

        private async Task EditCurrentAsync()
        {
            if (bindingSource1.Current is not CTPhieuSuDungView item)
            {
                DialogHelper.Warn("Vui lòng chọn một dòng dữ liệu trên bảng để chỉnh sửa!");
                return;
            }
            using var frm = new frmCTPhieuSuDungEdit(item);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                await LoadDataAsync();
            }
        }

        private async void btnXoa_Click(object? sender, EventArgs e) => await DeleteCurrentAsync();

        private async Task DeleteCurrentAsync()
        {
            if (bindingSource1.Current is not CTPhieuSuDungView item)
            {
                DialogHelper.Warn("Vui lòng chọn một dòng dữ liệu trên bảng để xóa!");
                return;
            }
            if (!DialogHelper.ConfirmDelete($"dịch vụ {item.TenDV} khỏi phiếu {item.MaPhieuSD}")) return;

            try
            {
                await _service.DeleteCTPhieuSuDungAsync(item.MaPhieuSD, item.MaDV);
                bindingSource1.Remove(item);
                lblTongSo.Text = $"Tổng số: {bindingSource1.Count:N0} bản ghi — Chi tiết Sử dụng Dịch vụ";
                DialogHelper.Success("Đã xóa dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Không thể xóa dữ liệu");
            }
        }

        private void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            ExcelExportHelper.ExportGridWithDialog(dgvData, "Chi tiết Sử dụng Dịch vụ", "ChiTiet_SuDungDV");
        }

        private void mnuCtxXemChiTiet_Click(object? sender, EventArgs e)
        {
            if (bindingSource1.Current is not CTPhieuSuDungView item) return;
            DialogHelper.Info($"Mã phiếu SD: {item.MaPhieuSD}\nPhòng: {item.MaPhong} ({item.TenKH})\nDịch vụ: {item.MaDV} - {item.TenDV} ({item.DVT})\nSố lượng: {item.SL} x {item.DonGia:N0} = {item.ThanhTien:N0} VNĐ", "Chi tiết — Chi tiết Sử dụng Dịch vụ");
        }

        private async void mnuCtxSua_Click(object? sender, EventArgs e) => await EditCurrentAsync();

        private async void mnuCtxXoa_Click(object? sender, EventArgs e) => await DeleteCurrentAsync();

        private void mnuCtxXuatExcel_Click(object? sender, EventArgs e) => btnXuatExcel_Click(sender, e);

    }
}
