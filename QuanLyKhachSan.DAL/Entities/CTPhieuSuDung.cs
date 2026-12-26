namespace QuanLyKhachSan.DAL.Entities
{
    public class CTPhieuSuDung
    {
        public required string MaPhieuSD { get; set; }
        public required string MaDV { get; set; }
        public int? SL { get; set; }
        public decimal? DonGia { get; set; }

        public PhieuSuDung? PhieuSuDung { get; set; }
        public DichVu? DichVu { get; set; }

        public override string ToString() => $"{MaPhieuSD} - {MaDV} x {SL ?? 0}";
    }
}
