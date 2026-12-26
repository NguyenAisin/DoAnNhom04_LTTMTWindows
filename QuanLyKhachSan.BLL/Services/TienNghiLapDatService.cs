using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.BLL.Services
{
    public class TienNghiLapDatService
    {
        private readonly TienNghiLapDatRepository _repo = new();

        public Task<List<LoaiTNView>> SearchLoaiTNAsync(string keyword) => _repo.SearchLoaiTNAsync(keyword);
        public Task<List<LookupOption>> GetLoaiLookupAsync() => _repo.GetLoaiLookupAsync();
        public Task<string> NextMaLoaiAsync() => _repo.NextMaLoaiAsync();

        public async Task SaveLoaiTNAsync(LoaiTN m, bool isNew)
        {
            m.MaLoai = (m.MaLoai ?? "").Trim();
            m.TenLoai = (m.TenLoai ?? "").Trim();
            if (m.MaLoai == "") throw new ArgumentException("Mã loại tiện nghi không được để trống.");
            if (string.IsNullOrWhiteSpace(m.TenLoai)) throw new ArgumentException("Tên loại tiện nghi không được để trống.");
            if (isNew)
            {
                if (await _repo.ExistsLoaiAsync(m.MaLoai))
                    throw new InvalidOperationException($"Mã loại \"{m.MaLoai}\" đã tồn tại.");
                await _repo.AddLoaiAsync(m);
            }
            else await _repo.UpdateLoaiAsync(m);
        }

        public async Task DeleteLoaiTNAsync(string maLoai)
        {
            int cnt = await _repo.CountTienNghiByLoaiAsync(maLoai);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa loại \"{maLoai}\" vì đang có {cnt} tiện nghi tham chiếu.");
            await _repo.DeleteLoaiAsync(maLoai);
        }

        // -------------------- TIỆN NGHI --------------------
        public Task<List<TienNghiView>> SearchTienNghiAsync(string keyword) => _repo.SearchTienNghiAsync(keyword);
        public Task<List<LookupOption>> GetTienNghiLookupAsync() => _repo.GetTienNghiLookupAsync();
        public Task<string> NextMaTNAsync() => _repo.NextMaTNAsync();

        public async Task SaveTienNghiAsync(TienNghi m, bool isNew)
        {
            m.MaTN = (m.MaTN ?? "").Trim();
            m.TenTN = (m.TenTN ?? "").Trim();
            m.MaLoai = (m.MaLoai ?? "").Trim();
            if (m.MaTN == "") throw new ArgumentException("Mã tiện nghi không được để trống.");
            if (string.IsNullOrWhiteSpace(m.TenTN)) throw new ArgumentException("Tên tiện nghi không được để trống.");
            if (m.MaLoai == "") throw new ArgumentException("Vui lòng chọn loại tiện nghi.");
            if (isNew)
            {
                if (await _repo.ExistsTienNghiAsync(m.MaTN))
                    throw new InvalidOperationException($"Mã tiện nghi \"{m.MaTN}\" đã tồn tại.");
                await _repo.AddTienNghiAsync(m);
            }
            else await _repo.UpdateTienNghiAsync(m);
        }

        public async Task DeleteTienNghiAsync(string maTN)
        {
            int cnt = await _repo.CountCTPhieuLDByTNAsync(maTN);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa tiện nghi \"{maTN}\" vì đang có trong {cnt} chi tiết phiếu lắp đặt.");
            await _repo.DeleteTienNghiAsync(maTN);
        }

        // -------------------- PHIẾU LẮP ĐẶT & CHI TIẾT --------------------
        public Task<List<PhieuLapDatView>> SearchPhieuLapDatAsync(string keyword) => _repo.SearchPhieuLapDatAsync(keyword);
        public Task<List<LookupOption>> GetPhieuLapDatLookupAsync() => _repo.GetPhieuLapDatLookupAsync();
        public Task<string> NextMaPLDAsync() => _repo.NextMaPLDAsync();

        public async Task SavePhieuLapDatAsync(PhieuLapDat m, bool isNew)
        {
            m.MaPLD = (m.MaPLD ?? "").Trim();
            m.MaPhong = (m.MaPhong ?? "").Trim();
            m.TrangThai = (m.TrangThai ?? "").Trim();
            if (m.MaPLD == "") throw new ArgumentException("Mã phiếu lắp đặt không được để trống.");
            if (m.MaPhong == "") throw new ArgumentException("Vui lòng chọn phòng lắp đặt.");
            if (string.IsNullOrWhiteSpace(m.TrangThai)) throw new ArgumentException("Trạng thái không được để trống.");
            if (isNew)
            {
                if (await _repo.ExistsPhieuLDAsync(m.MaPLD))
                    throw new InvalidOperationException($"Mã phiếu lắp đặt \"{m.MaPLD}\" đã tồn tại.");
                await _repo.AddPhieuLDAsync(m);
            }
            else await _repo.UpdatePhieuLDAsync(m);
        }

        public async Task DeletePhieuLapDatAsync(string maPLD)
        {
            int cnt = await _repo.CountCTByPhieuLDAsync(maPLD);
            if (cnt > 0)
                throw new InvalidOperationException($"Không thể xóa phiếu lắp đặt \"{maPLD}\" vì đang có {cnt} chi tiết tiện nghi.");
            await _repo.DeletePhieuLDAsync(maPLD);
        }

        public Task<List<CTPhieuLDView>> SearchCTPhieuLDAsync(string keyword) => _repo.SearchCTPhieuLDAsync(keyword);
        public Task DeleteCTPhieuLDAsync(string maPLD, string maTN) => _repo.DeleteCTPhieuLDAsync(maPLD, maTN);

        public async Task SaveCTPhieuLDAsync(CTPhieuLD m, bool isNew, string? oldPLD = null, string? oldTN = null)
        {
            m.MaPLD = (m.MaPLD ?? "").Trim();
            m.MaTN = (m.MaTN ?? "").Trim();
            if (m.MaPLD == "") throw new ArgumentException("Vui lòng chọn phiếu lắp đặt.");
            if (m.MaTN == "") throw new ArgumentException("Vui lòng chọn tiện nghi.");

            if (isNew)
            {
                if (await _repo.ExistsCTPhieuLDAsync(m.MaPLD, m.MaTN))
                    throw new InvalidOperationException($"Tiện nghi \"{m.MaTN}\" đã có trong phiếu \"{m.MaPLD}\".");
                await _repo.AddCTPhieuLDAsync(m);
            }
            else
            {
                if (m.MaPLD == oldPLD && m.MaTN == oldTN) return;
                if (await _repo.ExistsCTPhieuLDAsync(m.MaPLD, m.MaTN))
                    throw new InvalidOperationException($"Cặp Phiếu \"{m.MaPLD}\" - Tiện nghi \"{m.MaTN}\" đã tồn tại.");
                await _repo.ReplaceCTPhieuLDAsync(oldPLD!, oldTN!, m);
            }
        }
    }
}
