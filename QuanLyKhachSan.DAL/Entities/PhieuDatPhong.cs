namespace QuanLyKhachSan.DAL.Entities
{
    public class PhieuDatPhong : IMaHienThi
    {
        public required string MaPDP { get; set; }
        public int? SoPDP { get; set; }
        public DateTime? NgayNhanPhong { get; set; }
        public DateTime? NgayTraPhong { get; set; }
        public decimal? TienCoc { get; set; }

        public List<CTPhieuDatPhong> CTPhieuDatPhongs { get; set; } = new();

        public string MaDinhDanh => MaPDP;
        public string MoTaNgan() => $"{MaPDP} ({NgayNhanPhong:dd/MM/yyyy} - {NgayTraPhong:dd/MM/yyyy})";
        public override string ToString() => MoTaNgan();
    }
}
