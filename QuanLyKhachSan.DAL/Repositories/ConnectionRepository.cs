using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL.Repositories
{
    public class ConnectionRepository
    {
        public async Task<(bool Ok, string Message)> InitializeAsync(DatabaseConfig? config = null)
        {
            try
            {
                using var db = config == null ? new QLKhachSanDbContext()
                    : new QLKhachSanDbContext(config.BuildConnectionString());
                await Data.DatabaseInitializer.InitializeAsync(db);
                return (true, "Đã chuẩn bị cơ sở dữ liệu khách sạn.");
            }
            catch (Exception ex)
            {
                return (false, ex.GetBaseException().Message);
            }
        }

        public async Task<(bool Ok, string Message)> TestConnectionAsync(DatabaseConfig? config = null)
        {
            try
            {
                using var context = config != null
                    ? new QLKhachSanDbContext(config.BuildConnectionString(5))
                    : new QLKhachSanDbContext();

                bool canConnect = await context.Database.CanConnectAsync();
                string target = config != null
                    ? $"{config.Server}/{config.Database}"
                    : context.Database.GetDbConnection().Database;
                if (!canConnect)
                    return (false, $"Không thể kết nối tới SQL Server ({target}).");

                return (true, $"Kết nối thành công tới {target}.");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
