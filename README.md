# Quản lý khách sạn · Nhóm 04

**Đồ án cuối kỳ môn Lập trình trên môi trường Windows**  
Trường Đại học Công nghệ TP.HCM (HUTECH)

Ứng dụng WinForms hỗ trợ lễ tân từ lúc khách đặt phòng đến khi thanh toán. Nhân viên có thể tìm phòng theo ngày, ghi nhận dịch vụ trong thời gian lưu trú và đối chiếu số tiền cần thu khi khách trả phòng.

![Tổng quan hoạt động khách sạn trên dữ liệu mẫu](docs/dashboard.png)

## Chạy ứng dụng

Cần Windows, Visual Studio có workload **.NET desktop development**, .NET 8 SDK và SQL Server. Cấu hình mẫu dùng Windows Authentication với SQL Server Express tại `.\SQLEXPRESS`.

1. Lấy đúng nhánh chứa bài nộp bằng lệnh dưới đây.

   ```powershell
   git clone --branch main https://github.com/NguyenAisin/DoAnNhom04_LTTMTWindows.git
   ```

2. Mở [QuanLyKhachSan.sln](QuanLyKhachSan.sln), khôi phục các gói NuGet và chọn **QuanLyKhachSan.UI** làm Startup Project.
3. Nếu dùng máy chủ khác hoặc muốn đặt tên database riêng, sao chép [DatabaseConfig.example.xml](QuanLyKhachSan.UI/DatabaseConfig.example.xml) thành `DatabaseConfig.xml` trong cùng thư mục rồi sửa `Server` và `Database`. File cấu hình cá nhân được Git bỏ qua.
4. Nhấn **F5**. Tài khoản SQL cần quyền tạo database hoặc cập nhật cấu trúc. Ứng dụng tự áp dụng Migration và nạp dữ liệu mẫu khi cả 16 bảng đều trống. Không cần chạy script SQL.
5. Đăng nhập trên dữ liệu mẫu bằng mã nhân viên **NV01** và mật khẩu **0901000001**. Đồ án dùng số điện thoại giả lập làm mật khẩu để minh họa đăng nhập.

> Nên chọn một tên database mới khi trình diễn. Nếu đã có database `QLKhachSan`, hãy sao lưu trước khi mở vì ứng dụng có thể nâng cấp cấu trúc ngay lúc khởi động.

## Quy trình trình diễn

![Sơ đồ phòng theo khu vực và tình trạng lưu trú](docs/rooms.png)

| Bước | Thao tác | Kết quả |
|---|---|---|
| 1 | Mở **Sơ đồ phòng**, chọn **Đặt phòng**, nhập ngày nhận hôm nay và ngày trả ngày mai | Hiển thị phòng còn trống theo lịch |
| 2 | Chọn khách, phòng và nhập tiền cọc, sau đó xác nhận | Tạo phiếu đặt, chi tiết phòng và phiếu sử dụng dịch vụ |
| 3 | Chọn **Nhận phòng** trên thẻ phòng đang chờ | Lưu ngày nhận thực tế và cập nhật trạng thái |
| 4 | Thêm dịch vụ, ghi nhận khoản đã thu hoặc đền bù nếu có | Cập nhật chi phí của lần lưu trú |
| 5 | Chọn **Trả phòng**, kiểm tra tổng tiền rồi thanh toán | Lập hóa đơn, cập nhật sơ đồ và doanh thu |

Tiền cần thu bằng tiền phòng cộng dịch vụ chưa thu và đền bù, trừ tiền cọc được phân bổ. Nếu kết quả âm, ứng dụng hiển thị khoản cần hoàn. Chức năng này chưa lập phiếu chi hoàn tiền riêng.

Các màn hình quản lý còn hỗ trợ cập nhật khách hàng, nhân viên, khu vực, phòng, tiện nghi và phiếu lắp đặt. ClosedXML xuất bảng Excel, QuestPDF tạo hóa đơn và báo cáo PDF, ScottPlot vẽ biểu đồ và QRCoder tạo mã QR đối soát.

## Kiến trúc và dữ liệu

| Project | Trách nhiệm |
|---|---|
| [UI](QuanLyKhachSan.UI) | 38 Form WinForms, điều hướng, nhập liệu và xuất báo cáo |
| [BLL](QuanLyKhachSan.BLL/Services) | Kiểm tra nghiệp vụ, tính tiền và điều phối thao tác |
| [DAL](QuanLyKhachSan.DAL) | Entity, DbContext, Repository, Migration và giao dịch SQL Server |

### EF Core Code First

[DbContext](QuanLyKhachSan.DAL/QLKhachSanDbContext.cs) ánh xạ 16 bảng nghiệp vụ với 15 quan hệ khóa ngoại, 3 khóa chính ghép và 9 ràng buộc CHECK. [Mô hình ERD gốc](Database/erdqlykhachsan.dm2) được lưu ở định dạng CASE Studio 2.

- [DatabaseInitializer](QuanLyKhachSan.DAL/Data/DatabaseInitializer.cs) kiểm tra lịch sử và gọi `MigrateAsync()`. Hai [Migration](QuanLyKhachSan.DAL/Migrations) lần lượt tạo bảng và bổ sung ngày nhận thực tế, các ràng buộc cùng chỉ mục chống trùng hóa đơn.
- [DataSeeder](QuanLyKhachSan.DAL/Data/DataSeeder.cs) ghi dữ liệu minh họa bằng C# trong một giao dịch. Nếu đã có dữ liệu nghiệp vụ, ứng dụng bỏ qua bước này.
- Với database cũ chưa có cột ngày nhận thực tế, hệ thống chuyển các lịch đã đến ngày nhận sang trạng thái đã nhận theo ngày dự kiến. Cần đối chiếu các trường hợp khách không đến.

## Kiểm thử

Chạy từ thư mục chứa solution với tài khoản có quyền tạo và xóa database thử trên `.\SQLEXPRESS`.

```powershell
dotnet build QuanLyKhachSan.sln
dotnet run --project BackendTests
```

[Bộ kiểm thử tích hợp](BackendTests) tạo database riêng có tên ngẫu nhiên, kiểm tra cấu trúc, dữ liệu mẫu, đặt trùng phòng, nhận trả phòng, thu dịch vụ và thanh toán, rồi dọn database thử. Kết quả mong đợi là `PASS 48`.

## Tài liệu tham khảo

- Nguyễn Đình Ánh, Dương Thành Phết và Nguyễn Huy Cường, *Lập trình trên môi trường Windows*, HUTECH, ấn bản 2026.
- Microsoft Learn về [Windows Forms](https://learn.microsoft.com/dotnet/desktop/winforms/) và [EF Core Migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/).
- [TCVN 4391:2015](https://vhttdl.daklak.gov.vn/Upload/Images/2-TCVN-4391-2015(1).pdf) và [Khách sạn Hạnh Long](https://hanhlong.com/phong-superior-sp6.htm) dùng để tham khảo tiện nghi và hạng phòng.
- António, de Almeida và Nunes (2019), [Hotel booking demand datasets](https://doi.org/10.1016/j.dib.2018.11.126). Thông tin khách và nhân viên trong ứng dụng là dữ liệu giả lập.
