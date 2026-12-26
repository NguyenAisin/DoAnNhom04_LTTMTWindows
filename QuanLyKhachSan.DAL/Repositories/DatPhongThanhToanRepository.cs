using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL.Repositories
{
    public partial class DatPhongThanhToanRepository
    {
        // -------------------- KHÁCH HÀNG --------------------
        public async Task<List<KhachHangView>> SearchKhachHangAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.KhachHangs
                .Include(k => k.CTPhieuDatPhongs)
                .Where(k => kw == "" || k.MaKH.Contains(kw) ||
                            (k.TenKH != null && k.TenKH.Contains(kw)) ||
                            (k.SDT != null && k.SDT.Contains(kw)))
                .OrderBy(k => k.MaKH)
                .ToListAsync();

            return list.Select(k => new KhachHangView
            {
                MaKH = k.MaKH,
                TenKH = k.TenKH ?? "",
                SDT = k.SDT ?? "",
                SoLanDat = k.CTPhieuDatPhongs.Count
            }).ToList();
        }

        public async Task<List<LookupOption>> GetKhachHangLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.KhachHangs.OrderByDescending(k => k.MaKH).ToListAsync();
            return list.Select(k => new LookupOption { Value = k.MaKH, Display = k.ToString() }).ToList();
        }

        public async Task<string> NextMaKHAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.KhachHangs.Select(x => x.MaKH).ToListAsync(), "KH", 3);
        }

        public async Task<bool> ExistsKhachHangAsync(string maKH)
        {
            using var context = new QLKhachSanDbContext();
            return await context.KhachHangs.AnyAsync(x => x.MaKH == maKH);
        }

        public async Task<int> CountDatPhongByKHAsync(string maKH)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuDatPhongs.CountAsync(x => x.MaKH == maKH);
        }

        public async Task AddKhachHangAsync(KhachHang m)
        {
            using var context = new QLKhachSanDbContext();
            context.KhachHangs.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdateKhachHangAsync(KhachHang m)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.KhachHangs.FindAsync(m.MaKH);
            if (db != null)
            {
                db.TenKH = m.TenKH;
                db.SDT = m.SDT;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteKhachHangAsync(string maKH)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.KhachHangs.FindAsync(maKH);
            if (db != null) { context.KhachHangs.Remove(db); await context.SaveChangesAsync(); }
        }

        // -------------------- PHIẾU ĐẶT PHÒNG --------------------
        public async Task<List<PhieuDatPhongView>> SearchPhieuDatPhongAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuDatPhongs
                .Include(p => p.CTPhieuDatPhongs)
                .Where(p => kw == "" || p.MaPDP.Contains(kw))
                .OrderByDescending(p => p.MaPDP)
                .ToListAsync();

            return list.Select(p => new PhieuDatPhongView
            {
                MaPDP = p.MaPDP,
                SoPDP = p.SoPDP ?? 0,
                NgayNhanPhong = p.NgayNhanPhong ?? DateTime.Today,
                NgayTraPhong = p.NgayTraPhong ?? DateTime.Today,
                TienCoc = p.TienCoc ?? 0m,
                SoPhongThucTe = p.CTPhieuDatPhongs.Count
            }).ToList();
        }

        public async Task<List<LookupOption>> GetPhieuDatPhongLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuDatPhongs.OrderByDescending(p => p.MaPDP).ToListAsync();
            return list.Select(p => new LookupOption
            {
                Value = p.MaPDP,
                Display = p.ToString(),
                ExtraDate1 = p.NgayNhanPhong ?? DateTime.Today,
                ExtraDate2 = p.NgayTraPhong ?? DateTime.Today.AddDays(1),
                ExtraDeposit = p.TienCoc ?? 0m
            }).ToList();
        }

        public async Task<string> NextMaPDPAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.PhieuDatPhongs.Select(x => x.MaPDP).ToListAsync(), "PDP", 3);
        }

        public async Task<bool> ExistsPhieuDPAsync(string maPDP)
        {
            using var context = new QLKhachSanDbContext();
            return await context.PhieuDatPhongs.AnyAsync(x => x.MaPDP == maPDP);
        }

        public async Task<int> CountCTByPhieuDPAsync(string maPDP)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuDatPhongs.CountAsync(x => x.MaPDP == maPDP);
        }

        public async Task AddPhieuDPAsync(PhieuDatPhong m)
        {
            using var context = new QLKhachSanDbContext();
            context.PhieuDatPhongs.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdatePhieuDPAsync(PhieuDatPhong m)
        {
            using var context = new QLKhachSanDbContext();
            using var tx = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            LuuTru.KiemTraNgay(m.NgayNhanPhong, m.NgayTraPhong);
            var db = await context.PhieuDatPhongs.FindAsync(m.MaPDP)
                ?? throw new InvalidOperationException("Phiếu đặt không còn tồn tại.");
            if (await context.HoaDons.AnyAsync(h => h.MaPDP == m.MaPDP))
                throw new InvalidOperationException("Không thể sửa phiếu đã có hóa đơn.");
            if (db.NgayNhanPhong != m.NgayNhanPhong || db.NgayTraPhong != m.NgayTraPhong)
                await LuuTru.KiemTraChuaNhanAsync(context, m.MaPDP);
            var rooms = context.CTPhieuDatPhongs.Where(c => c.MaPDP == m.MaPDP).Select(c => c.MaPhong);
            var lich = LuuTru.LichBan(context, m.NgayNhanPhong!.Value, m.NgayTraPhong!.Value);
            if (await lich.AnyAsync(c => c.MaPDP != m.MaPDP && rooms.Contains(c.MaPhong)))
                throw new InvalidOperationException("Lịch mới trùng với phiếu đặt khác.");
            db.SoPDP = m.SoPDP;
            db.NgayNhanPhong = m.NgayNhanPhong;
            db.NgayTraPhong = m.NgayTraPhong;
            db.TienCoc = m.TienCoc;
            await context.SaveChangesAsync();
            await tx.CommitAsync();
        }

        public async Task DeletePhieuDPAsync(string maPDP)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.PhieuDatPhongs.FindAsync(maPDP);
            if (db != null) { context.PhieuDatPhongs.Remove(db); await context.SaveChangesAsync(); }
        }

        // -------------------- CHI TIẾT ĐẶT PHÒNG (Transaction EF Core - Bài 6 mục 6.3.3) --------------------
        public async Task<List<CTPhieuDatPhongView>> SearchCTPhieuDatPhongAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.CTPhieuDatPhongs
                .Include(ct => ct.Phong)
                .Include(ct => ct.PhieuDatPhong)
                .Include(ct => ct.KhachHang)
                .Include(ct => ct.HoaDons)
                .Where(ct => kw == "" || ct.MaPDP.Contains(kw) || ct.MaPhong.Contains(kw) ||
                             ct.MaPhieuSD.Contains(kw) ||
                             (ct.KhachHang != null && ct.KhachHang.TenKH != null && ct.KhachHang.TenKH.Contains(kw)))
                .OrderByDescending(ct => ct.MaPDP).ThenBy(ct => ct.MaPhong)
                .ToListAsync();

            return list.Select(ct => new CTPhieuDatPhongView
            {
                MaPDP = ct.MaPDP,
                MaPhong = ct.MaPhong,
                SoPhong = ct.Phong?.SoPhong ?? "",
                DonGia = ct.Phong?.DonGia ?? 0m,
                MaKH = ct.MaKH,
                TenKH = ct.KhachHang?.TenKH ?? "",
                MaPhieuSD = ct.MaPhieuSD,
                NgayNhanPhong = ct.PhieuDatPhong?.NgayNhanPhong ?? DateTime.Today,
                NgayTraPhong = ct.PhieuDatPhong?.NgayTraPhong ?? DateTime.Today,
                TrangThai = ct.HoaDons.Any() ? "Đã trả phòng" :
                    LuuTru.TrangThai(ct.PhieuDatPhong?.NgayNhanPhong, ct.PhieuDatPhong?.NgayTraPhong,
                        DateTime.Today, ct.NgayNhanThucTe.HasValue)
            }).ToList();
        }

        public async Task<List<LookupOption>> GetCTDatPhongLookupAsync(bool onlyUnbilled, string? includeCompositeKey = null)
        {
            using var context = new QLKhachSanDbContext();
            string inc = includeCompositeKey ?? "";
            var list = await context.CTPhieuDatPhongs
                .Include(ct => ct.Phong)
                .Include(ct => ct.PhieuDatPhong)
                .Include(ct => ct.KhachHang)
                .Include(ct => ct.HoaDons)
                .OrderByDescending(ct => ct.MaPDP).ThenBy(ct => ct.MaPhong)
                .ToListAsync();

            return list
                .Where(ct => !onlyUnbilled || $"{ct.MaPhong}|{ct.MaPDP}" == inc ||
                    (!ct.HoaDons.Any() && ct.PhieuDatPhong?.NgayNhanPhong <= DateTime.Today &&
                     (ct.NgayNhanThucTe.HasValue)))
                .Select(ct => new LookupOption
                {
                    Value = $"{ct.MaPhong}|{ct.MaPDP}",
                    Display = $"{ct.MaPhong} - {ct.MaPDP} - {ct.KhachHang?.TenKH}",
                    ExtraCode1 = ct.MaPhong,
                    ExtraCode2 = ct.MaPDP,
                    ExtraCode3 = ct.MaPhieuSD,
                    ExtraPrice = ct.Phong?.DonGia ?? 0m,
                    ExtraDeposit = ct.PhieuDatPhong?.TienCoc ?? 0m,
                    ExtraDate1 = ct.PhieuDatPhong?.NgayNhanPhong ?? DateTime.Today,
                    ExtraDate2 = ct.PhieuDatPhong?.NgayTraPhong ?? DateTime.Today
                })
                .ToList();
        }

        public async Task<bool> ExistsCTPhieuDPAsync(string maPhong, string maPDP)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuDatPhongs.AnyAsync(x => x.MaPhong == maPhong && x.MaPDP == maPDP);
        }

        public async Task<(int HoaDon, int DenBu)> CountCTPhieuDPReferencesAsync(string maPhong, string maPDP)
        {
            using var context = new QLKhachSanDbContext();
            int hd = await context.HoaDons.CountAsync(x => x.MaPhong == maPhong && x.MaPDP == maPDP);
            int db = await context.PhieuDenBus.CountAsync(x => x.MaPhong == maPhong && x.MaPDP == maPDP);
            return (hd, db);
        }

        private static async Task SyncSoPhongPDPAsync(QLKhachSanDbContext context, string maPDP)
        {
            var pdp = await context.PhieuDatPhongs.FindAsync(maPDP);
            if (pdp != null)
            {
                pdp.SoPDP = await context.CTPhieuDatPhongs.CountAsync(x => x.MaPDP == maPDP);
                await context.SaveChangesAsync();
            }
        }

        public async Task AddCTPhieuDPTransactionAsync(CTPhieuDatPhong m, bool autoCreatePSD, DateTime ngayLapPSD, PhieuDatPhong? phieuMoi = null)
        {
            using var context = new QLKhachSanDbContext();
            using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                // Tuần tự hóa việc đặt cùng phòng trước khi phát sinh phiếu dịch vụ.
                await context.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT MaPhong FROM dbo.Phong WITH (UPDLOCK) WHERE MaPhong={m.MaPhong}");
                if (phieuMoi != null)
                {
                    var ids = await context.PhieuDatPhongs.Select(p => p.MaPDP).ToListAsync();
                    m.MaPDP = phieuMoi.MaPDP = CodeGenerator.FormatNext(ids, "PDP", 3);
                    context.PhieuDatPhongs.Add(phieuMoi);
                    await context.SaveChangesAsync();
                }
                await LuuTru.KiemTraPhongAsync(context, m);
                if (autoCreatePSD || string.IsNullOrWhiteSpace(m.MaPhieuSD))
                {
                    var codes = await context.PhieuSuDungs.Select(x => x.MaPhieuSD).ToListAsync();
                    string nextPSD = CodeGenerator.FormatNext(codes, "PSD", 3);
                    context.PhieuSuDungs.Add(new PhieuSuDung
                    {
                        MaPhieuSD = nextPSD,
                        NgayLap = ngayLapPSD.Date,
                        SL = 0
                    });
                    await context.SaveChangesAsync();
                    m.MaPhieuSD = nextPSD;
                }

                context.CTPhieuDatPhongs.Add(m);
                await context.SaveChangesAsync();

                await SyncSoPhongPDPAsync(context, m.MaPDP);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateCTPhieuDPTransactionAsync(string oldPhong, string oldPDP, CTPhieuDatPhong m)
        {
            using var context = new QLKhachSanDbContext();
            using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                await LuuTru.KiemTraPhongAsync(context, m, oldPhong, oldPDP);
                await LuuTru.KiemTraChuaNhanAsync(context, oldPDP, oldPhong);
                var old = await context.CTPhieuDatPhongs.FindAsync(oldPhong, oldPDP)
                    ?? throw new InvalidOperationException("Chi tiết đặt phòng không còn tồn tại.");
                if (old != null)
                {
                    if (oldPhong == m.MaPhong && oldPDP == m.MaPDP)
                    {
                        old.MaKH = m.MaKH;
                        old.MaPhieuSD = m.MaPhieuSD;
                        await context.SaveChangesAsync();
                    }
                    else
                    {
                        context.CTPhieuDatPhongs.Remove(old);
                        await context.SaveChangesAsync();
                        context.CTPhieuDatPhongs.Add(m);
                        await context.SaveChangesAsync();
                    }
                }
                await SyncSoPhongPDPAsync(context, m.MaPDP);
                if (oldPDP != m.MaPDP)
                    await SyncSoPhongPDPAsync(context, oldPDP);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteCTPhieuDPTransactionAsync(string maPhong, string maPDP)
        {
            using var context = new QLKhachSanDbContext();
            using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                await LuuTru.KiemTraChuaNhanAsync(context, maPDP, maPhong);
                if (await context.HoaDons.AnyAsync(h => h.MaPDP == maPDP))
                    throw new InvalidOperationException("Không thể xóa phòng sau khi lập hóa đơn.");
                var db = await context.CTPhieuDatPhongs.FindAsync(maPhong, maPDP);
                if (db != null)
                {
                    context.CTPhieuDatPhongs.Remove(db);
                    await context.SaveChangesAsync();
                    await SyncSoPhongPDPAsync(context, maPDP);
                }
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // -------------------- PHIẾU ĐỀN BÙ --------------------
        public async Task<List<PhieuDenBuView>> SearchPhieuDenBuAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuDenBus
                .Include(d => d.CTPhieuDatPhong).ThenInclude(ct => ct!.KhachHang)
                .Where(d => kw == "" || d.MaPDB.Contains(kw) || d.MaPhong.Contains(kw) || d.MaPDP.Contains(kw) ||
                            (d.CTPhieuDatPhong != null && d.CTPhieuDatPhong.KhachHang != null &&
                             d.CTPhieuDatPhong.KhachHang.TenKH != null && d.CTPhieuDatPhong.KhachHang.TenKH.Contains(kw)))
                .OrderByDescending(d => d.MaPDB)
                .ToListAsync();

            return list.Select(d => new PhieuDenBuView
            {
                MaPDB = d.MaPDB,
                NgayLap = d.NgayLap ?? DateTime.Today,
                MaPhong = d.MaPhong,
                MaPDP = d.MaPDP,
                TenKH = d.CTPhieuDatPhong?.KhachHang?.TenKH ?? "",
                ThanhTien = d.ThanhTien ?? 0m
            }).ToList();
        }

        public async Task<string> NextMaPDBAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.PhieuDenBus.Select(x => x.MaPDB).ToListAsync(), "PDB", 3);
        }

        public async Task<bool> ExistsPhieuDenBuAsync(string maPDB)
        {
            using var context = new QLKhachSanDbContext();
            return await context.PhieuDenBus.AnyAsync(x => x.MaPDB == maPDB);
        }

        public async Task<decimal> GetTongDenBuAsync(string maPhong, string maPDP)
        {
            using var context = new QLKhachSanDbContext();
            return await context.PhieuDenBus
                .Where(x => x.MaPhong == maPhong && x.MaPDP == maPDP)
                .SumAsync(x => x.ThanhTien ?? 0m);
        }

        public Task AddPhieuDenBuAsync(PhieuDenBu m) => GhiDenBuAsync(m.MaPDB, m, true);
        public Task UpdatePhieuDenBuAsync(PhieuDenBu m) => GhiDenBuAsync(m.MaPDB, m, false);
        public Task DeletePhieuDenBuAsync(string ma) => GhiDenBuAsync(ma, null, false);

        private static async Task GhiDenBuAsync(string ma, PhieuDenBu? m, bool them)
        {
            using var db = new QLKhachSanDbContext();
            using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var old = them ? null : await db.PhieuDenBus.FindAsync(ma);
            if (!them && old == null) throw new InvalidOperationException("Không tìm thấy phiếu đền bù.");
            foreach (var item in new[] { old, m })
                if (item != null && await db.HoaDons.AnyAsync(h => h.MaPDP == item.MaPDP && h.MaPhong == item.MaPhong))
                    throw new InvalidOperationException("Không được thay đổi đền bù sau thanh toán.");
            if (them) db.PhieuDenBus.Add(m!);
            else if (m == null) db.Remove(old!);
            else db.Entry(old!).CurrentValues.SetValues(m);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }

        // -------------------- HÓA ĐƠN --------------------
        public async Task<List<HoaDonView>> SearchHoaDonAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.HoaDons
                .Include(h => h.NhanVien)
                .Include(h => h.CTPhieuDatPhong).ThenInclude(ct => ct!.KhachHang)
                .Where(h => kw == "" || h.MaHD.Contains(kw) || h.MaPhong.Contains(kw) || h.MaPDP.Contains(kw) ||
                            (h.NhanVien != null && h.NhanVien.HoTen != null && h.NhanVien.HoTen.Contains(kw)) ||
                            (h.CTPhieuDatPhong != null && h.CTPhieuDatPhong.KhachHang != null &&
                             h.CTPhieuDatPhong.KhachHang.TenKH != null && h.CTPhieuDatPhong.KhachHang.TenKH.Contains(kw)))
                .OrderByDescending(h => h.MaHD)
                .ToListAsync();

            return list.Select(h => new HoaDonView
            {
                MaHD = h.MaHD,
                NgayLap = h.NgayLap ?? DateTime.Today,
                MaPhong = h.MaPhong,
                MaPDP = h.MaPDP,
                TenKH = h.CTPhieuDatPhong?.KhachHang?.TenKH ?? "",
                DonGia = h.DonGia ?? 0m,
                ThanhTien = h.ThanhTien ?? 0m,
                MaNV = h.MaNV,
                NhanVienLap = h.NhanVien?.HoTen ?? ""
            }).ToList();
        }

        public async Task<string> NextMaHDAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.HoaDons.Select(x => x.MaHD).ToListAsync(), "HD", 3);
        }

        public async Task<bool> ExistsHoaDonAsync(string maHD)
        {
            using var context = new QLKhachSanDbContext();
            return await context.HoaDons.AnyAsync(x => x.MaHD == maHD);
        }

        public async Task<bool> ExistsHoaDonForRoomBookingAsync(string maPhong, string maPDP, string? excludeMaHD = null)
        {
            string ex = excludeMaHD ?? "";
            using var context = new QLKhachSanDbContext();
            return await context.HoaDons.AnyAsync(x => x.MaPhong == maPhong && x.MaPDP == maPDP && x.MaHD != ex);
        }

        public record DuLieuHoaDon(DateTime NgayNhan, decimal DonGia, decimal TongDV,
            decimal DaThu, decimal DenBu, decimal TienCoc, bool DaNhan);

        public async Task<DuLieuHoaDon> DocHoaDonAsync(string phong, string pdp)
        {
            using var db = new QLKhachSanDbContext();
            return await DocHoaDonAsync(db, phong, pdp);
        }

        private static async Task<DuLieuHoaDon> DocHoaDonAsync(QLKhachSanDbContext db, string phong, string pdp)
        {
            var ct = await db.CTPhieuDatPhongs.Include(x => x.Phong).Include(x => x.PhieuDatPhong)
                .SingleOrDefaultAsync(x => x.MaPhong == phong && x.MaPDP == pdp)
                ?? throw new InvalidOperationException("Không tìm thấy phòng trong phiếu đặt.");
            var ngay = ct.PhieuDatPhong!.NgayNhanPhong ?? throw new InvalidOperationException("Thiếu ngày nhận phòng.");
            var nhan = ct.NgayNhanThucTe;
            var (tong, thu) = await DichVuSuDungRepository.TongAsync(db, ct.MaPhieuSD);
            var denBu = await db.PhieuDenBus.Where(x => x.MaPhong == phong && x.MaPDP == pdp)
                .SumAsync(x => x.ThanhTien ?? 0);
            // Chia cọc theo mã phòng, để kết quả không phụ thuộc thứ tự lập hay sửa hóa đơn.
            var rooms = await db.CTPhieuDatPhongs.Where(x => x.MaPDP == pdp)
                .OrderBy(x => x.MaPhong).Select(x => x.MaPhong).ToListAsync();
            var coc = ct.PhieuDatPhong.TienCoc ?? 0;
            var phanCoc = decimal.Floor(coc / rooms.Count);
            if (rooms[0] == ct.MaPhong) phanCoc += coc % rooms.Count;
            return new(nhan ?? ngay, ct.Phong!.DonGia ?? 0, tong, thu, denBu, phanCoc,
                nhan.HasValue && nhan.Value.Date <= DateTime.Today);
        }

        public async Task GhiHoaDonAsync(HoaDon m, bool them, Action<DuLieuHoaDon> kiemTra)
        {
            using var db = new QLKhachSanDbContext();
            using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            if (await db.HoaDons.AnyAsync(h => h.MaPhong == m.MaPhong && h.MaPDP == m.MaPDP &&
                (them || h.MaHD != m.MaHD)))
                throw new InvalidOperationException("Phòng này đã có hóa đơn.");
            kiemTra(await DocHoaDonAsync(db, m.MaPhong, m.MaPDP));
            if (them) db.HoaDons.Add(m);
            else
            {
                var row = await db.HoaDons.FindAsync(m.MaHD)
                    ?? throw new InvalidOperationException("Không tìm thấy hóa đơn.");
                if (row.MaPhong != m.MaPhong || row.MaPDP != m.MaPDP)
                    throw new InvalidOperationException("Không được chuyển hóa đơn sang phòng khác.");
                db.Entry(row).CurrentValues.SetValues(m);
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }

        public async Task DeleteHoaDonAsync(string maHD)
        {
            using var context = new QLKhachSanDbContext();
            using var tx = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            var db = await context.HoaDons.Include(h => h.CTPhieuDatPhong).ThenInclude(c => c!.PhieuDatPhong)
                .SingleOrDefaultAsync(h => h.MaHD == maHD);
            if (db == null) return;
            var p = db.CTPhieuDatPhong!.PhieuDatPhong!;
            if (await context.CTPhieuDatPhongs.AnyAsync(c => c.MaPhong == db.MaPhong && c.MaPDP != db.MaPDP &&
                !c.HoaDons.Any() && c.PhieuDatPhong!.NgayNhanPhong < p.NgayTraPhong &&
                c.PhieuDatPhong.NgayTraPhong > p.NgayNhanPhong))
                throw new InvalidOperationException("Xóa hóa đơn sẽ mở lại lịch trùng với phiếu khác.");
            context.HoaDons.Remove(db);
            await context.SaveChangesAsync();
            await tx.CommitAsync();
        }

        // -------------------- NHÂN VIÊN --------------------
        public async Task<List<NhanVienView>> SearchNhanVienAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.NhanViens
                .Include(n => n.HoaDons)
                .Where(n => kw == "" || n.MaNV.Contains(kw) ||
                            (n.HoTen != null && n.HoTen.Contains(kw)) ||
                            (n.SDT != null && n.SDT.Contains(kw)))
                .OrderBy(n => n.MaNV)
                .ToListAsync();

            return list.Select(n => new NhanVienView
            {
                MaNV = n.MaNV,
                HoTen = n.HoTen ?? "",
                SDT = n.SDT ?? "",
                SoHoaDonLap = n.HoaDons.Count
            }).ToList();
        }

        public async Task<List<LookupOption>> GetNhanVienLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.NhanViens.OrderBy(n => n.MaNV).ToListAsync();
            return list.Select(n => new LookupOption { Value = n.MaNV, Display = $"{n.MaNV} - {n.HoTen}" }).ToList();
        }

        public async Task<NhanVien?> AuthenticateAsync(string maNV, string sdt)
        {
            using var context = new QLKhachSanDbContext();
            return await context.NhanViens.FirstOrDefaultAsync(x => x.MaNV == maNV && x.SDT == sdt);
        }

        public async Task<string> NextMaNVAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.NhanViens.Select(x => x.MaNV).ToListAsync(), "NV", 2);
        }

        public async Task<bool> ExistsNhanVienAsync(string maNV)
        {
            using var context = new QLKhachSanDbContext();
            return await context.NhanViens.AnyAsync(x => x.MaNV == maNV);
        }

        public async Task<int> CountHoaDonByNVAsync(string maNV)
        {
            using var context = new QLKhachSanDbContext();
            return await context.HoaDons.CountAsync(x => x.MaNV == maNV);
        }

        public async Task AddNhanVienAsync(NhanVien m)
        {
            using var context = new QLKhachSanDbContext();
            context.NhanViens.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdateNhanVienAsync(NhanVien m)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.NhanViens.FindAsync(m.MaNV);
            if (db != null)
            {
                db.HoTen = m.HoTen;
                db.SDT = m.SDT;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteNhanVienAsync(string maNV)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.NhanViens.FindAsync(maNV);
            if (db != null) { context.NhanViens.Remove(db); await context.SaveChangesAsync(); }
        }
    }
}
