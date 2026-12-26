namespace QuanLyKhachSan.DAL.Entities
{
    public class PhieuLapDat : IMaHienThi
    {
        public required string MaPLD { get; set; }
        public DateTime? NgayLD { get; set; }
        public string? TrangThai { get; set; }
        public required string MaPhong { get; set; }

        public Phong? Phong { get; set; }
        public List<CTPhieuLD> CTPhieuLDs { get; set; } = new();

        public string MaDinhDanh => MaPLD;
        public string MoTaNgan() => $"{MaPLD} - Phòng {MaPhong} ({TrangThai})";
        public override string ToString() => MoTaNgan();
    }
}
