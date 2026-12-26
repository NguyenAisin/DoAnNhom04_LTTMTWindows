using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Entities;

namespace QuanLyKhachSan.DAL.Repositories;

public record PhongTheoNgay(string MaPhong, string? SoPhong, string? KhuVuc, string TrangThai,
    string? MaPDP, string? TenKH, string? SDT, decimal DonGia, DateTime? NgayNhan, DateTime? NgayTra);

internal static class LuuTru
{
    internal static void KiemTraNgay(DateTime? nhan, DateTime? tra)
    {
        if (nhan == null || tra == null || tra.Value.Date <= nhan.Value.Date)
            throw new ArgumentException("Ngày trả phải sau ngày nhận ít nhất một ngày.");
    }

    internal static IQueryable<CTPhieuDatPhong> TrungLich(QLKhachSanDbContext db, DateTime tu, DateTime den)
        => db.CTPhieuDatPhongs.Where(c => !c.HoaDons.Any() &&
            c.PhieuDatPhong!.NgayNhanPhong < den && c.PhieuDatPhong.NgayTraPhong > tu);

    // Với lịch có hôm nay, giữ phòng quá hạn cho tới khi khách thực sự trả.
    internal static IQueryable<CTPhieuDatPhong> LichBan(QLKhachSanDbContext db, DateTime tu, DateTime den)
    {
        var lich = TrungLich(db, tu, den);
        if (tu > DateTime.Today || den <= DateTime.Today) return lich;
        var dangO = DangO(db, DateTime.Today);
        return lich.Union(dangO.Where(c => c.PhieuDatPhong!.NgayTraPhong < DateTime.Today));
    }

    internal static async Task KiemTraPhongAsync(QLKhachSanDbContext db, CTPhieuDatPhong m,
        string? oldPhong = null, string? oldPDP = null)
    {
        var p = await db.PhieuDatPhongs.FindAsync(m.MaPDP)
            ?? throw new InvalidOperationException("Không tìm thấy phiếu đặt.");
        KiemTraNgay(p.NgayNhanPhong, p.NgayTraPhong);
        if (await db.HoaDons.AnyAsync(h => h.MaPDP == m.MaPDP || h.MaPDP == oldPDP))
            throw new InvalidOperationException("Không thể thay đổi danh sách phòng sau khi lập hóa đơn.");
        var lich = LichBan(db, p.NgayNhanPhong!.Value.Date, p.NgayTraPhong!.Value.Date);
        if (await lich.AnyAsync(c => c.MaPhong == m.MaPhong && (c.MaPhong != oldPhong || c.MaPDP != oldPDP)))
            throw new InvalidOperationException($"Phòng {m.MaPhong} đã được đặt trong thời gian này.");
        if (await db.CTPhieuDatPhongs.AnyAsync(c => c.MaPhieuSD == m.MaPhieuSD &&
            (c.MaPhong != oldPhong || c.MaPDP != oldPDP)))
            throw new InvalidOperationException("Phiếu dịch vụ đã gắn với phòng khác.");
    }

    internal static async Task KiemTraChuaNhanAsync(QLKhachSanDbContext db, string pdp, string? phong = null)
    {
        if (await db.CTPhieuDatPhongs.AnyAsync(c => c.MaPDP == pdp &&
            (phong == null || c.MaPhong == phong) && c.NgayNhanThucTe != null))
            throw new InvalidOperationException("Không thể đổi hoặc xóa lịch đã nhận phòng.");
    }

    internal static string TrangThai(DateTime? nhan, DateTime? tra, DateTime ngay, bool daNhan)
    {
        if (nhan == null || tra == null) return "Thiếu ngày";
        if (nhan > ngay) return "Đã đặt trước";
        if (!daNhan) return tra <= ngay ? "Quá hạn nhận" : "Chờ nhận";
        if (tra < ngay) return "Quá hạn trả";
        return tra == ngay ? "Đến hạn trả" : "Đang lưu trú";
    }

    internal static IQueryable<CTPhieuDatPhong> DangO(QLKhachSanDbContext db, DateTime ngay)
        => db.CTPhieuDatPhongs.Where(c => c.NgayNhanThucTe <= ngay && !c.HoaDons.Any());
}

public partial class DatPhongThanhToanRepository
{
    public async Task CheckInAsync(string phong, string pdp)
    {
        using var db = new QLKhachSanDbContext();
        using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var ngay = DateTime.Today;
        var dangO = LuuTru.DangO(db, ngay);
        if (await dangO.AnyAsync(c => c.MaPhong == phong))
            throw new InvalidOperationException("Phòng vẫn có khách hoặc đã nhận.");
        if (!await LuuTru.TrungLich(db, ngay, ngay.AddDays(1)).AnyAsync(c => c.MaPhong == phong && c.MaPDP == pdp))
            throw new InvalidOperationException("Không có lịch đặt hợp lệ để nhận phòng hôm nay.");
        var ct = await db.CTPhieuDatPhongs.SingleAsync(c => c.MaPhong == phong && c.MaPDP == pdp);
        ct.NgayNhanThucTe = ngay;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
