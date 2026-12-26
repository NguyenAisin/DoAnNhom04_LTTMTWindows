using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.BLL.Services
{
    public class DashboardService
    {
        private readonly DashboardRepository _repo = new();

        public Task<List<PhongTheoNgay>> GetSoDoPhongAsync() => _repo.GetSoDoPhongAsync();
        public Task<List<DoanhThuThang>> GetDoanhThuAsync(DateTime tu, DateTime den)
            => _repo.GetDoanhThuAsync(tu, den);

        public Task<DashboardStats> GetStatsAsync() => _repo.GetStatsAsync();
        public Task<List<ActiveRoomItem>> GetActiveRoomsAsync() => _repo.GetActiveRoomsAsync();
        public Task<List<RecentTransactionItem>> GetRecentTransactionsAsync() => _repo.GetRecentTransactionsAsync();
    }
}
