using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.DAL.Entities
{
    /// <summary>
    /// Interface chuẩn Bài 2 (mục 2.5.2): định nghĩa hợp đồng hiển thị mã & mô tả cho các thực thể.
    /// </summary>
    public interface IMaHienThi
    {
        string MaDinhDanh { get; }
        string MoTaNgan();
    }

    /// <summary>
    /// Abstract class chuẩn Bài 2 (mục 2.3 & 2.5.1): lớp cha trừu tượng cho Khách hàng & Nhân viên.
    /// </summary>
    public abstract class NguoiLienHeBase : IMaHienThi
    {
        public string? SDT { get; set; }

        [NotMapped]
        public abstract string MaDinhDanh { get; }

        [NotMapped]
        public abstract string TenHienThi { get; }

        public virtual string MoTaNgan()
        {
            return $"{MaDinhDanh} - {TenHienThi}" + (string.IsNullOrWhiteSpace(SDT) ? "" : $" ({SDT})");
        }

        public override string ToString() => MoTaNgan();
    }
}
