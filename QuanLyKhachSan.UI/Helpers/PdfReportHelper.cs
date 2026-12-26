using QuanLyKhachSan.DAL.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace QuanLyKhachSan.UI.Helpers
{
    /// <summary>
    /// Xuất Hóa đơn thanh toán và Báo cáo doanh thu ra PDF bằng QuestPDF (Bài 8 - Mục 8.3 Giáo trình HUTECH 2026).
    /// </summary>
    public static class PdfReportHelper
    {
        public static void EnsureLicenseConfigured()
        {
            QuestPDF.Settings.License = LicenseType.Community;
            QuestPDF.Settings.UseSystemFonts = true;
            QuestPDF.Settings.ThrowOnMissingFontFamilies = false;
        }

        public static void ExportHoaDonToFile(HoaDonView hd, string filePath)
        {
            EnsureLicenseConfigured();
            string qrPayload = QrCodeHelper.BuildInvoiceQrPayload(
                hd.MaHD, hd.NgayLap, hd.MaPhong, hd.MaPDP, hd.TenKH, hd.ThanhTien);
            byte[] qrPng = QrCodeHelper.GeneratePngBytes(qrPayload, 8);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(36);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(11).FontColor(Colors.Grey.Darken4));

                    // HEADER
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("QUẢN LÝ KHÁCH SẠN")
                                .FontSize(15).Bold().FontColor(Colors.Teal.Darken3);
                            col.Item().Text("Bộ phận lễ tân").FontSize(10).FontColor(Colors.Grey.Darken1);
                            col.Item().PaddingTop(8).Text("HÓA ĐƠN THANH TOÁN KHÁCH SẠN")
                                .FontSize(18).Bold().FontColor(Colors.Teal.Darken4);
                            col.Item().Text($"Số hóa đơn: {hd.MaHD}   |   Ngày lập: {hd.NgayLap:dd/MM/yyyy}").SemiBold();
                        });

                        row.ConstantItem(95).Column(col =>
                        {
                            col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Image(qrPng);
                            col.Item().AlignCenter().Text("Mã QR đối soát").FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                    });

                    // CONTENT
                    page.Content().PaddingVertical(16).Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Background(Colors.Teal.Lighten5).Border(1).BorderColor(Colors.Teal.Lighten3).Padding(12).Column(info =>
                        {
                            info.Spacing(4);
                            info.Item().Text("THÔNG TIN KHÁCH HÀNG & LƯU TRÚ").Bold().FontColor(Colors.Teal.Darken3);
                            info.Item().Text($"• Khách hàng lưu trú: {hd.TenKH}");
                            info.Item().Text($"• Mã phòng: {hd.MaPhong}   |   Mã phiếu đặt phòng: {hd.MaPDP}");
                            info.Item().Text($"• Nhân viên lập hóa đơn: {hd.NhanVienLap} ({hd.MaNV})");
                        });

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(45);
                                cols.RelativeColumn(3);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                static IContainer HeaderStyle(IContainer c) =>
                                    c.Background(Colors.Teal.Darken3).PaddingVertical(7).PaddingHorizontal(8);

                                header.Cell().Element(HeaderStyle).AlignCenter().Text("STT").Bold().FontColor(Colors.White);
                                header.Cell().Element(HeaderStyle).Text("Nội dung thanh toán").Bold().FontColor(Colors.White);
                                header.Cell().Element(HeaderStyle).AlignRight().Text("Đơn giá phòng").Bold().FontColor(Colors.White);
                                header.Cell().Element(HeaderStyle).AlignRight().Text("Thành tiền (VNĐ)").Bold().FontColor(Colors.White);
                            });

                            static IContainer BodyStyle(IContainer c) =>
                                c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(8).PaddingHorizontal(8);

                            table.Cell().Element(BodyStyle).AlignCenter().Text("1");
                            table.Cell().Element(BodyStyle).Text($"Thanh toán lưu trú & dịch vụ phòng {hd.MaPhong} (Phiếu {hd.MaPDP})");
                            table.Cell().Element(BodyStyle).AlignRight().Text($"{hd.DonGia:N0}");
                            table.Cell().Element(BodyStyle).AlignRight().Text($"{hd.ThanhTien:N0}").Bold();
                        });

                        col.Item().AlignRight().Background(Colors.Green.Lighten5).Border(1).BorderColor(Colors.Green.Lighten2)
                            .PaddingVertical(10).PaddingHorizontal(16).Row(r =>
                            {
                                r.AutoItem().Text("TỔNG SỐ TIỀN THANH TOÁN:  ").Bold().FontSize(12);
                                r.AutoItem().Text($"{hd.ThanhTien:N0} VNĐ").Bold().FontSize(14).FontColor(Colors.Green.Darken3);
                            });

                        col.Item().PaddingTop(28).Row(sig =>
                        {
                            sig.RelativeItem().AlignCenter().Column(c =>
                            {
                                c.Item().Text("KHÁCH HÀNG").Bold();
                                c.Item().Text("(Ký, ghi rõ họ tên)").Italic().FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().PaddingTop(45).Text(hd.TenKH).SemiBold();
                            });
                            sig.RelativeItem().AlignCenter().Column(c =>
                            {
                                c.Item().Text("NHÂN VIÊN THU NGÂN").Bold();
                                c.Item().Text("(Ký, ghi rõ họ tên)").Italic().FontSize(9).FontColor(Colors.Grey.Darken1);
                                c.Item().PaddingTop(45).Text(hd.NhanVienLap).SemiBold();
                            });
                        });
                    });

                    // FOOTER
                    page.Footer().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(6).Row(f =>
                    {
                        f.RelativeItem().Text($"Xuất từ phần mềm Quản lý Khách sạn lúc {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken1);
                        f.AutoItem().Text(txt =>
                        {
                            txt.Span("Trang ").FontSize(9);
                            txt.CurrentPageNumber().FontSize(9);
                            txt.Span(" / ").FontSize(9);
                            txt.TotalPages().FontSize(9);
                        });
                    });
                });
            }).GeneratePdf(filePath);
        }

        public static void ExportHoaDonWithDialog(HoaDonView hd)
        {
            using var sfd = new SaveFileDialog
            {
                Title = $"Xuất Hóa đơn PDF — {hd.MaHD}",
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = $"HoaDon_{hd.MaHD}_{DateTime.Now:yyyyMMdd}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExportHoaDonToFile(hd, sfd.FileName);
                DialogHelper.Success($"Đã kết xuất Hóa đơn PDF thành công!\nĐường dẫn: {sfd.FileName}");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Lỗi xuất PDF (QuestPDF)");
            }
        }

        public static void ExportBaoCaoDoanhThuToFile(DashboardStats stats, List<RecentTransactionItem> items, string filePath)
        {
            EnsureLicenseConfigured();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(32);
                    page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10.5f).FontColor(Colors.Grey.Darken4));

                    page.Header().BorderBottom(2).BorderColor(Colors.Teal.Darken3).PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("BÁO CÁO TỔNG HỢP CÔNG SUẤT & DOANH THU KHÁCH SẠN")
                                .FontSize(15).Bold().FontColor(Colors.Teal.Darken3);
                            col.Item().Text($"Ngày kết xuất: {DateTime.Now:dd/MM/yyyy HH:mm} — Cơ sở dữ liệu: QLKhachSan")
                                .FontSize(9.5f).FontColor(Colors.Grey.Darken1);
                        });
                    });

                    page.Content().PaddingVertical(14).Column(col =>
                    {
                        col.Spacing(12);

                        // 3 hộp KPI tổng hợp
                        col.Item().Row(kpi =>
                        {
                            kpi.Spacing(10);
                            kpi.RelativeItem().Background(Colors.Teal.Lighten5).Border(1).BorderColor(Colors.Teal.Lighten3).Padding(10).Column(c =>
                            {
                                c.Item().Text("CÔNG SUẤT PHÒNG").FontSize(9).Bold().FontColor(Colors.Teal.Darken3);
                                c.Item().Text($"{stats.PhongDangO} đang ở / {stats.TongSoPhong} phòng").FontSize(13).Bold();
                                c.Item().Text($"Phòng trống: {stats.PhongTrong}").FontSize(9);
                            });
                            kpi.RelativeItem().Background(Colors.Orange.Lighten5).Border(1).BorderColor(Colors.Orange.Lighten3).Padding(10).Column(c =>
                            {
                                c.Item().Text("KHÁCH HÀNG & HÓA ĐƠN").FontSize(9).Bold().FontColor(Colors.Orange.Darken3);
                                c.Item().Text($"{stats.TongKhachHang} khách | {stats.TongHoaDon} HĐ").FontSize(13).Bold();
                                c.Item().Text($"Danh mục dịch vụ: {stats.TongDichVu}").FontSize(9);
                            });
                            kpi.RelativeItem().Background(Colors.Green.Lighten5).Border(1).BorderColor(Colors.Green.Lighten3).Padding(10).Column(c =>
                            {
                                c.Item().Text("TỔNG DOANH THU").FontSize(9).Bold().FontColor(Colors.Green.Darken3);
                                c.Item().Text($"{stats.TongDoanhThu:N0} VNĐ").FontSize(13).Bold().FontColor(Colors.Green.Darken3);
                                c.Item().Text($"HĐ: {stats.DoanhThuHoaDon:N0} | DV: {stats.DoanhThuPhieuThuDV:N0}").FontSize(8.5f);
                            });
                        });

                        col.Item().PaddingTop(4).Text("DANH SÁCH CHỨNG TỪ DOANH THU GẦN ĐÂY").Bold().FontSize(12).FontColor(Colors.Teal.Darken3);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(35);
                                cols.RelativeColumn(2);
                                cols.RelativeColumn(1.4f);
                                cols.RelativeColumn(1.5f);
                                cols.RelativeColumn(1.2f);
                                cols.RelativeColumn(2.4f);
                                cols.RelativeColumn(1.8f);
                            });

                            table.Header(h =>
                            {
                                static IContainer HCell(IContainer c) => c.Background(Colors.Teal.Darken3).Padding(6);
                                h.Cell().Element(HCell).AlignCenter().Text("#").Bold().FontColor(Colors.White);
                                h.Cell().Element(HCell).Text("Loại CT").Bold().FontColor(Colors.White);
                                h.Cell().Element(HCell).Text("Mã CT").Bold().FontColor(Colors.White);
                                h.Cell().Element(HCell).AlignCenter().Text("Ngày").Bold().FontColor(Colors.White);
                                h.Cell().Element(HCell).AlignCenter().Text("Phòng").Bold().FontColor(Colors.White);
                                h.Cell().Element(HCell).Text("Khách hàng").Bold().FontColor(Colors.White);
                                h.Cell().Element(HCell).AlignRight().Text("Số tiền (VNĐ)").Bold().FontColor(Colors.White);
                            });

                            for (int i = 0; i < items.Count; i++)
                            {
                                var it = items[i];
                                string bg = i % 2 == 1 ? Colors.Grey.Lighten4 : Colors.White;
                                IContainer BCell(IContainer c) => c.Background(bg).BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);

                                table.Cell().Element(BCell).AlignCenter().Text($"{i + 1}");
                                table.Cell().Element(BCell).Text(it.Loai);
                                table.Cell().Element(BCell).Text(it.MaChungTu);
                                table.Cell().Element(BCell).AlignCenter().Text($"{it.Ngay:dd/MM/yyyy}");
                                table.Cell().Element(BCell).AlignCenter().Text(it.MaPhong);
                                table.Cell().Element(BCell).Text(it.TenKH);
                                table.Cell().Element(BCell).AlignRight().Text($"{it.SoTien:N0}").SemiBold();
                            }
                        });
                    });

                    page.Footer().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(6).Row(f =>
                    {
                        f.RelativeItem().Text("Hệ thống Quản lý Khách sạn — Báo cáo nội bộ").FontSize(9).FontColor(Colors.Grey.Darken1);
                        f.AutoItem().Text(txt =>
                        {
                            txt.Span("Trang ").FontSize(9);
                            txt.CurrentPageNumber().FontSize(9);
                            txt.Span(" / ").FontSize(9);
                            txt.TotalPages().FontSize(9);
                        });
                    });
                });
            }).GeneratePdf(filePath);
        }

        public static void ExportBaoCaoDoanhThuWithDialog(DashboardStats stats, List<RecentTransactionItem> items)
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Xuất Báo cáo Doanh thu Khách sạn (.pdf)",
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = $"BaoCaoDoanhThu_QLKhachSan_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExportBaoCaoDoanhThuToFile(stats, items, sfd.FileName);
                DialogHelper.Success($"Đã xuất Báo cáo Doanh thu PDF thành công!\nĐường dẫn: {sfd.FileName}");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Lỗi xuất Báo cáo PDF (QuestPDF)");
            }
        }
    }
}
