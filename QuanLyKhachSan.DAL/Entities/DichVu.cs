namespace QuanLyKhachSan.DAL.Entities
{
    public class DichVu : IMaHienThi
    {
        public required string MaDV { get; set; }
        public string? TenDV { get; set; }
        public string? DVT { get; set; }
        public decimal? DonGia { get; set; }

        public List<CTPhieuSuDung> CTPhieuSuDungs { get; set; } = new();

        public string MaDinhDanh => MaDV;
        public string MoTaNgan() => $"{MaDV} - {TenDV} ({(DonGia ?? 0):N0} đ/{DVT})";
        public override string ToString() => MoTaNgan();
    }
}
