using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.BLL.Services
{
    public static class AppSession
    {
        public static string MaNV { get; private set; } = "";
        public static string HoTen { get; private set; } = "";
        public static string SDT { get; private set; } = "";
        public static bool IsLoggedIn => !string.IsNullOrWhiteSpace(MaNV);

        public static void Set(NhanVien nv)
        {
            MaNV = nv.MaNV;
            HoTen = nv.HoTen ?? "";
            SDT = nv.SDT ?? "";
        }

        public static void Clear()
        {
            MaNV = "";
            HoTen = "";
            SDT = "";
        }
    }

    public class AuthService
    {
        private readonly DatPhongThanhToanRepository _repo = new();

        public async Task<NhanVien> LoginAsync(string maNV, string matKhauSDT)
        {
            string ma = (maNV ?? "").Trim();
            string mk = (matKhauSDT ?? "").Trim();
            if (ma == "" || mk == "")
                throw new ArgumentException("Vui lòng nhập đầy đủ Mã nhân viên và Mật khẩu (Số điện thoại).");

            var nv = await _repo.AuthenticateAsync(ma, mk);
            if (nv == null)
                throw new InvalidOperationException("Sai Mã nhân viên hoặc Mật khẩu (SĐT)!");

            AppSession.Set(nv);
            return nv;
        }
    }
}
