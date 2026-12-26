using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Entities;

namespace QuanLyKhachSan.DAL.Data;

internal static class DataSeeder
{
    // Dữ liệu demo được ghi trong một giao dịch, chỉ khi tất cả bảng đều trống.
    internal static async Task SeedAsync(QLKhachSanDbContext db)
    {
        using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        if (await db.Set<NhanVien>().AnyAsync() ||
            await db.Set<KhuVuc>().AnyAsync() ||
            await db.Set<Phong>().AnyAsync() ||
            await db.Set<LoaiTN>().AnyAsync() ||
            await db.Set<TienNghi>().AnyAsync() ||
            await db.Set<PhieuLapDat>().AnyAsync() ||
            await db.Set<CTPhieuLD>().AnyAsync() ||
            await db.Set<DichVu>().AnyAsync() ||
            await db.Set<KhachHang>().AnyAsync() ||
            await db.Set<PhieuDatPhong>().AnyAsync() ||
            await db.Set<PhieuSuDung>().AnyAsync() ||
            await db.Set<CTPhieuDatPhong>().AnyAsync() ||
            await db.Set<CTPhieuSuDung>().AnyAsync() ||
            await db.Set<PhieuThuDV>().AnyAsync() ||
            await db.Set<HoaDon>().AnyAsync() ||
            await db.Set<PhieuDenBu>().AnyAsync()) return;

        var today = DateTime.Today;
        db.AddRange(
            new KhuVuc { MaKV = "KV01", TenKV = "Tầng 2-3 - Khu Phòng Superior" },
            new KhuVuc { MaKV = "KV02", TenKV = "Tầng 4-5 - Khu Phòng Deluxe (45m2)" },
            new KhuVuc { MaKV = "KV03", TenKV = "Tầng 6-7 - Khu Phòng Deluxe Twin (65m2)" },
            new KhuVuc { MaKV = "KV04", TenKV = "Tầng 8 - Khu Buồng Đặc Biệt (Suite)" });

        db.AddRange(
            new Phong { MaPhong = "P201", SoPhong = "201", SoNguoiO = 2, DonGia = 500000, MaKV = "KV01" },
            new Phong { MaPhong = "P202", SoPhong = "202", SoNguoiO = 2, DonGia = 500000, MaKV = "KV01" },
            new Phong { MaPhong = "P301", SoPhong = "301", SoNguoiO = 2, DonGia = 500000, MaKV = "KV01" },
            new Phong { MaPhong = "P401", SoPhong = "401", SoNguoiO = 2, DonGia = 600000, MaKV = "KV02" },
            new Phong { MaPhong = "P501", SoPhong = "501", SoNguoiO = 2, DonGia = 600000, MaKV = "KV02" },
            new Phong { MaPhong = "P601", SoPhong = "601", SoNguoiO = 4, DonGia = 800000, MaKV = "KV03" },
            new Phong { MaPhong = "P701", SoPhong = "701", SoNguoiO = 4, DonGia = 800000, MaKV = "KV03" },
            new Phong { MaPhong = "P801", SoPhong = "801", SoNguoiO = 2, DonGia = 1200000, MaKV = "KV04" },
            new Phong { MaPhong = "P802", SoPhong = "802", SoNguoiO = 4, DonGia = 1500000, MaKV = "KV04" });

        db.AddRange(
            new LoaiTN { MaLoai = "LTN01", TenLoai = "Thiết bị điện tử - điện lạnh" },
            new LoaiTN { MaLoai = "LTN02", TenLoai = "Nội thất buồng ngủ" },
            new LoaiTN { MaLoai = "LTN03", TenLoai = "Thiết bị phòng vệ sinh khép kín" },
            new LoaiTN { MaLoai = "LTN04", TenLoai = "Thiết bị an toàn - an ninh" });

        db.AddRange(
            new TienNghi { MaTN = "TN01", TenTN = "Tivi truyền hình cáp/vệ tinh", STT = 1, MaLoai = "LTN01" },
            new TienNghi { MaTN = "TN02", TenTN = "Máy điều hòa nhiệt độ", STT = 2, MaLoai = "LTN01" },
            new TienNghi { MaTN = "TN03", TenTN = "Tủ lạnh nhỏ / Minibar", STT = 3, MaLoai = "LTN01" },
            new TienNghi { MaTN = "TN04", TenTN = "Ấm đun nước siêu tốc", STT = 4, MaLoai = "LTN01" },
            new TienNghi { MaTN = "TN05", TenTN = "Giường ngủ kèm đệm, ga, gối", STT = 5, MaLoai = "LTN02" },
            new TienNghi { MaTN = "TN06", TenTN = "Bàn làm việc & đèn chiếu sáng", STT = 6, MaLoai = "LTN02" },
            new TienNghi { MaTN = "TN07", TenTN = "Tủ quần áo & giá để hành lý", STT = 7, MaLoai = "LTN02" },
            new TienNghi { MaTN = "TN08", TenTN = "Bồn tắm & hệ thống nước nóng 24h", STT = 8, MaLoai = "LTN03" },
            new TienNghi { MaTN = "TN09", TenTN = "Máy sấy tóc phòng tắm", STT = 9, MaLoai = "LTN03" },
            new TienNghi { MaTN = "TN10", TenTN = "Két an toàn & báo khói PCCC", STT = 10, MaLoai = "LTN04" });

        db.AddRange(
            new PhieuLapDat { MaPLD = "PLD001", NgayLD = new DateTime(2026, 1, 10), TrangThai = "Hoàn tất lắp đặt", MaPhong = "P201" },
            new PhieuLapDat { MaPLD = "PLD002", NgayLD = new DateTime(2026, 1, 12), TrangThai = "Hoàn tất lắp đặt", MaPhong = "P401" },
            new PhieuLapDat { MaPLD = "PLD003", NgayLD = new DateTime(2026, 1, 15), TrangThai = "Hoàn tất lắp đặt", MaPhong = "P601" },
            new PhieuLapDat { MaPLD = "PLD004", NgayLD = new DateTime(2026, 2, 5), TrangThai = "Hoàn tất lắp đặt", MaPhong = "P801" });

        db.AddRange(
            new CTPhieuLD { MaPLD = "PLD001", MaTN = "TN01" },
            new CTPhieuLD { MaPLD = "PLD001", MaTN = "TN02" },
            new CTPhieuLD { MaPLD = "PLD001", MaTN = "TN03" },
            new CTPhieuLD { MaPLD = "PLD001", MaTN = "TN05" },
            new CTPhieuLD { MaPLD = "PLD001", MaTN = "TN06" },
            new CTPhieuLD { MaPLD = "PLD002", MaTN = "TN01" },
            new CTPhieuLD { MaPLD = "PLD002", MaTN = "TN02" },
            new CTPhieuLD { MaPLD = "PLD002", MaTN = "TN03" },
            new CTPhieuLD { MaPLD = "PLD002", MaTN = "TN04" },
            new CTPhieuLD { MaPLD = "PLD002", MaTN = "TN05" },
            new CTPhieuLD { MaPLD = "PLD002", MaTN = "TN08" },
            new CTPhieuLD { MaPLD = "PLD003", MaTN = "TN01" },
            new CTPhieuLD { MaPLD = "PLD003", MaTN = "TN02" },
            new CTPhieuLD { MaPLD = "PLD003", MaTN = "TN03" },
            new CTPhieuLD { MaPLD = "PLD003", MaTN = "TN05" },
            new CTPhieuLD { MaPLD = "PLD003", MaTN = "TN07" },
            new CTPhieuLD { MaPLD = "PLD003", MaTN = "TN08" },
            new CTPhieuLD { MaPLD = "PLD003", MaTN = "TN09" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN01" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN02" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN03" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN04" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN05" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN08" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN09" },
            new CTPhieuLD { MaPLD = "PLD004", MaTN = "TN10" });

        db.AddRange(
            new DichVu { MaDV = "DV01", TenDV = "Nước suối đóng chai Minibar 500ml", DVT = "Chai", DonGia = 15000 },
            new DichVu { MaDV = "DV02", TenDV = "Nước giải khát có ga Minibar", DVT = "Lon", DonGia = 30000 },
            new DichVu { MaDV = "DV03", TenDV = "Dịch vụ giặt là (Laundry Service)", DVT = "Kg", DonGia = 40000 },
            new DichVu { MaDV = "DV04", TenDV = "Giặt khô - là hơi trang phục", DVT = "Bộ", DonGia = 80000 },
            new DichVu { MaDV = "DV05", TenDV = "Phục vụ điểm tâm tại buồng", DVT = "Suất", DonGia = 90000 },
            new DichVu { MaDV = "DV06", TenDV = "Xe đưa đón sân bay (1 chiều)", DVT = "Lượt", DonGia = 300000 });

        db.AddRange(
            new KhachHang { MaKH = "KH001", TenKH = "Nguyễn Văn An", SDT = "0912345678" },
            new KhachHang { MaKH = "KH002", TenKH = "Trần Thị Bích Ngọc", SDT = "0987654321" },
            new KhachHang { MaKH = "KH003", TenKH = "Lê Hoàng Cường", SDT = "0909111222" },
            new KhachHang { MaKH = "KH004", TenKH = "Phạm Minh Duy", SDT = "0933444555" },
            new KhachHang { MaKH = "KH005", TenKH = "Võ Thanh Hương", SDT = "0977888999" });

        db.AddRange(
            new NhanVien { MaNV = "NV01", HoTen = "Nguyễn Quản Trị", SDT = "0901000001" },
            new NhanVien { MaNV = "NV02", HoTen = "Trần Lễ Tân Ngọc Hà", SDT = "0901000002" },
            new NhanVien { MaNV = "NV03", HoTen = "Lê Thu Ngân Minh", SDT = "0901000003" });

        db.AddRange(
            new PhieuDatPhong { MaPDP = "PDP001", SoPDP = 1, NgayNhanPhong = today.AddDays(-4), NgayTraPhong = today.AddDays(-2), TienCoc = 200000 });

        db.AddRange(
            new PhieuSuDung { MaPhieuSD = "PSD001", NgayLap = today.AddDays(-4), SL = 3 });

        db.AddRange(
            new CTPhieuDatPhong { MaPhong = "P202", MaPDP = "PDP001", MaKH = "KH001", MaPhieuSD = "PSD001", NgayNhanThucTe = today.AddDays(-4) });

        db.AddRange(
            new CTPhieuSuDung { MaPhieuSD = "PSD001", MaDV = "DV01", SL = 2, DonGia = 15000 },
            new CTPhieuSuDung { MaPhieuSD = "PSD001", MaDV = "DV05", SL = 1, DonGia = 90000 });

        db.AddRange(
            new PhieuThuDV { MaPhieuThu = "PT001", NgayThu = today.AddDays(-3), ThanhTien = 30000, MaPhieuSD = "PSD001" });

        db.AddRange(
            new HoaDon { MaHD = "HD001", NgayLap = today.AddDays(-2), DonGia = 500000, ThanhTien = 890000, MaNV = "NV01", MaPhong = "P202", MaPDP = "PDP001" });

        db.AddRange(
            new PhieuDatPhong { MaPDP = "PDP002", SoPDP = 2, NgayNhanPhong = today.AddDays(-2), NgayTraPhong = today.AddDays(1), TienCoc = 500000 });

        db.AddRange(
            new PhieuSuDung { MaPhieuSD = "PSD002", NgayLap = today.AddDays(-2), SL = 3 },
            new PhieuSuDung { MaPhieuSD = "PSD003", NgayLap = today.AddDays(-2), SL = 1 });

        db.AddRange(
            new CTPhieuDatPhong { MaPhong = "P401", MaPDP = "PDP002", MaKH = "KH002", MaPhieuSD = "PSD002", NgayNhanThucTe = today.AddDays(-2) },
            new CTPhieuDatPhong { MaPhong = "P601", MaPDP = "PDP002", MaKH = "KH003", MaPhieuSD = "PSD003", NgayNhanThucTe = today.AddDays(-2) });

        db.AddRange(
            new CTPhieuSuDung { MaPhieuSD = "PSD002", MaDV = "DV02", SL = 2, DonGia = 30000 },
            new CTPhieuSuDung { MaPhieuSD = "PSD002", MaDV = "DV03", SL = 1, DonGia = 40000 },
            new CTPhieuSuDung { MaPhieuSD = "PSD003", MaDV = "DV06", SL = 1, DonGia = 300000 });

        db.AddRange(
            new PhieuDenBu { MaPDB = "PDB001", NgayLap = today.AddDays(-1), ThanhTien = 100000, MaPhong = "P401", MaPDP = "PDP002" });

        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
