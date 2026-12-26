using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.DAL;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;


// Chỉ tạo và dọn CSDL thử mới có tên ngẫu nhiên, không dùng cấu hình WinForms.
var name = "QLKS_Test_" + Guid.NewGuid().ToString("N");
var config = DatabaseConfig.ConfigFilePath;
using var master = new SqlConnection(@"Server=.\SQLEXPRESS;Database=master;Integrated Security=True;TrustServerCertificate=True");
await master.OpenAsync();
async Task Sql(string sql) => await new SqlCommand(sql, master).ExecuteNonQueryAsync();
int passed = 0;
void Check(bool ok, string label)
{
    if (!ok) throw new Exception("FAIL " + label);
    Console.WriteLine($"OK {++passed} {label}");
}
async Task Reject(Func<Task> act, string expected)
{
    try { await act(); }
    catch (Exception e) when ((e is InvalidOperationException or ArgumentException) && e.Message.Contains(expected))
    {
        Check(true, expected);
        return;
    }
    throw new Exception("Chưa chặn " + expected);
}
bool created = false;
try
{
    using (var file = new FileStream(config, FileMode.CreateNew))
    {
        created = true;
        using var writer = new StreamWriter(file);
        writer.Write($"<DatabaseConfig><UseCustomConfig>true</UseCustomConfig><Server>.\\SQLEXPRESS</Server><Database>{name}</Database></DatabaseConfig>");
    }
    using var db = new QLKhachSanDbContext();
    if (db.Database.GetDbConnection().Database != name) throw new Exception("Sai DB test");
    var connection = new ConnectionService();
    var init = await connection.InitializeAsync();
    Check(init.Ok, init.Message);
    Check((await db.Database.GetAppliedMigrationsAsync()).Count()==2 && !db.Database.HasPendingModelChanges(), "Migration và snapshot");
    Check(await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.tables WHERE is_ms_shipped=0 AND name <> '__EFMigrationsHistory'").SingleAsync()==16, "16 bảng");
    Check(await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.foreign_keys WHERE is_disabled=0").SingleAsync()==15,"15 khóa ngoại");
    Check(await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.check_constraints WHERE is_disabled=0").SingleAsync()==9,"9 CHECK");
    Check(await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.indexes WHERE name='IX_HoaDon_MaPhong_MaPDP' AND is_unique=1").SingleAsync()==1,"Khóa duy nhất hóa đơn");
    Check(await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.partitions WHERE index_id IN (0,1) AND rows > 0 AND OBJECT_NAME(object_id) <> '__EFMigrationsHistory' AND object_id IN (SELECT object_id FROM sys.tables WHERE is_ms_shipped=0)").SingleAsync()==16,"16 bảng có dữ liệu");
    await new AuthService().LoginAsync("NV01","0901000001");
    Check(AppSession.IsLoggedIn,"Đăng nhập");
    db.KhachHangs.Add(new KhachHang { MaKH="KHTEST", TenKH="Giữ lại", SDT="0987654321" });
    await db.SaveChangesAsync();
    var again = await connection.InitializeAsync();
    Check(again.Ok && await db.KhachHangs.CountAsync()==6 && await db.KhachHangs.AnyAsync(k=>k.MaKH=="KHTEST"),"Khởi động lại giữ dữ liệu");
    var offline = await connection.InitializeAsync(new DatabaseConfig { Server=@"localhost,1",Database=name });
    Check(!offline.Ok,"Máy chủ không khả dụng");
    var booking = new DatPhongThanhToanService();
    var dashboard = new DashboardService();
    var rooms = new PhongKhuVucService();
    var services = new DichVuSuDungService();
    var today = DateTime.Today;
    Task Book(string id, int start, int end, bool add = true) =>
        booking.SavePhieuDatPhongAsync(new PhieuDatPhong {MaPDP=id, NgayNhanPhong=today.AddDays(start),
            NgayTraPhong=today.AddDays(end), TienCoc=700000}, add);
    Task Assign(string id) => booking.SaveCTPhieuDatPhongAsync(new CTPhieuDatPhong
        {MaPDP=id, MaPhong="P201", MaKH="KH001", MaPhieuSD=""},true,true,today);
    Check((await dashboard.GetStatsAsync()).PhongDangO == 2, "CSDL gốc");
    await Reject(()=>Book("BAD",1,1),"Ngày trả");
    await Book("F",2,5);
    await Assign("F");
    Check((await dashboard.GetActiveRoomsAsync()).Count == 2, "Loại lịch tương lai");
    Check((await dashboard.GetSoDoPhongAsync()).Single(x=>x.MaPhong=="P201").TrangThai=="Đã đặt trước","Sơ đồ phòng");
    await Book("G",3,6);
    int count = await db.PhieuSuDungs.CountAsync();
    await Reject(()=>Assign("G"),"đã được đặt");
    Check(await db.PhieuSuDungs.CountAsync()==count, "Rollback phiếu dịch vụ");
    await Book("G",0,2,false);
    Check((await rooms.GetAvailablePhongLookupAsync(today,today.AddDays(2))).Any(x=>x.Value=="P201"),"Hai lịch liền kề");
    await Assign("G");
    await Reject(()=>Book("G",0,3,false),"trùng");
    Check(!(await rooms.GetAvailablePhongLookupAsync(today,today.AddDays(1))).Any(x=>x.Value=="P201"),"Lọc phòng bận");
    await booking.CheckInAsync("P201","G");
    Check((await dashboard.GetActiveRoomsAsync()).Count==3,"Nâng cấp giữ khách đang ở");
    await Reject(()=>booking.CheckInAsync("P201","F"),"vẫn có khách");
    await Book("H",-1,1);
    await booking.SaveCTPhieuDatPhongAsync(new CTPhieuDatPhong
        {MaPDP="H",MaPhong="P202",MaKH="KH001",MaPhieuSD=""},true,true,today);
    Check((await dashboard.GetSoDoPhongAsync()).Single(x=>x.MaPhong=="P202").TrangThai=="Chờ nhận","Chờ nhận");
    await booking.CheckInAsync("P202","H");
    await Reject(()=>booking.CheckInAsync("P202","H"),"đã nhận");
    Check((await dashboard.GetActiveRoomsAsync()).Single(x=>x.MaPhong=="P202").NgayNhan==today,"Ngày nhận thực tế");
    await Reject(()=>Book("H",0,3,false),"đã nhận phòng");
    var view = await booking.XemHoaDonAsync("P202","H",today);
    Check(view.TienHoan==200000 && view.ThanhTienGoiY==0 && view.SoNgay==1,"Hoàn cọc");
    var invoice = new HoaDon {MaHD="HDX", MaPhong="P202", MaPDP="H", DonGia=500000, ThanhTien=1, MaNV="NV01", NgayLap=today};
    await Reject(()=>booking.CheckOutAsync(invoice),"tính lại");
    invoice.ThanhTien=0;
    await booking.CheckOutAsync(invoice);
    invoice.MaHD="HDY";
    await Reject(()=>booking.CheckOutAsync(invoice),"đã có hóa đơn");
    Check((await dashboard.GetStatsAsync()).PhongDangO==3,"Trả phòng");
    Check(DichVuSuDungService.TinhTienDichVu(3,30000)==90000, "Xem trước tiền dịch vụ");
    var detail = new CTPhieuSuDung {MaPhieuSD="PSD002",MaDV="DV02",SL=3,DonGia=30000};
    await services.SaveCTPhieuSuDungAsync(detail,false,"PSD002","DV02");
    Check((await services.GetPhieuSuDungTotalsAsync("PSD002")).TongDV==130000 &&
        (await db.PhieuSuDungs.AsNoTracking().SingleAsync(x=>x.MaPhieuSD=="PSD002")).SL==4,"Tính lại số lượng và tổng tiền");
    detail.SL=0;
    await Reject(()=>services.SaveCTPhieuSuDungAsync(detail,false,"PSD002","DV02"),"Số lượng");
    detail.SL=2;
    await services.SaveCTPhieuSuDungAsync(detail,false,"PSD002","DV02");
    var pt = new PhieuThuDV {MaPhieuThu="PTX",MaPhieuSD="PSD002",NgayThu=today,ThanhTien=60000};
    await services.SavePhieuThuDVAsync(pt,true);
    pt.ThanhTien=80000;
    await services.SavePhieuThuDVAsync(pt,false);
    pt.ThanhTien=100001;
    await Reject(()=>services.SavePhieuThuDVAsync(pt,false),"vượt tổng");
    await Reject(()=>services.DeleteCTPhieuSuDungAsync("PSD002","DV02"),"vượt tổng");
    Check(await services.GetPhieuSuDungTotalsAsync("PSD002")== (100000m,80000m),"Rollback dịch vụ");
    var preview = await booking.XemHoaDonAsync("P401","PDP002",today);
    Check(preview.TienCocTru==250000 && preview.TienDenBu==100000 && preview.DichVuChuaThu==20000 && preview.ThanhTienGoiY==1070000,"Hóa đơn nhiều phòng");
    var hd = new HoaDon {MaHD="HDZ", MaPhong="P401", MaPDP="PDP002", DonGia=600000, ThanhTien=1070000, MaNV="NV01", NgayLap=today};
    await booking.CheckOutAsync(hd);
    await booking.SaveHoaDonAsync(hd,false);
    await Reject(()=>services.DeletePhieuThuDVAsync("PTX"),"đã thanh toán");
    Check((await dashboard.GetDoanhThuAsync(today,today)).Single().Tong==1150000,"Tiền thu hôm nay");
    Check((await dashboard.GetDoanhThuAsync(today.AddMonths(-2),today)).Count==3,"Các tháng trống");
    await Reject(()=>dashboard.GetDoanhThuAsync(today,today.AddDays(-1)),"Khoảng ngày");
    await Reject(()=>booking.DeletePhieuDenBuAsync("PDB001"),"sau thanh toán");
    Check((await booking.GetCTDatPhongLookupAsync(true)).All(x=>x.ExtraCode2!="F"),"Không gợi ý thanh toán đặt trước");
    await Book("K",6,8);
    await Book("L",6,8);
    async Task<bool> TryAssign(string id)
    {
        try { await Assign(id); return true; }
        catch (InvalidOperationException e) when (e.Message.Contains("đã được đặt")) { return false; }
    }
    var attempts = await Task.WhenAll(TryAssign("K"),TryAssign("L"));
    Check(attempts.Count(x=>x)==1,"Hai giao dịch đặt cùng phòng");
    await db.Database.ExecuteSqlRawAsync("UPDATE PhieuDatPhong SET NgayTraPhong=DATEADD(day,-1,CAST(GETDATE() AS date)) WHERE MaPDP='PDP002'");
    Check((await dashboard.GetSoDoPhongAsync()).Single(x=>x.MaPhong=="P601").TrangThai=="Quá hạn trả","Khách quá hạn");
    Check(!(await rooms.GetAvailablePhongLookupAsync(today,today.AddDays(1))).Any(x=>x.Value=="P601"),"Không giao phòng quá hạn");
    var createdId = await booking.DatNhanhAsync("P202", "KH001",today.AddDays(10),today.AddDays(12),250000);
    Check(await db.CTPhieuDatPhongs.AnyAsync(x=>x.MaPDP==createdId && x.PhieuSuDung!=null),"Đặt nhanh kèm dịch vụ");
    var before = await db.PhieuDatPhongs.CountAsync();
    await Reject(()=>booking.DatNhanhAsync("P202","KH001",today.AddDays(10),today.AddDays(13),0),"đã được đặt");
    Check(before==await db.PhieuDatPhongs.CountAsync(),"Không để lại phiếu đặt rỗng");
    Console.WriteLine($"PASS {passed}");
}
finally
{
    if (created) File.Delete(config);
    SqlConnection.ClearAllPools();
    await Sql($"DROP DATABASE IF EXISTS [{name}]");
}
