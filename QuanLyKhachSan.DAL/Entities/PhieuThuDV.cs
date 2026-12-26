namespace QuanLyKhachSan.DAL.Entities
{
    public class PhieuThuDV : IMaHienThi
    {
        public required string MaPhieuThu { get; set; }
        public DateTime? NgayThu { get; set; }
        public decimal? ThanhTien { get; set; }
        public required string MaPhieuSD { get; set; }

        public PhieuSuDung? PhieuSuDung { get; set; }

        public string MaDinhDanh => MaPhieuThu;
        public string MoTaNgan() => $"{MaPhieuThu} - {(ThanhTien ?? 0):N0} đ";
        public override string ToString() => MoTaNgan();
    }
}
