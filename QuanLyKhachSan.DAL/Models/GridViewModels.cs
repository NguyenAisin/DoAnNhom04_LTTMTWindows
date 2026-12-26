using System.ComponentModel;

namespace QuanLyKhachSan.DAL.Models
{
    public class LookupOption
    {
        public string Value { get; set; } = "";
        public string Display { get; set; } = "";
        public decimal ExtraPrice { get; set; }
        public DateTime ExtraDate1 { get; set; }
        public DateTime ExtraDate2 { get; set; }
        public decimal ExtraDeposit { get; set; }
        public string ExtraCode1 { get; set; } = "";
        public string ExtraCode2 { get; set; } = "";
        public string ExtraCode3 { get; set; } = "";
        public override string ToString() => Display;
    }

    public class DashboardStats
    {
        public int TongSoPhong { get; set; }
        public int PhongDangO { get; set; }
        public int PhongTrong { get; set; }
        public int TongKhachHang { get; set; }
        public int TongDichVu { get; set; }
        public int TongHoaDon { get; set; }
        public decimal DoanhThuHoaDon { get; set; }
        public decimal DoanhThuPhieuThuDV { get; set; }
        public decimal TongDoanhThu { get; set; }
        public List<ChartPoint> DoanhThuTheoKhuVuc { get; set; } = new();
    }

    public class ChartPoint
    {
        public string Label { get; set; } = "";
        public double Value { get; set; }
    }

