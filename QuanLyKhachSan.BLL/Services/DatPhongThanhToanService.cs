using System.Text.RegularExpressions;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.BLL.Services
{
    public class InvoicePreview
    {
        public int SoNgay { get; set; }
        public decimal TienPhong { get; set; }
        public decimal DichVuChuaThu { get; set; }
        public decimal TienDenBu { get; set; }
        public decimal TienCocTru { get; set; }
        public decimal TienHoan { get; set; }
        public decimal ThanhTienGoiY { get; set; }
    }

    public class DatPhongThanhToanService
    {
        private readonly DatPhongThanhToanRepository _repo = new();


        public static bool IsValidPhone(string? sdt)
            => Regex.IsMatch((sdt ?? "").Trim(), @"^[0-9]{9,15}$");

        // -------------------- KHÁCH HÀNG --------------------
        public Task<List<KhachHangView>> SearchKhachHangAsync(string keyword) => _repo.SearchKhachHangAsync(keyword);
        public Task<List<LookupOption>> GetKhachHangLookupAsync() => _repo.GetKhachHangLookupAsync();
        public Task<string> NextMaKHAsync() => _repo.NextMaKHAsync();

        public async Task SaveKhachHangAsync(KhachHang m, bool isNew)
        {
            m.MaKH = (m.MaKH ?? "").Trim();
            m.TenKH = (m.TenKH ?? "").Trim();
            m.SDT = (m.SDT ?? "").Trim();
            if (m.MaKH == "") throw new ArgumentException("Mã khách hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(m.TenKH)) throw new ArgumentException("Tên khách hàng không được để trống.");
            if (!IsValidPhone(m.SDT)) throw new ArgumentException("Số điện thoại khách hàng phải gồm 9–15 chữ số.");

            if (isNew)
            {
                if (await _repo.ExistsKhachHangAsync(m.MaKH))
                    throw new InvalidOperationException($"Mã khách hàng \"{m.MaKH}\" đã tồn tại.");
                await _repo.AddKhachHangAsync(m);
            }
            else await _repo.UpdateKhachHangAsync(m);
        }

        public async Task DeleteKhachHangAsync(string maKH)
        {
            int cnt = await _repo.CountDatPhongByKHAsync(maKH);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa khách hàng \"{maKH}\" vì đang có {cnt} chi tiết đặt phòng tham chiếu.");
            await _repo.DeleteKhachHangAsync(maKH);
        }

        // -------------------- PHIẾU ĐẶT PHÒNG --------------------
        public Task<List<PhieuDatPhongView>> SearchPhieuDatPhongAsync(string keyword) => _repo.SearchPhieuDatPhongAsync(keyword);
        public Task<List<LookupOption>> GetPhieuDatPhongLookupAsync() => _repo.GetPhieuDatPhongLookupAsync();
        public Task<string> NextMaPDPAsync() => _repo.NextMaPDPAsync();

        public async Task SavePhieuDatPhongAsync(PhieuDatPhong m, bool isNew)
        {
            m.MaPDP = (m.MaPDP ?? "").Trim();
            if (m.MaPDP == "") throw new ArgumentException("Mã phiếu đặt phòng không được để trống.");
            m.NgayNhanPhong = m.NgayNhanPhong?.Date;
            m.NgayTraPhong = m.NgayTraPhong?.Date;
            if (m.NgayNhanPhong == null || m.NgayTraPhong == null || m.NgayTraPhong <= m.NgayNhanPhong)
                throw new ArgumentException("Ngày trả phải sau ngày nhận ít nhất một ngày.");
            if ((m.TienCoc ?? 0m) < 0m)
                throw new ArgumentException("Tiền cọc không được âm.");

            if (isNew)
            {
                if (await _repo.ExistsPhieuDPAsync(m.MaPDP))
                    throw new InvalidOperationException($"Mã phiếu đặt phòng \"{m.MaPDP}\" đã tồn tại.");
                await _repo.AddPhieuDPAsync(m);
            }
            else await _repo.UpdatePhieuDPAsync(m);
        }

        public async Task DeletePhieuDatPhongAsync(string maPDP)
        {
            int cnt = await _repo.CountCTByPhieuDPAsync(maPDP);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa phiếu đặt \"{maPDP}\" vì đang có {cnt} phòng trong Chi tiết đặt phòng.");
            await _repo.DeletePhieuDPAsync(maPDP);
        }

        // -------------------- CHI TIẾT ĐẶT PHÒNG --------------------
        public Task<List<CTPhieuDatPhongView>> SearchCTPhieuDatPhongAsync(string keyword) => _repo.SearchCTPhieuDatPhongAsync(keyword);
        public Task<List<LookupOption>> GetCTDatPhongLookupAsync(bool onlyUnbilled, string? includeCompositeKey = null)
            => _repo.GetCTDatPhongLookupAsync(onlyUnbilled, includeCompositeKey);

        public async Task<string> DatNhanhAsync(string phong, string khach, DateTime nhan, DateTime tra, decimal coc)
        {
            if (string.IsNullOrWhiteSpace(phong) || string.IsNullOrWhiteSpace(khach))
                throw new ArgumentException("Hãy chọn khách hàng và phòng.");
            if (nhan.Date < DateTime.Today || tra.Date <= nhan.Date || coc < 0)
                throw new ArgumentException("Kiểm tra lại ngày đặt và số tiền cọc.");
            var phieu = new PhieuDatPhong { MaPDP = "", SoPDP = 1, NgayNhanPhong = nhan.Date,
                NgayTraPhong = tra.Date, TienCoc = coc };
            var ct = new CTPhieuDatPhong { MaPDP = "", MaPhong = phong, MaKH = khach, MaPhieuSD = "" };
            await _repo.AddCTPhieuDPTransactionAsync(ct, true, DateTime.Today, phieu);
            return ct.MaPDP;
        }

        public Task CheckInAsync(string maPhong, string maPDP) => _repo.CheckInAsync(maPhong, maPDP);

        public async Task SaveCTPhieuDatPhongAsync(CTPhieuDatPhong m, bool isNew, bool autoCreatePSD, DateTime ngayLapPSD, string? oldPhong = null, string? oldPDP = null)
        {
            m.MaPDP = (m.MaPDP ?? "").Trim();
            m.MaPhong = (m.MaPhong ?? "").Trim();
            m.MaKH = (m.MaKH ?? "").Trim();
            m.MaPhieuSD = (m.MaPhieuSD ?? "").Trim();
            if (m.MaPDP == "") throw new ArgumentException("Vui lòng chọn phiếu đặt phòng.");
            if (m.MaPhong == "") throw new ArgumentException("Vui lòng chọn phòng.");
            if (m.MaKH == "") throw new ArgumentException("Vui lòng chọn khách hàng.");
            if (!autoCreatePSD && m.MaPhieuSD == "")
                throw new ArgumentException("Vui lòng chọn Phiếu sử dụng DV hoặc bật tự động tạo mới.");

            if (isNew)
            {
                if (await _repo.ExistsCTPhieuDPAsync(m.MaPhong, m.MaPDP))
                    throw new InvalidOperationException($"Phòng \"{m.MaPhong}\" đã có trong phiếu đặt \"{m.MaPDP}\".");
                await _repo.AddCTPhieuDPTransactionAsync(m, autoCreatePSD, ngayLapPSD);
            }
            else
            {
                if (m.MaPhong != oldPhong || m.MaPDP != oldPDP)
                {
                    var (hd, db) = await _repo.CountCTPhieuDPReferencesAsync(oldPhong!, oldPDP!);
                    if (hd > 0 || db > 0)
                        throw new InvalidOperationException("Không thể đổi Phòng/Phiếu đặt vì chi tiết này đã phát sinh Đền bù hoặc Hóa đơn.");
                    if (await _repo.ExistsCTPhieuDPAsync(m.MaPhong, m.MaPDP))
                        throw new InvalidOperationException("Cặp Phòng - Phiếu đặt phòng này đã tồn tại.");
                }
                await _repo.UpdateCTPhieuDPTransactionAsync(oldPhong!, oldPDP!, m);
            }
        }

        public async Task DeleteCTPhieuDatPhongAsync(string maPhong, string maPDP)
        {
            var (hd, db) = await _repo.CountCTPhieuDPReferencesAsync(maPhong, maPDP);
            if (hd > 0) throw new InvalidOperationException("Không thể xóa chi tiết đặt phòng vì đã xuất Hóa đơn thanh toán.");
            if (db > 0) throw new InvalidOperationException("Không thể xóa chi tiết đặt phòng vì đang có Phiếu đền bù tham chiếu.");
            await _repo.DeleteCTPhieuDPTransactionAsync(maPhong, maPDP);
        }

        // -------------------- PHIẾU ĐỀN BÙ --------------------
        public Task<List<PhieuDenBuView>> SearchPhieuDenBuAsync(string keyword) => _repo.SearchPhieuDenBuAsync(keyword);
        public Task<string> NextMaPDBAsync() => _repo.NextMaPDBAsync();
        public Task DeletePhieuDenBuAsync(string maPDB) => _repo.DeletePhieuDenBuAsync(maPDB);

        public async Task SavePhieuDenBuAsync(PhieuDenBu m, bool isNew)
        {
            m.MaPDB = (m.MaPDB ?? "").Trim();
            m.MaPhong = (m.MaPhong ?? "").Trim();
            m.MaPDP = (m.MaPDP ?? "").Trim();
            if (m.MaPDB == "") throw new ArgumentException("Mã phiếu đền bù không được để trống.");
            if (m.MaPhong == "" || m.MaPDP == "") throw new ArgumentException("Vui lòng chọn phòng & phiếu đặt phòng.");
            if ((m.ThanhTien ?? 0m) <= 0m) throw new ArgumentException("Số tiền đền bù phải lớn hơn 0.");

            if (isNew)
            {
                if (await _repo.ExistsPhieuDenBuAsync(m.MaPDB))
                    throw new InvalidOperationException($"Mã phiếu đền bù \"{m.MaPDB}\" đã tồn tại.");
                await _repo.AddPhieuDenBuAsync(m);
            }
            else await _repo.UpdatePhieuDenBuAsync(m);
        }

        // -------------------- HÓA ĐƠN --------------------
        public Task<List<HoaDonView>> SearchHoaDonAsync(string keyword) => _repo.SearchHoaDonAsync(keyword);
        public Task<string> NextMaHDAsync() => _repo.NextMaHDAsync();
        public Task DeleteHoaDonAsync(string maHD) => _repo.DeleteHoaDonAsync(maHD);

        public async Task<InvoicePreview> CalculateInvoicePreviewAsync(
            string maPhong, string maPDP, string maPSD, DateTime ngayNhan, DateTime ngayLap,
            decimal donGiaPhong, decimal tienCocGoc, string? excludeMaHD = null)
        {
            // Giữ chữ ký cho form cũ. Luôn lấy dữ liệu mới nhất theo khóa phòng và phiếu.
            return await XemHoaDonAsync(maPhong, maPDP, ngayLap);
        }

        public async Task<InvoicePreview> XemHoaDonAsync(string maPhong, string maPDP, DateTime ngayLap)
            => TinhHoaDon(await _repo.DocHoaDonAsync(maPhong, maPDP), ngayLap);

        private static InvoicePreview TinhHoaDon(DatPhongThanhToanRepository.DuLieuHoaDon data, DateTime ngayLap)
        {
            int soNgay = Math.Max(1, (ngayLap.Date - data.NgayNhan.Date).Days);
            decimal tienPhong = soNgay * data.DonGia;
            decimal conLai = Math.Max(0, data.TongDV - data.DaThu);
            decimal net = tienPhong + conLai + data.DenBu - data.TienCoc;
            return new InvoicePreview
            {
                SoNgay = soNgay, TienPhong = tienPhong, DichVuChuaThu = conLai,
                TienDenBu = data.DenBu, TienCocTru = data.TienCoc,
                ThanhTienGoiY = Math.Max(0, net), TienHoan = Math.Max(0, -net)
            };
        }

        public Task CheckOutAsync(HoaDon hoaDon) => SaveHoaDonAsync(hoaDon, true);

        public async Task SaveHoaDonAsync(HoaDon m, bool isNew)
        {
            m.MaHD = (m.MaHD ?? "").Trim();
            m.MaNV = (m.MaNV ?? "").Trim();
            m.MaPhong = (m.MaPhong ?? "").Trim();
            m.MaPDP = (m.MaPDP ?? "").Trim();
            if (m.MaHD == "") throw new ArgumentException("Mã hóa đơn không được để trống.");
            if (m.MaPhong == "" || m.MaPDP == "") throw new ArgumentException("Vui lòng chọn phòng & phiếu đặt cần lập hóa đơn.");
            if (m.MaNV == "") throw new ArgumentException("Vui lòng chọn nhân viên lập hóa đơn.");
            if (m.NgayLap == null || m.NgayLap.Value.Date > DateTime.Today)
                throw new ArgumentException("Ngày lập hóa đơn không hợp lệ.");
            if (isNew && await _repo.ExistsHoaDonAsync(m.MaHD))
                throw new InvalidOperationException("Mã hóa đơn đã tồn tại.");
            await _repo.GhiHoaDonAsync(m, isNew, data =>
            {
                if (!data.DaNhan || m.NgayLap.Value.Date < data.NgayNhan.Date)
                    throw new InvalidOperationException("Khách chưa nhận phòng hoặc ngày lập trước ngày nhận.");
                var preview = TinhHoaDon(data, m.NgayLap.Value);
                if (m.DonGia != data.DonGia || m.ThanhTien != preview.ThanhTienGoiY)
                    throw new InvalidOperationException($"Vui lòng tính lại hóa đơn. Số tiền cần thu là {preview.ThanhTienGoiY:N0} đ.");
            });
        }

        // -------------------- NHÂN VIÊN --------------------
        public Task<List<NhanVienView>> SearchNhanVienAsync(string keyword) => _repo.SearchNhanVienAsync(keyword);
        public Task<List<LookupOption>> GetNhanVienLookupAsync() => _repo.GetNhanVienLookupAsync();
        public Task<string> NextMaNVAsync() => _repo.NextMaNVAsync();

        public async Task SaveNhanVienAsync(NhanVien m, bool isNew)
        {
            m.MaNV = (m.MaNV ?? "").Trim();
            m.HoTen = (m.HoTen ?? "").Trim();
            m.SDT = (m.SDT ?? "").Trim();
            if (m.MaNV == "") throw new ArgumentException("Mã nhân viên không được để trống.");
            if (string.IsNullOrWhiteSpace(m.HoTen)) throw new ArgumentException("Họ tên nhân viên không được để trống.");
            if (!IsValidPhone(m.SDT)) throw new ArgumentException("Số điện thoại (mật khẩu) phải gồm 9–15 chữ số.");

            if (isNew)
            {
                if (await _repo.ExistsNhanVienAsync(m.MaNV))
                    throw new InvalidOperationException($"Mã nhân viên \"{m.MaNV}\" đã tồn tại.");
                await _repo.AddNhanVienAsync(m);
            }
            else await _repo.UpdateNhanVienAsync(m);
        }

        public async Task DeleteNhanVienAsync(string maNV)
        {
            if (string.Equals(maNV, AppSession.MaNV, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Không thể xóa tài khoản nhân viên đang đăng nhập hiện tại.");
            int cnt = await _repo.CountHoaDonByNVAsync(maNV);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa nhân viên \"{maNV}\" vì đã lập {cnt} hóa đơn.");
            await _repo.DeleteNhanVienAsync(maNV);
        }
    }
}
