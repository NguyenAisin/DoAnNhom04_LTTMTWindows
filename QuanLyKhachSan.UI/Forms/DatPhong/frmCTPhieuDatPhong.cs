using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmCTPhieuDatPhong : Form
    {
        private readonly DatPhongThanhToanService _service = new();

        public frmCTPhieuDatPhong()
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
                List<CTPhieuDatPhongView> list = await _service.SearchCTPhieuDatPhongAsync(txtTimKiem.Text.Trim());
                bindingSource1.DataSource = list;
                lblTongSo.Text = $"Tổng số: {list.Count:N0} bản ghi — Chi tiết Đặt phòng & Lưu trú";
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
            using var frm = new frmCTPhieuDatPhongEdit();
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
            if (bindingSource1.Current is not CTPhieuDatPhongView item)
            {
                DialogHelper.Warn("Vui lòng chọn một dòng dữ liệu trên bảng để chỉnh sửa!");
                return;
            }
            using var frm = new frmCTPhieuDatPhongEdit(item);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                await LoadDataAsync();
            }
        }

        private async void btnXoa_Click(object? sender, EventArgs e) => await DeleteCurrentAsync();

        private async Task DeleteCurrentAsync()
        {
            if (bindingSource1.Current is not CTPhieuDatPhongView item)
            {
                DialogHelper.Warn("Vui lòng chọn một dòng dữ liệu trên bảng để xóa!");
                return;
            }
            if (!DialogHelper.ConfirmDelete($"chi tiết phòng {item.MaPhong} của phiếu {item.MaPDP}")) return;

            try
            {
                await _service.DeleteCTPhieuDatPhongAsync(item.MaPhong, item.MaPDP);
                bindingSource1.Remove(item);
                lblTongSo.Text = $"Tổng số: {bindingSource1.Count:N0} bản ghi — Chi tiết Đặt phòng & Lưu trú";
                DialogHelper.Success("Đã xóa dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Không thể xóa dữ liệu");
            }
        }

        private void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            ExcelExportHelper.ExportGridWithDialog(dgvData, "Chi tiết Đặt phòng & Lưu trú", "ChiTiet_DatPhong");
        }

        private void mnuCtxXemChiTiet_Click(object? sender, EventArgs e)
        {
            if (bindingSource1.Current is not CTPhieuDatPhongView item) return;
            DialogHelper.Info($"Phiếu đặt: {item.MaPDP}\nPhòng: {item.MaPhong} (Số {item.SoPhong} - {item.DonGia:N0} đ/đêm)\nKhách hàng: {item.TenKH}\nPhiếu sử dụng DV: {item.MaPhieuSD}\nThời gian: {item.NgayNhanPhong:dd/MM/yyyy} -> {item.NgayTraPhong:dd/MM/yyyy}\nTrạng thái: {item.TrangThai}", "Chi tiết — Chi tiết Đặt phòng & Lưu trú");
        }

        private async void mnuCtxSua_Click(object? sender, EventArgs e) => await EditCurrentAsync();

        private async void mnuCtxXoa_Click(object? sender, EventArgs e) => await DeleteCurrentAsync();

        private void mnuCtxXuatExcel_Click(object? sender, EventArgs e) => btnXuatExcel_Click(sender, e);

    }
}
