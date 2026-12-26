using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Entities
{
    public class KhachHang : NguoiLienHeBase
    {
        public required string MaKH { get; set; }
        public string? TenKH { get; set; }

        public List<CTPhieuDatPhong> CTPhieuDatPhongs { get; set; } = new();

        [NotMapped]
        public override string MaDinhDanh => MaKH;

        [NotMapped]
        public override string TenHienThi => TenKH ?? "";
    }
}
