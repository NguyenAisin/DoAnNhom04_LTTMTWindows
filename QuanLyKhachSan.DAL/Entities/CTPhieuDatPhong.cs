namespace QuanLyKhachSan.DAL.Entities
{
    public class CTPhieuDatPhong
    {
        public required string MaPhong { get; set; }
        public required string MaPDP { get; set; }
        public required string MaKH { get; set; }
        public required string MaPhieuSD { get; set; }

        public DateTime? NgayNhanThucTe { get; set; }

        public Phong? Phong { get; set; }
        public PhieuDatPhong? PhieuDatPhong { get; set; }
        public KhachHang? KhachHang { get; set; }
        public PhieuSuDung? PhieuSuDung { get; set; }

        public List<PhieuDenBu> PhieuDenBus { get; set; } = new();
        public List<HoaDon> HoaDons { get; set; } = new();

        public override string ToString() => $"{MaPhong} - {MaPDP}";
    }
}
