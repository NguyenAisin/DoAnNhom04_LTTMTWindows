using QRCoder;

namespace QuanLyKhachSan.UI.Helpers
{
    /// <summary>
    /// Sinh mã QR 3 bước bằng thư viện QRCoder (Bài 8 - Mục 8.5 Giáo trình HUTECH 2026).
    /// </summary>
    public static class QrCodeHelper
    {
        public static byte[] GeneratePngBytes(string payload, int pixelsPerModule = 10)
        {
            string content = string.IsNullOrWhiteSpace(payload) ? "QLKhachSan" : payload.Trim();
            using var qrGenerator = new QRCodeGenerator();
            using QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(pixelsPerModule);
        }

        public static Bitmap GenerateBitmap(string payload, int pixelsPerModule = 10)
        {
            byte[] pngBytes = GeneratePngBytes(payload, pixelsPerModule);
            using var ms = new MemoryStream(pngBytes);
            using var temp = Image.FromStream(ms);
            return new Bitmap(temp);
        }

        public static string BuildInvoiceQrPayload(
            string maHD, DateTime ngayLap, string maPhong, string maPDP, string tenKH, decimal thanhTien)
        {
            return $"KHACHSAN:QLKhachSan|HD:{maHD}|NGAY:{ngayLap:yyyy-MM-dd}|PHONG:{maPhong}|PDP:{maPDP}|KH:{tenKH}|TIEN:{thanhTien:0}VND";
        }

        public static void SaveQrPngWithDialog(string payload, string suggestedFileName = "MaQR_HoaDon.png")
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Lưu hình ảnh Mã QR (.png)",
                Filter = "PNG Image (*.png)|*.png",
                FileName = suggestedFileName
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            byte[] bytes = GeneratePngBytes(payload, 12);
            File.WriteAllBytes(sfd.FileName, bytes);
            DialogHelper.Success($"Đã lưu ảnh Mã QR thành công tại:\n{sfd.FileName}");
        }
    }
}
