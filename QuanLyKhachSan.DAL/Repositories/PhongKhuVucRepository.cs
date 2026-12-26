using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL.Repositories
{
    public class PhongKhuVucRepository
    {
        public async Task<List<KhuVucView>> SearchKhuVucAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.KhuVucs
                .Include(k => k.Phongs)
                .Where(k => kw == "" || k.MaKV.Contains(kw) || (k.TenKV != null && k.TenKV.Contains(kw)))
                .OrderBy(k => k.MaKV)
                .ToListAsync();

            return list.Select(k => new KhuVucView
            {
                MaKV = k.MaKV,
                TenKV = k.TenKV ?? "",
                SoPhong = k.Phongs.Count
            }).ToList();
        }

        public async Task<List<LookupOption>> GetKhuVucLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.KhuVucs.OrderBy(k => k.MaKV).ToListAsync();
            return list.Select(k => new LookupOption { Value = k.MaKV, Display = k.ToString() }).ToList();
        }

        public async Task<string> NextMaKVAsync()
        {
            using var context = new QLKhachSanDbContext();
            var codes = await context.KhuVucs.Select(x => x.MaKV).ToListAsync();
            return CodeGenerator.FormatNext(codes, "KV", 2);
        }

        public async Task<bool> ExistsKhuVucAsync(string maKV)
        {
            using var context = new QLKhachSanDbContext();
            return await context.KhuVucs.AnyAsync(x => x.MaKV == maKV);
        }

        public async Task<int> CountPhongByKhuVucAsync(string maKV)
        {
            using var context = new QLKhachSanDbContext();
            return await context.Phongs.CountAsync(x => x.MaKV == maKV);
        }

        public async Task AddKhuVucAsync(KhuVuc entity)
        {
            using var context = new QLKhachSanDbContext();
            context.KhuVucs.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task UpdateKhuVucAsync(KhuVuc entity)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.KhuVucs.FindAsync(entity.MaKV);
            if (db != null)
            {
                db.TenKV = entity.TenKV;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteKhuVucAsync(string maKV)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.KhuVucs.FindAsync(maKV);
            if (db != null)
            {
                context.KhuVucs.Remove(db);
                await context.SaveChangesAsync();
            }
        }

        // -------------------- PHÒNG --------------------
        public async Task<List<PhongView>> SearchPhongAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.Phongs
                .Include(p => p.KhuVuc)
                .Include(p => p.CTPhieuDatPhongs).ThenInclude(ct => ct.HoaDons)
                .Where(p => kw == "" || p.MaPhong.Contains(kw) ||
                            (p.SoPhong != null && p.SoPhong.Contains(kw)) ||
                            (p.KhuVuc != null && p.KhuVuc.TenKV != null && p.KhuVuc.TenKV.Contains(kw)))
                .OrderBy(p => p.MaPhong)
                .ToListAsync();

            return list.Select(p => new PhongView
            {
                MaPhong = p.MaPhong,
                SoPhong = p.SoPhong ?? "",
                SoNguoiO = p.SoNguoiO ?? 0,
                DonGia = p.DonGia ?? 0m,
                MaKV = p.MaKV,
                TenKV = p.KhuVuc?.TenKV ?? "",
                TrangThai = p.CTPhieuDatPhongs.Any(ct => !ct.HoaDons.Any()) ? "Đang có khách" : "Trống"
            }).ToList();
        }

        public async Task<List<LookupOption>> GetPhongLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.Phongs.OrderBy(p => p.MaPhong).ToListAsync();
            return list.Select(p => new LookupOption
            {
                Value = p.MaPhong,
                Display = p.ToString(),
                ExtraPrice = p.DonGia ?? 0m
            }).ToList();
        }

        public async Task<List<LookupOption>> GetAvailablePhongLookupAsync(DateTime nhan, DateTime tra, string? includePhong = null)
        {
            using var context = new QLKhachSanDbContext();
            LuuTru.KiemTraNgay(nhan, tra);
            var busy = (LuuTru.LichBan(context, nhan.Date, tra.Date)).Select(c => c.MaPhong);
            var list = await context.Phongs.AsNoTracking().Include(p => p.KhuVuc)
                .Where(p => p.MaPhong == includePhong || !busy.Contains(p.MaPhong))
                .OrderBy(p => p.MaPhong).ToListAsync();
            return list
                .Select(p => new LookupOption
                {
                    Value = p.MaPhong,
                    Display = $"{p.MaPhong} - Phòng {p.SoPhong} - {p.KhuVuc?.TenKV} ({(p.DonGia ?? 0):N0} đ)",
                    ExtraPrice = p.DonGia ?? 0m
                })
                .ToList();
        }

        public async Task<string> NextMaPhongAsync()
        {
            using var context = new QLKhachSanDbContext();
            var codes = await context.Phongs.Select(x => x.MaPhong).ToListAsync();
            return CodeGenerator.FormatNext(codes, "P", 3);
        }

        public async Task<bool> ExistsPhongAsync(string maPhong)
        {
            using var context = new QLKhachSanDbContext();
            return await context.Phongs.AnyAsync(x => x.MaPhong == maPhong);
        }

        public async Task<(int LapDat, int DatPhong)> CountPhongReferencesAsync(string maPhong)
        {
            using var context = new QLKhachSanDbContext();
            int ld = await context.PhieuLapDats.CountAsync(x => x.MaPhong == maPhong);
            int dp = await context.CTPhieuDatPhongs.CountAsync(x => x.MaPhong == maPhong);
            return (ld, dp);
        }

        public async Task AddPhongAsync(Phong entity)
        {
            using var context = new QLKhachSanDbContext();
            context.Phongs.Add(entity);
            await context.SaveChangesAsync();
        }

        public async Task UpdatePhongAsync(Phong entity)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.Phongs.FindAsync(entity.MaPhong);
            if (db != null)
            {
                db.SoPhong = entity.SoPhong;
                db.SoNguoiO = entity.SoNguoiO;
                db.DonGia = entity.DonGia;
                db.MaKV = entity.MaKV;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeletePhongAsync(string maPhong)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.Phongs.FindAsync(maPhong);
            if (db != null)
            {
                context.Phongs.Remove(db);
                await context.SaveChangesAsync();
            }
        }
    }
}
