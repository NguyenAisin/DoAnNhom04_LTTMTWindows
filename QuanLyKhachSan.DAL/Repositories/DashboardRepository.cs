using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL.Repositories
{
    public record DoanhThuThang(int Nam, int Thang, decimal HoaDon, decimal DichVu)
    {
        public decimal Tong => HoaDon + DichVu;
    }

    public class DashboardRepository
    {
        public async Task<DashboardStats> GetStatsAsync()
        {
            using var context = new QLKhachSanDbContext();

            int tongPhong = await context.Phongs.CountAsync();
            var active = LuuTru.DangO(context, DateTime.Today);
            int dangO = await active.Select(c => c.MaPhong).Distinct().CountAsync();

            int tongKH = await context.KhachHangs.CountAsync();
            int tongDV = await context.DichVus.CountAsync();
            int tongHD = await context.HoaDons.CountAsync();

            decimal dtHD = await context.HoaDons.SumAsync(x => x.ThanhTien ?? 0m);
            decimal dtPT = await context.PhieuThuDVs.SumAsync(x => x.ThanhTien ?? 0m);

            // LINQ Include + GroupBy thống kê doanh thu hóa đơn theo Khu vực (Bài 6 mục 6.2.1 & 6.2.2)
            var hoaDons = await context.HoaDons
                .Include(h => h.CTPhieuDatPhong)
                    .ThenInclude(ct => ct!.Phong)
                        .ThenInclude(p => p!.KhuVuc)
                .ToListAsync();

            var theoKhuVuc = hoaDons
                .GroupBy(h => h.CTPhieuDatPhong?.Phong?.KhuVuc?.TenKV ?? "Khác")
                .Select(nhom => new ChartPoint
                {
                    Label = nhom.Key,
                    Value = (double)nhom.Sum(x => x.ThanhTien ?? 0m)
                })
                .OrderByDescending(x => x.Value)
                .ToList();

            if (theoKhuVuc.Count == 0)
            {
                // Khi chưa có hóa đơn, hiển thị biểu đồ phân bố số phòng theo khu vực bằng GroupBy (Bài 1 & Bài 6)
                var phongs = await context.Phongs.Include(p => p.KhuVuc).ToListAsync();
                theoKhuVuc = phongs
                    .GroupBy(p => p.KhuVuc?.TenKV ?? p.MaKV)
                    .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
                    .ToList();
            }

            return new DashboardStats
            {
                TongSoPhong = tongPhong,
                PhongDangO = dangO,
                PhongTrong = Math.Max(0, tongPhong - dangO),
                TongKhachHang = tongKH,
                TongDichVu = tongDV,
                TongHoaDon = tongHD,
                DoanhThuHoaDon = dtHD,
                DoanhThuPhieuThuDV = dtPT,
                TongDoanhThu = dtHD + dtPT,
                DoanhThuTheoKhuVuc = theoKhuVuc
            };
        }

        public async Task<List<ActiveRoomItem>> GetActiveRoomsAsync()
        {
            var rooms = await GetSoDoPhongAsync();
            return rooms.Where(p => p.TrangThai is "Đang lưu trú" or "Đến hạn trả" or "Quá hạn trả")
                .Select(p => new ActiveRoomItem
                {
                    MaPhong = p.MaPhong, SoPhong = p.SoPhong ?? "", TenKV = p.KhuVuc ?? "",
                    MaPDP = p.MaPDP!, TenKH = p.TenKH ?? "", NgayNhan = p.NgayNhan!.Value,
                    NgayTra = p.NgayTra!.Value, DonGia = p.DonGia
                }).ToList();
        }

        public async Task<List<PhongTheoNgay>> GetSoDoPhongAsync()
        {
            using var db = new QLKhachSanDbContext();
            var today = DateTime.Today;
            var rooms = await db.Phongs.AsNoTracking().Include(p => p.KhuVuc)
                .Include(p => p.CTPhieuDatPhongs.Where(c => !c.HoaDons.Any())).ThenInclude(c => c.KhachHang)
                .Include(p => p.CTPhieuDatPhongs.Where(c => !c.HoaDons.Any())).ThenInclude(c => c.PhieuDatPhong)
                .OrderBy(p => p.MaPhong).ToListAsync();
            return rooms.Select(p =>
            {
                var stays = p.CTPhieuDatPhongs.Select(c =>
                {
                    var nhan = c.PhieuDatPhong?.NgayNhanPhong;
                    bool received = c.NgayNhanThucTe.HasValue;
                    if (received) nhan = c.NgayNhanThucTe;
                    var tra = c.PhieuDatPhong?.NgayTraPhong;
                    var status = LuuTru.TrangThai(nhan, tra, today, received);
                    return new PhongTheoNgay(p.MaPhong, p.SoPhong, p.KhuVuc?.TenKV, status,
                        c.MaPDP, c.KhachHang?.TenKH, c.KhachHang?.SDT, p.DonGia ?? 0, nhan, tra);
                });
                return stays.Where(x => x.TrangThai != "Quá hạn nhận")
                    .OrderBy(x => x.TrangThai switch
                    {
                        "Đang lưu trú" => 0, "Đến hạn trả" or "Quá hạn trả" => 1, "Chờ nhận" => 2, _ => 3
                    }).ThenBy(x => x.NgayNhan).FirstOrDefault()
                    ?? new PhongTheoNgay(p.MaPhong, p.SoPhong, p.KhuVuc?.TenKV, "Trống",
                        null, null, null, p.DonGia ?? 0, null, null);
            }).ToList();
        }

        public async Task<List<DoanhThuThang>> GetDoanhThuAsync(DateTime tu, DateTime den)
        {
            if (tu.Date > den.Date || den.Date == DateTime.MaxValue.Date)
                throw new ArgumentException("Khoảng ngày thống kê không hợp lệ.");
            using var db = new QLKhachSanDbContext();
            var start = tu.Date;
            var end = den.Date.AddDays(1);
            var hd = await db.HoaDons.Where(h => h.NgayLap >= start && h.NgayLap < end)
                .GroupBy(h => new { h.NgayLap!.Value.Year, h.NgayLap.Value.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(x => x.ThanhTien ?? 0) })
                .ToListAsync();
            var dv = await db.PhieuThuDVs.Where(h => h.NgayThu >= start && h.NgayThu < end)
                .GroupBy(h => new { h.NgayThu!.Value.Year, h.NgayThu.Value.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(x => x.ThanhTien ?? 0) })
                .ToListAsync();
            var result = new List<DoanhThuThang>();
            for (var m = new DateTime(start.Year, start.Month, 1); m < end; m = m.AddMonths(1))
                result.Add(new(m.Year, m.Month,
                    hd.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Total ?? 0,
                    dv.FirstOrDefault(x => x.Year == m.Year && x.Month == m.Month)?.Total ?? 0));
            return result;
        }

        public async Task<List<RecentTransactionItem>> GetRecentTransactionsAsync()
        {
            using var context = new QLKhachSanDbContext();

            var hdList = await context.HoaDons
                .Include(h => h.CTPhieuDatPhong).ThenInclude(ct => ct!.KhachHang)
                .Select(h => new RecentTransactionItem
                {
                    Loai = "Hóa đơn trả phòng",
                    MaChungTu = h.MaHD,
                    Ngay = h.NgayLap ?? DateTime.Today,
                    MaPhong = h.MaPhong,
                    TenKH = h.CTPhieuDatPhong != null && h.CTPhieuDatPhong.KhachHang != null
                        ? (h.CTPhieuDatPhong.KhachHang.TenKH ?? "") : "",
                    SoTien = h.ThanhTien ?? 0m
                })
                .ToListAsync();

            var ptList = await context.PhieuThuDVs
                .Include(p => p.PhieuSuDung).ThenInclude(s => s!.CTPhieuDatPhongs).ThenInclude(ct => ct.KhachHang)
                .ToListAsync();

            var mappedPt = ptList.Select(p =>
            {
                var ct = p.PhieuSuDung?.CTPhieuDatPhongs.FirstOrDefault();
                return new RecentTransactionItem
                {
                    Loai = "Phiếu thu dịch vụ",
                    MaChungTu = p.MaPhieuThu,
                    Ngay = p.NgayThu ?? DateTime.Today,
                    MaPhong = ct?.MaPhong ?? "",
                    TenKH = ct?.KhachHang?.TenKH ?? "",
                    SoTien = p.ThanhTien ?? 0m
                };
            });

            return hdList.Concat(mappedPt)
                .OrderByDescending(x => x.Ngay)
                .ThenByDescending(x => x.MaChungTu)
                .Take(25)
                .ToList();
        }
    }
}
