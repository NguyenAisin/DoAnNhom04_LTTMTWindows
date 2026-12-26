using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI.Forms
{
    public partial class frmHoaDon : Form
    {
        private readonly DatPhongThanhToanService _service = new();

        public frmHoaDon()
        {
            InitializeComponent();
            UiTheme.StylePrimaryButton(btnTimKiem);
            UiTheme.StyleSecondaryButton(btnLamMoi);
            UiTheme.StyleSuccessButton(btnThem);
            UiTheme.StyleWarningButton(btnSua);
            UiTheme.StyleDangerButton(btnXoa);
            UiTheme.StyleInfoButton(btnXuatExcel);
            UiTheme.StylePurpleButton(btnInPdf);
            UiTheme.StyleInfoButton(btnMaQr);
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
                List<HoaDonView> list = await _service.SearchHoaDonAsync(txtTimKiem.Text.Trim());
                bindingSource1.DataSource = list;
                lblTongSo.Text = $"Tổng số: {list.Count:N0} bản ghi — Danh sách Hóa đơn Thanh toán";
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
            using var frm = new frmHoaDonEdit();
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
            if (bindingSource1.Current is not HoaDonView item)
            {
                DialogHelper.Warn("Vui lòng chọn một dòng dữ liệu trên bảng để chỉnh sửa!");
                return;
            }
            using var frm = new frmHoaDonEdit(item);
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                await LoadDataAsync();
            }
        }

        private async void btnXoa_Click(object? sender, EventArgs e) => await DeleteCurrentAsync();

        private async Task DeleteCurrentAsync()
        {
            if (bindingSource1.Current is not HoaDonView item)
            {
                DialogHelper.Warn("Vui lòng chọn một dòng dữ liệu trên bảng để xóa!");
                return;
            }
            if (!DialogHelper.ConfirmDelete($"hóa đơn thanh toán {item.MaHD}")) return;

            try
            {
                await _service.DeleteHoaDonAsync(item.MaHD);
                bindingSource1.Remove(item);
                lblTongSo.Text = $"Tổng số: {bindingSource1.Count:N0} bản ghi — Danh sách Hóa đơn Thanh toán";
                DialogHelper.Success("Đã xóa dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Không thể xóa dữ liệu");
            }
        }

        private void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            ExcelExportHelper.ExportGridWithDialog(dgvData, "Danh sách Hóa đơn Thanh toán", "HoaDon_ThanhToan");
        }

        private void mnuCtxXemChiTiet_Click(object? sender, EventArgs e)
        {
            if (bindingSource1.Current is not HoaDonView item) return;
            DialogHelper.Info($"Mã hóa đơn: {item.MaHD}\nNgày lập: {item.NgayLap:dd/MM/yyyy}\nPhòng: {item.MaPhong} | Phiếu đặt: {item.MaPDP}\nKhách hàng: {item.TenKH}\nĐơn giá phòng: {item.DonGia:N0} VNĐ\nTổng thanh toán: {item.ThanhTien:N0} VNĐ\nNhân viên lập: {item.NhanVienLap}", "Chi tiết — Danh sách Hóa đơn Thanh toán");
        }

        private async void mnuCtxSua_Click(object? sender, EventArgs e) => await EditCurrentAsync();

        private async void mnuCtxXoa_Click(object? sender, EventArgs e) => await DeleteCurrentAsync();

        private void mnuCtxXuatExcel_Click(object? sender, EventArgs e) => btnXuatExcel_Click(sender, e);

        private void btnInPdf_Click(object? sender, EventArgs e)
        {
            if (bindingSource1.Current is not HoaDonView item)
            {
                DialogHelper.Warn("Vui lòng chọn một Hóa đơn trong bảng để kết xuất PDF!");
                return;
            }
            PdfReportHelper.ExportHoaDonWithDialog(item);
        }

        private void btnMaQr_Click(object? sender, EventArgs e)
        {
            if (bindingSource1.Current is not HoaDonView item)
            {
                DialogHelper.Warn("Vui lòng chọn một Hóa đơn để tạo và lưu Mã QR!");
                return;
            }
            string payload = QrCodeHelper.BuildInvoiceQrPayload(
                item.MaHD, item.NgayLap, item.MaPhong, item.MaPDP, item.TenKH, item.ThanhTien);
            QrCodeHelper.SaveQrPngWithDialog(payload, $"QR_HoaDon_{item.MaHD}.png");
        }
    }
}
