namespace QuanLyKhachSan.DAL.Entities
{
    public class HoaDon : IMaHienThi
    {
        public required string MaHD { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal? DonGia { get; set; }
        public decimal? ThanhTien { get; set; }
        public required string MaNV { get; set; }
        public required string MaPhong { get; set; }
        public required string MaPDP { get; set; }

        public NhanVien? NhanVien { get; set; }
        public CTPhieuDatPhong? CTPhieuDatPhong { get; set; }

        public string MaDinhDanh => MaHD;
        public string MoTaNgan() => $"{MaHD} - Phòng {MaPhong} ({(ThanhTien ?? 0):N0} đ)";
        public override string ToString() => MoTaNgan();
    }
}