    public class ActiveRoomItem
    {
        [DisplayName("Mã phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
        [DisplayName("Khu vực")] public string TenKV { get; set; } = "";
        [DisplayName("Phiếu đặt")] public string MaPDP { get; set; } = "";
        [DisplayName("Khách lưu trú")] public string TenKH { get; set; } = "";
        [DisplayName("Nhận phòng")] public DateTime NgayNhan { get; set; }
        [DisplayName("Dự kiến trả")] public DateTime NgayTra { get; set; }
        [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
    }

    public class RecentTransactionItem
    {
        [DisplayName("Loại chứng từ")] public string Loai { get; set; } = "";
        [DisplayName("Mã CT")] public string MaChungTu { get; set; } = "";
        [DisplayName("Ngày ghi nhận")] public DateTime Ngay { get; set; }
        [DisplayName("Phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Số tiền (VNĐ)")] public decimal SoTien { get; set; }
    }

    public class KhuVucView
    {
        [DisplayName("Mã khu vực")] public string MaKV { get; set; } = "";
        [DisplayName("Tên khu vực")] public string TenKV { get; set; } = "";
        [DisplayName("Số lượng phòng")] public int SoPhong { get; set; }
    }

    public class PhongView
    {
        [DisplayName("Mã phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
        [DisplayName("Số người ở")] public int SoNguoiO { get; set; }
        [DisplayName("Đơn giá (VNĐ)")] public decimal DonGia { get; set; }
        [Browsable(false)] public string MaKV { get; set; } = "";
        [DisplayName("Khu vực")] public string TenKV { get; set; } = "";
        [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
    }

    public class LoaiTNView
    {
        [DisplayName("Mã loại")] public string MaLoai { get; set; } = "";
        [DisplayName("Tên loại tiện nghi")] public string TenLoai { get; set; } = "";
        [DisplayName("Số tiện nghi")] public int SoTienNghi { get; set; }
    }

    public class TienNghiView
    {
        [DisplayName("Mã tiện nghi")] public string MaTN { get; set; } = "";
        [DisplayName("Tên tiện nghi")] public string TenTN { get; set; } = "";
        [DisplayName("Thứ tự")] public int STT { get; set; }
        [Browsable(false)] public string MaLoai { get; set; } = "";
        [DisplayName("Loại tiện nghi")] public string TenLoai { get; set; } = "";
    }

    public class PhieuLapDatView
    {
        [DisplayName("Mã phiếu LĐ")] public string MaPLD { get; set; } = "";
        [DisplayName("Ngày lắp đặt")] public DateTime NgayLD { get; set; }
        [DisplayName("Mã phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
        [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
        [DisplayName("Số tiện nghi")] public int SoTienNghi { get; set; }
    }

    public class CTPhieuLDView
    {
        [DisplayName("Mã phiếu LĐ")] public string MaPLD { get; set; } = "";
        [DisplayName("Phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Ngày lắp đặt")] public DateTime NgayLD { get; set; }
        [DisplayName("Mã TN")] public string MaTN { get; set; } = "";
        [DisplayName("Tên tiện nghi")] public string TenTN { get; set; } = "";
        [DisplayName("Loại tiện nghi")] public string TenLoai { get; set; } = "";
        [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
    }

    public class DichVuView
    {
        [DisplayName("Mã dịch vụ")] public string MaDV { get; set; } = "";
        [DisplayName("Tên dịch vụ")] public string TenDV { get; set; } = "";
        [DisplayName("Đơn vị tính")] public string DVT { get; set; } = "";
        [DisplayName("Đơn giá (VNĐ)")] public decimal DonGia { get; set; }
    }

    public class PhieuSuDungView
    {
        [DisplayName("Mã phiếu SD")] public string MaPhieuSD { get; set; } = "";
        [DisplayName("Ngày lập")] public DateTime NgayLap { get; set; }
        [DisplayName("Tổng SL")] public int SL { get; set; }
        [DisplayName("Phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Phiếu đặt")] public string MaPDP { get; set; } = "";
        [DisplayName("Khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Tổng tiền DV")] public decimal TongTienDV { get; set; }
        [DisplayName("Đã thu")] public decimal DaThu { get; set; }
    }

    public class CTPhieuSuDungView
    {
        [DisplayName("Mã phiếu SD")] public string MaPhieuSD { get; set; } = "";
        [DisplayName("Phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Mã DV")] public string MaDV { get; set; } = "";
        [DisplayName("Tên dịch vụ")] public string TenDV { get; set; } = "";
        [DisplayName("ĐVT")] public string DVT { get; set; } = "";
        [DisplayName("Số lượng")] public int SL { get; set; }
        [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
        [DisplayName("Thành tiền")] public decimal ThanhTien { get; set; }
    }

    public class KhachHangView
    {
        [DisplayName("Mã khách hàng")] public string MaKH { get; set; } = "";
        [DisplayName("Tên khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Số điện thoại")] public string SDT { get; set; } = "";
        [DisplayName("Số lần đặt")] public int SoLanDat { get; set; }
    }

    public class PhieuDatPhongView
    {
        [DisplayName("Mã phiếu đặt")] public string MaPDP { get; set; } = "";
        [DisplayName("Số phòng")] public int SoPDP { get; set; }
        [DisplayName("Ngày nhận")] public DateTime NgayNhanPhong { get; set; }
        [DisplayName("Ngày trả")] public DateTime NgayTraPhong { get; set; }
        [DisplayName("Tiền cọc (VNĐ)")] public decimal TienCoc { get; set; }
        [DisplayName("Phòng đã gán")] public int SoPhongThucTe { get; set; }
    }

    public class CTPhieuDatPhongView
    {
        [DisplayName("Mã phiếu đặt")] public string MaPDP { get; set; } = "";
        [DisplayName("Mã phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
        [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
        [Browsable(false)] public string MaKH { get; set; } = "";
        [DisplayName("Khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Mã phiếu SD")] public string MaPhieuSD { get; set; } = "";
        [DisplayName("Ngày nhận")] public DateTime NgayNhanPhong { get; set; }
        [DisplayName("Ngày trả")] public DateTime NgayTraPhong { get; set; }
        [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
    }

    public class PhieuDenBuView
    {
        [DisplayName("Mã phiếu ĐB")] public string MaPDB { get; set; } = "";
        [DisplayName("Ngày lập")] public DateTime NgayLap { get; set; }
        [DisplayName("Mã phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Phiếu đặt")] public string MaPDP { get; set; } = "";
        [DisplayName("Khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Số tiền đền bù")] public decimal ThanhTien { get; set; }
    }

    public class PhieuThuDVView
    {
        [DisplayName("Mã phiếu thu")] public string MaPhieuThu { get; set; } = "";
        [DisplayName("Ngày thu")] public DateTime NgayThu { get; set; }
        [DisplayName("Mã phiếu SD")] public string MaPhieuSD { get; set; } = "";
        [DisplayName("Phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Phiếu đặt")] public string MaPDP { get; set; } = "";
        [DisplayName("Khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Số tiền thu")] public decimal ThanhTien { get; set; }
    }

    public class HoaDonView
    {
        [DisplayName("Mã hóa đơn")] public string MaHD { get; set; } = "";
        [DisplayName("Ngày lập")] public DateTime NgayLap { get; set; }
        [DisplayName("Mã phòng")] public string MaPhong { get; set; } = "";
        [DisplayName("Phiếu đặt")] public string MaPDP { get; set; } = "";
        [DisplayName("Khách hàng")] public string TenKH { get; set; } = "";
        [DisplayName("Đơn giá phòng")] public decimal DonGia { get; set; }
        [DisplayName("Thành tiền (VNĐ)")] public decimal ThanhTien { get; set; }
        [Browsable(false)] public string MaNV { get; set; } = "";
        [DisplayName("Nhân viên lập")] public string NhanVienLap { get; set; } = "";
    }

    public class NhanVienView
    {
        [DisplayName("Mã nhân viên")] public string MaNV { get; set; } = "";
        [DisplayName("Họ và tên")] public string HoTen { get; set; } = "";
        [DisplayName("Số điện thoại (Mật khẩu)")] public string SDT { get; set; } = "";
        [DisplayName("Số HĐ đã lập")] public int SoHoaDonLap { get; set; }
    }
}
