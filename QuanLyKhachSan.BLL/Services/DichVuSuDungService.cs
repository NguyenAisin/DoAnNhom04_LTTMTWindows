using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.BLL.Services
{
    public class DichVuSuDungService
    {
        private readonly DichVuSuDungRepository _repo = new();

        public Task<List<DichVuView>> SearchDichVuAsync(string keyword) => _repo.SearchDichVuAsync(keyword);
        public Task<List<LookupOption>> GetDichVuLookupAsync() => _repo.GetDichVuLookupAsync();
        public Task<string> NextMaDVAsync() => _repo.NextMaDVAsync();

        public async Task SaveDichVuAsync(DichVu m, bool isNew)
        {
            m.MaDV = (m.MaDV ?? "").Trim();
            m.TenDV = (m.TenDV ?? "").Trim();
            m.DVT = (m.DVT ?? "").Trim();
            if (m.MaDV == "") throw new ArgumentException("Mã dịch vụ không được để trống.");
            if (string.IsNullOrWhiteSpace(m.TenDV)) throw new ArgumentException("Tên dịch vụ không được để trống.");
            if (string.IsNullOrWhiteSpace(m.DVT)) throw new ArgumentException("Đơn vị tính không được để trống.");
            if (m.DonGia is null or < 0m) throw new ArgumentException("Đơn giá dịch vụ không được âm.");

            if (isNew)
            {
                if (await _repo.ExistsDichVuAsync(m.MaDV))
                    throw new InvalidOperationException($"Mã dịch vụ \"{m.MaDV}\" đã tồn tại.");
                await _repo.AddDichVuAsync(m);
            }
            else await _repo.UpdateDichVuAsync(m);
        }

        public async Task DeleteDichVuAsync(string maDV)
        {
            int cnt = await _repo.CountSuDungByDVAsync(maDV);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa dịch vụ \"{maDV}\" vì đã phát sinh trong {cnt} chi tiết sử dụng.");
            await _repo.DeleteDichVuAsync(maDV);
        }

        // -------------------- PHIẾU SỬ DỤNG --------------------
        public Task<List<PhieuSuDungView>> SearchPhieuSuDungAsync(string keyword) => _repo.SearchPhieuSuDungAsync(keyword);
        public Task<List<LookupOption>> GetPhieuSuDungLookupAsync() => _repo.GetPhieuSuDungLookupAsync();
        public Task<(decimal TongDV, decimal DaThu)> GetPhieuSuDungTotalsAsync(string maPSD) => _repo.GetPhieuSuDungTotalsAsync(maPSD);
        public Task<string> NextMaPhieuSDAsync() => _repo.NextMaPhieuSDAsync();

        public async Task SavePhieuSuDungAsync(PhieuSuDung m, bool isNew)
        {
            m.MaPhieuSD = (m.MaPhieuSD ?? "").Trim();
            if (m.MaPhieuSD == "") throw new ArgumentException("Mã phiếu sử dụng không được để trống.");
            if ((m.SL ?? 0) < 0) throw new ArgumentException("Số lượng không được âm.");
            if (isNew)
            {
                if (await _repo.ExistsPhieuSDAsync(m.MaPhieuSD))
                    throw new InvalidOperationException($"Mã phiếu sử dụng \"{m.MaPhieuSD}\" đã tồn tại.");
                await _repo.AddPhieuSDAsync(m);
            }
            else await _repo.UpdatePhieuSDAsync(m);
        }

        public async Task DeletePhieuSuDungAsync(string maPSD)
        {
            var (dp, ct, pt) = await _repo.CountPhieuSDReferencesAsync(maPSD);
            if (dp > 0) throw new InvalidOperationException($"Không thể xóa phiếu \"{maPSD}\" vì đang gắn với Chi tiết đặt phòng.");
            if (ct > 0) throw new InvalidOperationException($"Không thể xóa phiếu \"{maPSD}\" vì đang có {ct} chi tiết dịch vụ.");
            if (pt > 0) throw new InvalidOperationException($"Không thể xóa phiếu \"{maPSD}\" vì đã lập {pt} phiếu thu dịch vụ.");
            await _repo.DeletePhieuSDAsync(maPSD);
        }

        // -------------------- CHI TIẾT SỬ DỤNG DỊCH VỤ --------------------
        public Task<List<CTPhieuSuDungView>> SearchCTPhieuSuDungAsync(string keyword) => _repo.SearchCTPhieuSuDungAsync(keyword);
        public Task DeleteCTPhieuSuDungAsync(string maPSD, string maDV) => _repo.DeleteCTPhieuSDSyncAsync(maPSD, maDV);

        public static decimal TinhTienDichVu(int soLuong, decimal donGia)
        {
            if (soLuong <= 0) throw new ArgumentException("Số lượng dịch vụ phải lớn hơn 0.");
            if (donGia < 0 || donGia != decimal.Truncate(donGia))
                throw new ArgumentException("Đơn giá dịch vụ phải là số đồng nguyên không âm.");
            return soLuong * donGia;
        }

        public async Task SaveCTPhieuSuDungAsync(CTPhieuSuDung m, bool isNew, string? oldPSD = null, string? oldDV = null)
        {
            m.MaPhieuSD = (m.MaPhieuSD ?? "").Trim();
            m.MaDV = (m.MaDV ?? "").Trim();
            if (m.MaPhieuSD == "") throw new ArgumentException("Vui lòng chọn phiếu sử dụng.");
            if (m.MaDV == "") throw new ArgumentException("Vui lòng chọn dịch vụ.");
            TinhTienDichVu(m.SL ?? 0, m.DonGia ?? -1);

            if (isNew)
            {
                if (await _repo.ExistsCTPhieuSDAsync(m.MaPhieuSD, m.MaDV))
                    throw new InvalidOperationException($"Dịch vụ \"{m.MaDV}\" đã có trong phiếu \"{m.MaPhieuSD}\". Hãy chọn Sửa để đổi số lượng.");
                await _repo.AddCTPhieuSDSyncAsync(m);
            }
            else
            {
                if ((m.MaPhieuSD != oldPSD || m.MaDV != oldDV) && await _repo.ExistsCTPhieuSDAsync(m.MaPhieuSD, m.MaDV))
                    throw new InvalidOperationException("Cặp Phiếu sử dụng - Dịch vụ này đã tồn tại.");
                await _repo.UpdateCTPhieuSDSyncAsync(oldPSD!, oldDV!, m);
            }
        }

        // -------------------- PHIẾU THU DỊCH VỤ --------------------
        public Task<List<PhieuThuDVView>> SearchPhieuThuDVAsync(string keyword) => _repo.SearchPhieuThuDVAsync(keyword);
        public Task<string> NextMaPhieuThuAsync() => _repo.NextMaPhieuThuAsync();
        public Task DeletePhieuThuDVAsync(string maPT) => _repo.DeletePhieuThuAsync(maPT);

        public async Task SavePhieuThuDVAsync(PhieuThuDV m, bool isNew)
        {
            m.MaPhieuThu = (m.MaPhieuThu ?? "").Trim();
            m.MaPhieuSD = (m.MaPhieuSD ?? "").Trim();
            if (m.NgayThu == null) throw new ArgumentException("Vui lòng chọn ngày thu.");
            if (m.MaPhieuThu == "") throw new ArgumentException("Mã phiếu thu không được để trống.");
            if (m.MaPhieuSD == "") throw new ArgumentException("Vui lòng chọn phiếu sử dụng dịch vụ.");
            if ((m.ThanhTien ?? 0m) <= 0m) throw new ArgumentException("Số tiền thu dịch vụ phải lớn hơn 0.");

            if (isNew)
            {
                if (await _repo.ExistsPhieuThuAsync(m.MaPhieuThu))
                    throw new InvalidOperationException($"Mã phiếu thu \"{m.MaPhieuThu}\" đã tồn tại.");
                await _repo.AddPhieuThuAsync(m);
            }
            else await _repo.UpdatePhieuThuAsync(m);
        }
    }
}
