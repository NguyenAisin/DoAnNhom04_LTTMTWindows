using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.BLL.Services
{
    public class ConnectionService
    {
        private readonly ConnectionRepository _repo = new();

        public DatabaseConfig LoadConfig() => DatabaseConfig.Load();

        public void SaveConfig(DatabaseConfig config)
        {
            if (string.IsNullOrWhiteSpace(config.Server))
                throw new ArgumentException("Server Instance không được để trống.");
            if (string.IsNullOrWhiteSpace(config.Database))
                throw new ArgumentException("Tên Database không được để trống.");
            config.Save();
        }

        public Task<(bool Ok, string Message)> InitializeAsync(DatabaseConfig? config = null)
            => _repo.InitializeAsync(config);

        public Task<(bool Ok, string Message)> TestConnectionAsync(DatabaseConfig? config = null)
            => _repo.TestConnectionAsync(config);
    }
}
