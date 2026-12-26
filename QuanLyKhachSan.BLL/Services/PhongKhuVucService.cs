using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.BLL.Services
{
    public class PhongKhuVucService
    {
        private readonly PhongKhuVucRepository _repo = new();

        public Task<List<KhuVucView>> SearchKhuVucAsync(string keyword) => _repo.SearchKhuVucAsync(keyword);
        public Task<List<LookupOption>> GetKhuVucLookupAsync() => _repo.GetKhuVucLookupAsync();
        public Task<string> NextMaKVAsync() => _repo.NextMaKVAsync();

        public async Task SaveKhuVucAsync(KhuVuc m, bool isNew)
        {
            m.MaKV = (m.MaKV ?? "").Trim();
            m.TenKV = (m.TenKV ?? "").Trim();
            if (m.MaKV == "") throw new ArgumentException("Mã khu vực không được để trống.");
            if (m.TenKV == "") throw new ArgumentException("Tên khu vực không được để trống.");

            if (isNew)
            {
                if (await _repo.ExistsKhuVucAsync(m.MaKV))
                    throw new InvalidOperationException($"Mã khu vực \"{m.MaKV}\" đã tồn tại.");
                await _repo.AddKhuVucAsync(m);
            }
            else await _repo.UpdateKhuVucAsync(m);
        }

        public async Task DeleteKhuVucAsync(string maKV)
        {
            int cnt = await _repo.CountPhongByKhuVucAsync(maKV);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa khu vực \"{maKV}\" vì đang có {cnt} phòng thuộc khu vực này.");
            await _repo.DeleteKhuVucAsync(maKV);
        }

        // -------------------- PHÒNG --------------------
        public Task<List<PhongView>> SearchPhongAsync(string keyword) => _repo.SearchPhongAsync(keyword);
        public Task<List<LookupOption>> GetPhongLookupAsync() => _repo.GetPhongLookupAsync();
        public Task<List<LookupOption>> GetAvailablePhongLookupAsync(DateTime nhan, DateTime tra, string? includePhong = null)
            => _repo.GetAvailablePhongLookupAsync(nhan, tra, includePhong);
        public Task<string> NextMaPhongAsync() => _repo.NextMaPhongAsync();

        public async Task SavePhongAsync(Phong m, bool isNew)
        {
            m.MaPhong = (m.MaPhong ?? "").Trim();
            m.SoPhong = (m.SoPhong ?? "").Trim();
            m.MaKV = (m.MaKV ?? "").Trim();
            if (m.MaPhong == "") throw new ArgumentException("Mã phòng không được để trống.");
            if (string.IsNullOrWhiteSpace(m.SoPhong)) throw new ArgumentException("Số phòng không được để trống.");
            if ((m.SoNguoiO ?? 0) <= 0) throw new ArgumentException("Số người ở tối đa phải lớn hơn 0.");
            if ((m.DonGia ?? 0m) < 0m) throw new ArgumentException("Đơn giá phòng không được âm.");
            if (m.MaKV == "") throw new ArgumentException("Vui lòng chọn khu vực cho phòng.");

            if (isNew)
            {
                if (await _repo.ExistsPhongAsync(m.MaPhong))
                    throw new InvalidOperationException($"Mã phòng \"{m.MaPhong}\" đã tồn tại.");
                await _repo.AddPhongAsync(m);
            }
            else await _repo.UpdatePhongAsync(m);
        }

        public async Task DeletePhongAsync(string maPhong)
        {
            var (ld, dp) = await _repo.CountPhongReferencesAsync(maPhong);
            if (ld > 0)
                throw new InvalidOperationException($"Không thể xóa phòng \"{maPhong}\" vì đang có {ld} phiếu lắp đặt tham chiếu.");
            if (dp > 0)
                throw new InvalidOperationException($"Không thể xóa phòng \"{maPhong}\" vì đã có {dp} chi tiết đặt phòng tham chiếu.");
            await _repo.DeletePhongAsync(maPhong);
        }
    }
}
