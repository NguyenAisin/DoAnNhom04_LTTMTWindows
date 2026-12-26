namespace QuanLyKhachSan.DAL.Entities
{
    public class TienNghi : IMaHienThi
    {
        public required string MaTN { get; set; }
        public string? TenTN { get; set; }
        public int? STT { get; set; }
        public required string MaLoai { get; set; }

        public LoaiTN? LoaiTN { get; set; }
        public List<CTPhieuLD> CTPhieuLDs { get; set; } = new();

        public string MaDinhDanh => MaTN;
        public string MoTaNgan() => $"{MaTN} - {TenTN}";
        public override string ToString() => MoTaNgan();
    }
}
