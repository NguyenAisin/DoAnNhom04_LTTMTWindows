namespace QuanLyKhachSan.DAL.Entities
{
    public class PhieuDenBu : IMaHienThi
    {
        public required string MaPDB { get; set; }
        public DateTime? NgayLap { get; set; }
        public decimal? ThanhTien { get; set; }
        public required string MaPhong { get; set; }
        public required string MaPDP { get; set; }

        public CTPhieuDatPhong? CTPhieuDatPhong { get; set; }

        public string MaDinhDanh => MaPDB;
        public string MoTaNgan() => $"{MaPDB} - Phòng {MaPhong} ({(ThanhTien ?? 0):N0} đ)";
        public override string ToString() => MoTaNgan();
    }
}
