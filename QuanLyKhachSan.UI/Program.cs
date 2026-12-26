using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.UI.Forms;
using QuanLyKhachSan.UI.Helpers;

namespace QuanLyKhachSan.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            PdfReportHelper.EnsureLicenseConfigured();

            // Kiểm tra kết nối SQL Server khi khởi chạy ứng dụng
            var connService = new ConnectionService();
            var (ok, msg) = Task.Run(() => connService.InitializeAsync()).GetAwaiter().GetResult();
            if (!ok)
            {
                MessageBox.Show(
                    $"Không thể khởi tạo cơ sở dữ liệu:\n{msg}\n\nKiểm tra máy chủ, tên database và quyền truy cập.",
                    "Kiểm tra kết nối Cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                using var frmCfg = new frmCauHinhKetNoi();
                if (frmCfg.ShowDialog() != DialogResult.OK)
                    return;
            }

            // Vòng lặp Đăng nhập <-> Màn hình chính (hỗ trợ Đăng xuất quay lại Đăng nhập)
            while (true)
            {
                using var login = new frmDangNhap();
                if (login.ShowDialog() != DialogResult.OK)
                    break;

                using var main = new frmMain();
                Application.Run(main);

                if (!main.IsLoggedOut)
                    break;
            }
        }
    }
}
