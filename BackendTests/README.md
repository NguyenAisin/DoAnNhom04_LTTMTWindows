# Kiểm tra nghiệp vụ khách sạn

Chạy từ thư mục chứa solution bằng .NET 8 hoặc SDK mới hơn có runtime .NET 8.

```powershell
dotnet build QuanLyKhachSan.sln
dotnet run --project BackendTests
```

Bộ kiểm thử dùng Windows Authentication trên `.\SQLEXPRESS`. Tài khoản cần quyền tạo database.
Mỗi lượt dùng tên ngẫu nhiên có tiền tố `QLKS_Test_` và dọn database thử trong `finally`.
Cấu hình nằm riêng trong thư mục build của BackendTests. Không chạy đồng thời hai bản test chung thư mục.
Kết quả thành công kết thúc bằng `PASS` và số kiểm tra. Khi có lỗi, chương trình dừng tại kiểm tra đầu tiên bị lỗi.

## Quy ước nghiệp vụ cho bước nối giao diện

- Ngày nhận thuộc lịch đặt. Ngày trả không thuộc lịch. Đặt tối thiểu một đêm. Khách trả ngay ngày nhận vẫn tính một đêm.
- Sau Migration, khách mới phải nhận phòng bằng `CheckInAsync` trước khi lập hóa đơn. Hóa đơn đánh dấu trả phòng. Bản cũ chưa có ngày nhận thực tế được chuyển đổi theo ngày dự kiến đã đến.
- `DashboardService.GetSoDoPhongAsync` trả trạng thái và thông tin khách, ưu tiên khách đang ở, sau đó lịch gần nhất. Lịch tương lai không làm tăng số khách đang ở. Dùng `GetAvailablePhongLookupAsync` để tìm theo ngày.
- `DichVuSuDungService.TinhTienDichVu` tính từng dòng. Tổng phiếu và số lượng được tính lại khi lưu chi tiết.
- `XemHoaDonAsync` và `CheckOutAsync` tính theo giá phòng trong CSDL, cộng dịch vụ chưa thu và đền bù. Tiền cọc chia đều, phần lẻ thuộc mã phòng đầu tiên. Đối chiếu phiếu nhiều phòng đã thanh toán một phần theo quy tắc cũ trước khi sửa hóa đơn. `TienHoan` là số cần hoàn, chưa ghi nhận giao dịch chi hoàn riêng.
- `GetDoanhThuAsync(tu, den)` bao gồm hai ngày biên, có cả tháng trống. Tổng là tiền trên hóa đơn và phiếu thu dịch vụ, không tính riêng dòng tiền đặt cọc và hoàn cọc.
