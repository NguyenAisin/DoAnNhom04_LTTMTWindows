namespace QuanLyKhachSan.DAL.Entities
{
    public class PhieuSuDung : IMaHienThi
    {
        public required string MaPhieuSD { get; set; }
        public DateTime? NgayLap { get; set; }
        public int? SL { get; set; }

        public List<CTPhieuSuDung> CTPhieuSuDungs { get; set; } = new();
        public List<PhieuThuDV> PhieuThuDVs { get; set; } = new();
        public List<CTPhieuDatPhong> CTPhieuDatPhongs { get; set; } = new();

        public string MaDinhDanh => MaPhieuSD;
        public string MoTaNgan() => $"{MaPhieuSD} (SL: {SL ?? 0})";
        public override string ToString() => MoTaNgan();
    }
}
