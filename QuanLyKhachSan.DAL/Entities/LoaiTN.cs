namespace QuanLyKhachSan.DAL.Entities
{
    public class LoaiTN : IMaHienThi
    {
        public required string MaLoai { get; set; }
        public string? TenLoai { get; set; }

        public List<TienNghi> TienNghis { get; set; } = new();

        public string MaDinhDanh => MaLoai;
        public string MoTaNgan() => $"{MaLoai} - {TenLoai}";
        public override string ToString() => MoTaNgan();
    }
}
