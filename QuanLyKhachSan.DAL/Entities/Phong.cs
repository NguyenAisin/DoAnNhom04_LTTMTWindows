namespace QuanLyKhachSan.DAL.Entities
{
    public class Phong : IMaHienThi
    {
        public required string MaPhong { get; set; }
        public string? SoPhong { get; set; }
        public int? SoNguoiO { get; set; }
        public decimal? DonGia { get; set; }
        public required string MaKV { get; set; }

        // Navigation Properties (Bài 6)
        public KhuVuc? KhuVuc { get; set; }
        public List<PhieuLapDat> PhieuLapDats { get; set; } = new();
        public List<CTPhieuDatPhong> CTPhieuDatPhongs { get; set; } = new();

        public string MaDinhDanh => MaPhong;
        public string MoTaNgan() => $"{MaPhong} - Phòng {SoPhong} ({(DonGia ?? 0):N0} đ)";
        public override string ToString() => MoTaNgan();
    }
}
