using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Entities
{
    public class NhanVien : NguoiLienHeBase
    {
        public required string MaNV { get; set; }
        public string? HoTen { get; set; }

        public List<HoaDon> HoaDons { get; set; } = new();

        [NotMapped]
        public override string MaDinhDanh => MaNV;

        [NotMapped]
        public override string TenHienThi => HoTen ?? "";

        public override string MoTaNgan() => base.MoTaNgan();
    }
}
