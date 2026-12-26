using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL.Repositories
{
    public class TienNghiLapDatRepository
    {
        public async Task<List<LoaiTNView>> SearchLoaiTNAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.LoaiTNs
                .Include(l => l.TienNghis)
                .Where(l => kw == "" || l.MaLoai.Contains(kw) || (l.TenLoai != null && l.TenLoai.Contains(kw)))
                .OrderBy(l => l.MaLoai)
                .ToListAsync();

            return list.Select(l => new LoaiTNView
            {
                MaLoai = l.MaLoai,
                TenLoai = l.TenLoai ?? "",
                SoTienNghi = l.TienNghis.Count
            }).ToList();
        }

        public async Task<List<LookupOption>> GetLoaiLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.LoaiTNs.OrderBy(l => l.MaLoai).ToListAsync();
            return list.Select(l => new LookupOption { Value = l.MaLoai, Display = l.ToString() }).ToList();
        }

        public async Task<string> NextMaLoaiAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.LoaiTNs.Select(x => x.MaLoai).ToListAsync(), "LTN", 2);
        }

        public async Task<bool> ExistsLoaiAsync(string maLoai)
        {
            using var context = new QLKhachSanDbContext();
            return await context.LoaiTNs.AnyAsync(x => x.MaLoai == maLoai);
        }

        public async Task<int> CountTienNghiByLoaiAsync(string maLoai)
        {
            using var context = new QLKhachSanDbContext();
            return await context.TienNghis.CountAsync(x => x.MaLoai == maLoai);
        }

        public async Task AddLoaiAsync(LoaiTN m)
        {
            using var context = new QLKhachSanDbContext();
            context.LoaiTNs.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdateLoaiAsync(LoaiTN m)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.LoaiTNs.FindAsync(m.MaLoai);
            if (db != null) { db.TenLoai = m.TenLoai; await context.SaveChangesAsync(); }
        }

        public async Task DeleteLoaiAsync(string maLoai)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.LoaiTNs.FindAsync(maLoai);
            if (db != null) { context.LoaiTNs.Remove(db); await context.SaveChangesAsync(); }
        }

        // -------------------- TIỆN NGHI --------------------
        public async Task<List<TienNghiView>> SearchTienNghiAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.TienNghis
                .Include(t => t.LoaiTN)
                .Where(t => kw == "" || t.MaTN.Contains(kw) ||
                            (t.TenTN != null && t.TenTN.Contains(kw)) ||
                            (t.LoaiTN != null && t.LoaiTN.TenLoai != null && t.LoaiTN.TenLoai.Contains(kw)))
                .OrderBy(t => t.STT).ThenBy(t => t.MaTN)
                .ToListAsync();

            return list.Select(t => new TienNghiView
            {
                MaTN = t.MaTN,
                TenTN = t.TenTN ?? "",
                STT = t.STT ?? 0,
                MaLoai = t.MaLoai,
                TenLoai = t.LoaiTN?.TenLoai ?? ""
            }).ToList();
        }

        public async Task<List<LookupOption>> GetTienNghiLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.TienNghis.OrderBy(t => t.STT).ThenBy(t => t.MaTN).ToListAsync();
            return list.Select(t => new LookupOption { Value = t.MaTN, Display = t.ToString() }).ToList();
        }

        public async Task<string> NextMaTNAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.TienNghis.Select(x => x.MaTN).ToListAsync(), "TN", 2);
        }

        public async Task<bool> ExistsTienNghiAsync(string maTN)
        {
            using var context = new QLKhachSanDbContext();
            return await context.TienNghis.AnyAsync(x => x.MaTN == maTN);
        }

        public async Task<int> CountCTPhieuLDByTNAsync(string maTN)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuLDs.CountAsync(x => x.MaTN == maTN);
        }

        public async Task AddTienNghiAsync(TienNghi m)
        {
            using var context = new QLKhachSanDbContext();
            context.TienNghis.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdateTienNghiAsync(TienNghi m)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.TienNghis.FindAsync(m.MaTN);
            if (db != null)
            {
                db.TenTN = m.TenTN;
                db.STT = m.STT;
                db.MaLoai = m.MaLoai;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteTienNghiAsync(string maTN)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.TienNghis.FindAsync(maTN);
            if (db != null) { context.TienNghis.Remove(db); await context.SaveChangesAsync(); }
        }

        // -------------------- PHIẾU LẮP ĐẶT --------------------
        public async Task<List<PhieuLapDatView>> SearchPhieuLapDatAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuLapDats
                .Include(p => p.Phong)
                .Include(p => p.CTPhieuLDs)
                .Where(p => kw == "" || p.MaPLD.Contains(kw) || p.MaPhong.Contains(kw) ||
                            (p.TrangThai != null && p.TrangThai.Contains(kw)))
                .OrderByDescending(p => p.MaPLD)
                .ToListAsync();

            return list.Select(p => new PhieuLapDatView
            {
                MaPLD = p.MaPLD,
                NgayLD = p.NgayLD ?? DateTime.Today,
                MaPhong = p.MaPhong,
                SoPhong = p.Phong?.SoPhong ?? "",
                TrangThai = p.TrangThai ?? "",
                SoTienNghi = p.CTPhieuLDs.Count
            }).ToList();
        }

        public async Task<List<LookupOption>> GetPhieuLapDatLookupAsync()
        {
            using var context = new QLKhachSanDbContext();
            var list = await context.PhieuLapDats.OrderByDescending(p => p.MaPLD).ToListAsync();
            return list.Select(p => new LookupOption { Value = p.MaPLD, Display = p.ToString() }).ToList();
        }

        public async Task<string> NextMaPLDAsync()
        {
            using var context = new QLKhachSanDbContext();
            return CodeGenerator.FormatNext(await context.PhieuLapDats.Select(x => x.MaPLD).ToListAsync(), "PLD", 3);
        }

        public async Task<bool> ExistsPhieuLDAsync(string maPLD)
        {
            using var context = new QLKhachSanDbContext();
            return await context.PhieuLapDats.AnyAsync(x => x.MaPLD == maPLD);
        }

        public async Task<int> CountCTByPhieuLDAsync(string maPLD)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuLDs.CountAsync(x => x.MaPLD == maPLD);
        }

        public async Task AddPhieuLDAsync(PhieuLapDat m)
        {
            using var context = new QLKhachSanDbContext();
            context.PhieuLapDats.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task UpdatePhieuLDAsync(PhieuLapDat m)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.PhieuLapDats.FindAsync(m.MaPLD);
            if (db != null)
            {
                db.NgayLD = m.NgayLD;
                db.TrangThai = m.TrangThai;
                db.MaPhong = m.MaPhong;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeletePhieuLDAsync(string maPLD)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.PhieuLapDats.FindAsync(maPLD);
            if (db != null) { context.PhieuLapDats.Remove(db); await context.SaveChangesAsync(); }
        }

        // -------------------- CHI TIẾT PHIẾU LẮP ĐẶT --------------------
        public async Task<List<CTPhieuLDView>> SearchCTPhieuLDAsync(string keyword)
        {
            string kw = (keyword ?? "").Trim();
            using var context = new QLKhachSanDbContext();
            var list = await context.CTPhieuLDs
                .Include(ct => ct.PhieuLapDat)
                .Include(ct => ct.TienNghi).ThenInclude(t => t!.LoaiTN)
                .Where(ct => kw == "" || ct.MaPLD.Contains(kw) || ct.MaTN.Contains(kw) ||
                             (ct.PhieuLapDat != null && ct.PhieuLapDat.MaPhong.Contains(kw)) ||
                             (ct.TienNghi != null && ct.TienNghi.TenTN != null && ct.TienNghi.TenTN.Contains(kw)))
                .OrderByDescending(ct => ct.MaPLD).ThenBy(ct => ct.MaTN)
                .ToListAsync();

            return list.Select(ct => new CTPhieuLDView
            {
                MaPLD = ct.MaPLD,
                MaPhong = ct.PhieuLapDat?.MaPhong ?? "",
                NgayLD = ct.PhieuLapDat?.NgayLD ?? DateTime.Today,
                MaTN = ct.MaTN,
                TenTN = ct.TienNghi?.TenTN ?? "",
                TenLoai = ct.TienNghi?.LoaiTN?.TenLoai ?? "",
                TrangThai = ct.PhieuLapDat?.TrangThai ?? ""
            }).ToList();
        }

        public async Task<bool> ExistsCTPhieuLDAsync(string maPLD, string maTN)
        {
            using var context = new QLKhachSanDbContext();
            return await context.CTPhieuLDs.AnyAsync(x => x.MaPLD == maPLD && x.MaTN == maTN);
        }

        public async Task AddCTPhieuLDAsync(CTPhieuLD m)
        {
            using var context = new QLKhachSanDbContext();
            context.CTPhieuLDs.Add(m);
            await context.SaveChangesAsync();
        }

        public async Task ReplaceCTPhieuLDAsync(string oldPLD, string oldTN, CTPhieuLD m)
        {
            using var context = new QLKhachSanDbContext();
            using var tran = await context.Database.BeginTransactionAsync();
            try
            {
                var oldEntity = await context.CTPhieuLDs.FindAsync(oldPLD, oldTN);
                if (oldEntity != null)
                {
                    context.CTPhieuLDs.Remove(oldEntity);
                    await context.SaveChangesAsync();
                }
                context.CTPhieuLDs.Add(m);
                await context.SaveChangesAsync();
                await tran.CommitAsync();
            }
            catch
            {
                await tran.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteCTPhieuLDAsync(string maPLD, string maTN)
        {
            using var context = new QLKhachSanDbContext();
            var db = await context.CTPhieuLDs.FindAsync(maPLD, maTN);
            if (db != null) { context.CTPhieuLDs.Remove(db); await context.SaveChangesAsync(); }
        }
    }
}
