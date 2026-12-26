using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL.Repositories
{
    public class DichVuSuDungRepository
    {
        public async Task<List<DichVuView>> SearchDichVuAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.DichVus
                .Where(d => kw == "" || d.MaDV.Contains(kw) ||
                            (d.TenDV != null && d.TenDV.Contains(kw)) ||
                            (d.DVT != null && d.DVT.Contains(kw)))
                .OrderBy(d => d.MaDV)
                .ToListAsync();

            return list.Select(d => new DichVuView
            {
                MaDV = d.MaDV,
                TenDV = d.TenDV ?? "",
                DVT = d.DVT ?? "",
                DonGia = d.DonGia ?? 0m
            }).ToList();
        }

        public async Task<List<LookupOption>> GetDichVuLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.DichVus.OrderBy(d => d.MaDV).ToListAsync();
            return list.Select(d => new LookupOption
            {
                Value = d.MaDV,
                Display = d.ToString(),
                ExtraPrice = d.DonGia ?? 0m
            }).ToList();
        }

        public async Task<string> NextMaDVAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.DichVus.Select(x => x.MaDV).ToListAsync(), "DV", 2);
        }

        public async Task<bool> ExistsDichVuAsync(string maDV)
        {
            using var context = new QLKhachSanDbContext();
            return await context.DichVus.AnyAsync(x => x.MaDV == maDV);
        }

        public async Task<int> CountSuDungByDVAsync(string maDV)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuSuDungs.CountAsync(x => x.MaDV == maDV);
        }

        public async Task AddDichVuAsync(DichVu m)
        {
            using var context = new QLKhachSanDbContext();
            context.DichVus.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdateDichVuAsync(DichVu m)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.DichVus.FindAsync(m.MaDV);
            if (db != null)
            {
                db.TenDV = m.TenDV;
                db.DVT = m.DVT;
                db.DonGia = m.DonGia;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteDichVuAsync(string maDV)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.DichVus.FindAsync(maDV);
            if (db != null) { context.DichVus.Remove(db); await context.SaveChangesAsync(); }
        }

        // -------------------- PHIẾU SỬ DỤNG --------------------
        public async Task<List<PhieuSuDungView>> SearchPhieuSuDungAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuSuDungs
                .Include(p => p.CTPhieuSuDungs)
                .Include(p => p.PhieuThuDVs)
                .Include(p => p.CTPhieuDatPhongs).ThenInclude(ct => ct.KhachHang)
                .OrderByDescending(p => p.MaPhieuSD)
                .ToListAsync();

            return list
                .Select(p =>
                {
                    var ct = p.CTPhieuDatPhongs.FirstOrDefault();
                    return new PhieuSuDungView
                    {
                        MaPhieuSD = p.MaPhieuSD,
                        NgayLap = p.NgayLap ?? DateTime.Today,
                        SL = p.SL ?? 0,
                        MaPhong = ct?.MaPhong ?? "",
                        MaPDP = ct?.MaPDP ?? "",
                        TenKH = ct?.KhachHang?.TenKH ?? "",
                        TongTienDV = p.CTPhieuSuDungs.Sum(x => (x.SL ?? 0) * (x.DonGia ?? 0m)),
                        DaThu = p.PhieuThuDVs.Sum(x => x.ThanhTien ?? 0m)
                    };
                })
                .Where(v => kw == "" || v.MaPhieuSD.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.MaPhong.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.TenKH.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public async Task<List<LookupOption>> GetPhieuSuDungLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuSuDungs
                .Include(p => p.CTPhieuDatPhongs).ThenInclude(ct => ct.KhachHang)
                .OrderByDescending(p => p.MaPhieuSD)
                .ToListAsync();

            return list.Select(p =>
            {
                var ct = p.CTPhieuDatPhongs.FirstOrDefault();
                string extra = ct != null ? $" - Phòng {ct.MaPhong} ({ct.KhachHang?.TenKH})" : " (Chưa gán phòng)";
                return new LookupOption { Value = p.MaPhieuSD, Display = p.MaPhieuSD + extra };
            }).ToList();
        }

        public async Task<(decimal TongDV, decimal DaThu)> GetPhieuSuDungTotalsAsync(string maPSD)
        {
            using var context = new QLKhachSanDbContext();
            return await TongAsync(context, maPSD);
        }

        internal static async Task<(decimal TongDV, decimal DaThu)> TongAsync(QLKhachSanDbContext context, string maPSD)
        {
            decimal tong = await context.CTPhieuSuDungs
                .Where(x => x.MaPhieuSD == maPSD)
                .SumAsync(x => (decimal)(x.SL ?? 0) * (x.DonGia ?? 0m));
            decimal daThu = await context.PhieuThuDVs
                .Where(x => x.MaPhieuSD == maPSD)
                .SumAsync(x => x.ThanhTien ?? 0m);
            return (tong, daThu);
        }

        public async Task<string> NextMaPhieuSDAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.PhieuSuDungs.Select(x => x.MaPhieuSD).ToListAsync(), "PSD", 3);
        }

        public async Task<bool> ExistsPhieuSDAsync(string maPSD)
        {
            using var context = new QLKhachSanDbContext();
            return await context.PhieuSuDungs.AnyAsync(x => x.MaPhieuSD == maPSD);
        }

        public async Task<(int DatPhong, int ChiTiet, int PhieuThu)> CountPhieuSDReferencesAsync(string maPSD)
        {
            using var context = new QLKhachSanDbContext();
            int dp = await context.CTPhieuDatPhongs.CountAsync(x => x.MaPhieuSD == maPSD);
            int ct = await context.CTPhieuSuDungs.CountAsync(x => x.MaPhieuSD == maPSD);
            int pt = await context.PhieuThuDVs.CountAsync(x => x.MaPhieuSD == maPSD);
            return (dp, ct, pt);
        }

        public async Task AddPhieuSDAsync(PhieuSuDung m)
        {
            using var context = new QLKhachSanDbContext();
            context.PhieuSuDungs.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdatePhieuSDAsync(PhieuSuDung m)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.PhieuSuDungs.FindAsync(m.MaPhieuSD);
            if (db != null)
            {
                db.NgayLap = m.NgayLap;
                db.SL = m.SL;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeletePhieuSDAsync(string maPSD)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.PhieuSuDungs.FindAsync(maPSD);
            if (db != null) { context.PhieuSuDungs.Remove(db); await context.SaveChangesAsync(); }
        }

        // -------------------- CHI TIẾT SỬ DỤNG DỊCH VỤ (Transaction EF Core - Bài 6 mục 6.3.3) --------------------
        public async Task<List<CTPhieuSuDungView>> SearchCTPhieuSuDungAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.CTPhieuSuDungs
                .Include(ct => ct.DichVu)
                .Include(ct => ct.PhieuSuDung).ThenInclude(p => p!.CTPhieuDatPhongs).ThenInclude(d => d.KhachHang)
                .OrderByDescending(ct => ct.MaPhieuSD).ThenBy(ct => ct.MaDV)
                .ToListAsync();

            return list
                .Select(ct =>
                {
                    var dp = ct.PhieuSuDung?.CTPhieuDatPhongs.FirstOrDefault();
                    int sl = ct.SL ?? 0;
                    decimal gia = ct.DonGia ?? 0m;
                    return new CTPhieuSuDungView
                    {
                        MaPhieuSD = ct.MaPhieuSD,
                        MaPhong = dp?.MaPhong ?? "",
                        TenKH = dp?.KhachHang?.TenKH ?? "",
                        MaDV = ct.MaDV,
                        TenDV = ct.DichVu?.TenDV ?? "",
                        DVT = ct.DichVu?.DVT ?? "",
                        SL = sl,
                        DonGia = gia,
                        ThanhTien = sl * gia
                    };
                })
                .Where(v => kw == "" || v.MaPhieuSD.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.MaDV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.TenDV.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.MaPhong.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public async Task<bool> ExistsCTPhieuSDAsync(string maPSD, string maDV)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuSuDungs.AnyAsync(x => x.MaPhieuSD == maPSD && x.MaDV == maDV);
        }

        private static async Task SyncTongSoLuongAsync(QLKhachSanDbContext context, string maPSD)
        {
            await KiemTraThuAsync(context, maPSD);
            var phieu = await context.PhieuSuDungs.FindAsync(maPSD);
            if (phieu != null)
            {
                phieu.SL = await context.CTPhieuSuDungs
                    .Where(x => x.MaPhieuSD == maPSD)
                    .SumAsync(x => x.SL ?? 0);
                await context.SaveChangesAsync();
            }
        }

        private static async Task KiemTraThuAsync(QLKhachSanDbContext db, string maPSD)
        {
            if (await db.CTPhieuDatPhongs.AnyAsync(c => c.MaPhieuSD == maPSD && c.HoaDons.Any()))
                throw new InvalidOperationException("Phiếu dịch vụ đã thanh toán trên hóa đơn trả phòng.");
            var (tong, thu) = await TongAsync(db, maPSD);
            if (thu > tong)
                throw new InvalidOperationException($"Đã thu {thu:N0} đ, vượt tổng dịch vụ {tong:N0} đ.");
        }

        public async Task AddCTPhieuSDSyncAsync(CTPhieuSuDung m)
        {
            using var context = new QLKhachSanDbContext();
            using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                context.CTPhieuSuDungs.Add(m);
                await context.SaveChangesAsync();
                await SyncTongSoLuongAsync(context, m.MaPhieuSD);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateCTPhieuSDSyncAsync(string oldPSD, string oldDV, CTPhieuSuDung m)
        {
            using var context = new QLKhachSanDbContext();
            using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                var old = await context.CTPhieuSuDungs.FindAsync(oldPSD, oldDV);
                if (old != null)
                {
                    if (oldPSD == m.MaPhieuSD && oldDV == m.MaDV)
                    {
                        old.SL = m.SL;
                        old.DonGia = m.DonGia;
                        await context.SaveChangesAsync();
                    }
                    else
                    {
                        context.CTPhieuSuDungs.Remove(old);
                        await context.SaveChangesAsync();
                        context.CTPhieuSuDungs.Add(m);
                        await context.SaveChangesAsync();
                    }
                }
                await SyncTongSoLuongAsync(context, m.MaPhieuSD);
                if (oldPSD != m.MaPhieuSD)
                    await SyncTongSoLuongAsync(context, oldPSD);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteCTPhieuSDSyncAsync(string maPSD, string maDV)
        {
            using var context = new QLKhachSanDbContext();
            using var transaction = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            try
            {
                var db = await context.CTPhieuSuDungs.FindAsync(maPSD, maDV);
                if (db != null)
                {
                    context.CTPhieuSuDungs.Remove(db);
                    await context.SaveChangesAsync();
                    await SyncTongSoLuongAsync(context, maPSD);
                }
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // -------------------- PHIẾU THU DỊCH VỤ --------------------
        public async Task<List<PhieuThuDVView>> SearchPhieuThuDVAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuThuDVs
                .Include(p => p.PhieuSuDung).ThenInclude(s => s!.CTPhieuDatPhongs).ThenInclude(ct => ct.KhachHang)
                .OrderByDescending(p => p.MaPhieuThu)
                .ToListAsync();

            return list
                .Select(p =>
                {
                    var ct = p.PhieuSuDung?.CTPhieuDatPhongs.FirstOrDefault();
                    return new PhieuThuDVView
                    {
                        MaPhieuThu = p.MaPhieuThu,
                        NgayThu = p.NgayThu ?? DateTime.Today,
                        MaPhieuSD = p.MaPhieuSD,
                        MaPhong = ct?.MaPhong ?? "",
                        MaPDP = ct?.MaPDP ?? "",
                        TenKH = ct?.KhachHang?.TenKH ?? "",
                        ThanhTien = p.ThanhTien ?? 0m
                    };
                })
                .Where(v => kw == "" || v.MaPhieuThu.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.MaPhieuSD.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.MaPhong.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                            v.TenKH.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public async Task<string> NextMaPhieuThuAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.PhieuThuDVs.Select(x => x.MaPhieuThu).ToListAsync(), "PT", 3);
        }

        public async Task<bool> ExistsPhieuThuAsync(string maPT)
        {
            using var context = new QLKhachSanDbContext();
            return await context.PhieuThuDVs.AnyAsync(x => x.MaPhieuThu == maPT);
        }

        public Task AddPhieuThuAsync(PhieuThuDV m) => GhiPhieuThuAsync(m.MaPhieuThu, m, true);
        public Task UpdatePhieuThuAsync(PhieuThuDV m) => GhiPhieuThuAsync(m.MaPhieuThu, m, false);
        public Task DeletePhieuThuAsync(string maPT) => GhiPhieuThuAsync(maPT, null, false);

        private static async Task GhiPhieuThuAsync(string ma, PhieuThuDV? m, bool them)
        {
            using var db = new QLKhachSanDbContext();
            using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
            string? old = null;
            if (them) db.PhieuThuDVs.Add(m!);
            else
            {
                var row = await db.PhieuThuDVs.FindAsync(ma)
                    ?? throw new InvalidOperationException("Phiếu thu không còn tồn tại.");
                old = row.MaPhieuSD;
                if (m == null) db.Remove(row);
                else db.Entry(row).CurrentValues.SetValues(m);
            }
            await db.SaveChangesAsync();
            if (m != null) await KiemTraThuAsync(db, m.MaPhieuSD);
            if (old != null && old != m?.MaPhieuSD) await KiemTraThuAsync(db, old);
            await tx.CommitAsync();
        }
    }
}
