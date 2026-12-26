namespace QuanLyKhachSan.DAL.Entities
{
    public class KhuVuc : IMaHienThi
    {
        public required string MaKV { get; set; }
        public string? TenKV { get; set; }

        // Navigation Property phía "1" (Bài 6 - 6.1.1)
        public List<Phong> Phongs { get; set; } = new();

        public string MaDinhDanh => MaKV;
        public string MoTaNgan() => $"{MaKV} - {TenKV}";
        public override string ToString() => MoTaNgan();
    }
}
