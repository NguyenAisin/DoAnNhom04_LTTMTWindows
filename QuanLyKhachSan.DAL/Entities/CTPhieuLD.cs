namespace QuanLyKhachSan.DAL.Entities
{
    public class CTPhieuLD
    {
        public required string MaPLD { get; set; }
        public required string MaTN { get; set; }

        public PhieuLapDat? PhieuLapDat { get; set; }
        public TienNghi? TienNghi { get; set; }

        public override string ToString() => $"{MaPLD} - {MaTN}";
    }
}
