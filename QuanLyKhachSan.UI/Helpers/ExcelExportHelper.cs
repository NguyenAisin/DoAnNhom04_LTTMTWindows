using ClosedXML.Excel;

namespace QuanLyKhachSan.UI.Helpers
{
    /// <summary>
    /// Xuất dữ liệu ra tập tin Excel (.xlsx) bằng thư viện ClosedXML (Bài 8 - Mục 8.2 Giáo trình HUTECH 2026).
    /// </summary>
    public static class ExcelExportHelper
    {
        public static void ExportGridToFile(DataGridView dgv, string reportTitle, string filePath)
        {
            var visibleCols = dgv.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            if (visibleCols.Count == 0)
                throw new InvalidOperationException("Không có cột dữ liệu hiển thị để xuất Excel.");

            using var workbook = new XLWorkbook();
            string sheetName = string.IsNullOrWhiteSpace(reportTitle)
                ? "DuLieu"
                : new string(reportTitle.Where(ch => !":\\/?*[]".Contains(ch)).Take(28).ToArray());
            if (string.IsNullOrWhiteSpace(sheetName)) sheetName = "BaoCao";

            var ws = workbook.Worksheets.Add(sheetName);

            // Dòng 1: Tiêu đề báo cáo
            ws.Cell(1, 1).Value = reportTitle.ToUpperInvariant();
            var titleRange = ws.Range(1, 1, 1, visibleCols.Count);
            titleRange.Merge();
            titleRange.Style.Font.Bold = true;
            titleRange.Style.Font.FontSize = 14;
            titleRange.Style.Font.FontColor = XLColor.FromHtml("#172B3A");
            titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Dòng 2: Thời gian kết xuất
            ws.Cell(2, 1).Value = $"Ngày xuất báo cáo: {DateTime.Now:dd/MM/yyyy HH:mm:ss} — Hệ thống Quản lý Khách sạn";
            var subRange = ws.Range(2, 1, 2, visibleCols.Count);
            subRange.Merge();
            subRange.Style.Font.Italic = true;
            subRange.Style.Font.FontColor = XLColor.FromHtml("#475569");
            subRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Dòng 4: Header bảng
            int headerRow = 4;
            for (int c = 0; c < visibleCols.Count; c++)
            {
                var cell = ws.Cell(headerRow, c + 1);
                cell.Value = visibleCols[c].HeaderText;
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#172B3A");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            }
            ws.Row(headerRow).Height = 24;

            // Ghi dữ liệu từng dòng
            int currentRow = headerRow + 1;
            var moneyCols = new HashSet<int>();

            foreach (DataGridViewRow gridRow in dgv.Rows)
            {
                if (gridRow.IsNewRow) continue;

                for (int c = 0; c < visibleCols.Count; c++)
                {
                    object? val = gridRow.Cells[visibleCols[c].Index].Value;
                    var cell = ws.Cell(currentRow, c + 1);

                    if (val == null || val == DBNull.Value)
                    {
                        cell.Value = "";
                    }
                    else if (val is decimal dec)
                    {
                        cell.Value = dec;
                        cell.Style.NumberFormat.Format = "#,##0";
                        moneyCols.Add(c + 1);
                    }
                    else if (val is double dbl)
                    {
                        cell.Value = dbl;
                        cell.Style.NumberFormat.Format = "#,##0.##";
                        moneyCols.Add(c + 1);
                    }
                    else if (val is int iVal)
                    {
                        cell.Value = iVal;
                        cell.Style.NumberFormat.Format = "#,##0";
                    }
                    else if (val is DateTime dt)
                    {
                        cell.Value = dt;
                        cell.Style.DateFormat.Format = "dd/MM/yyyy";
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }
                    else
                    {
                        cell.Value = val.ToString() ?? "";
                    }
                }

                if ((currentRow - headerRow) % 2 == 0)
                {
                    ws.Range(currentRow, 1, currentRow, visibleCols.Count)
                      .Style.Fill.BackgroundColor = XLColor.FromHtml("#F8FAFC");
                }
                currentRow++;
            }

            int lastDataRow = currentRow - 1;

            // Dòng Tổng cộng tự động bằng công thức SUM nếu có cột tiền tệ và có dữ liệu
            if (lastDataRow >= headerRow + 1 && moneyCols.Count > 0)
            {
                ws.Cell(currentRow, 1).Value = "TỔNG CỘNG";
                ws.Cell(currentRow, 1).Style.Font.Bold = true;
                foreach (int colIdx in moneyCols)
                {
                    string colLetter = ws.Column(colIdx).ColumnLetter();
                    var sumCell = ws.Cell(currentRow, colIdx);
                    sumCell.FormulaA1 = $"SUM({colLetter}{headerRow + 1}:{colLetter}{lastDataRow})";
                    sumCell.Style.NumberFormat.Format = "#,##0";
                    sumCell.Style.Font.Bold = true;
                }
                var totalRange = ws.Range(currentRow, 1, currentRow, visibleCols.Count);
                totalRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#DBEAFE");
                currentRow++;
            }

            int finalRow = Math.Max(headerRow, currentRow - 1);
            var tableBorderRange = ws.Range(headerRow, 1, finalRow, visibleCols.Count);
            tableBorderRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            tableBorderRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            tableBorderRange.Style.Border.OutsideBorderColor = XLColor.FromHtml("#CBD5E1");
            tableBorderRange.Style.Border.InsideBorderColor = XLColor.FromHtml("#CBD5E1");

            if (lastDataRow >= headerRow + 1)
                ws.Range(headerRow, 1, lastDataRow, visibleCols.Count).SetAutoFilter();

            ws.SheetView.FreezeRows(headerRow);
            ws.Columns().AdjustToContents();

            workbook.SaveAs(filePath);
        }

        public static void ExportGridWithDialog(DataGridView dgv, string reportTitle, string defaultFileName)
        {
            if (dgv.Rows.Count == 0)
            {
                DialogHelper.Warn("Bảng hiện chưa có dữ liệu để xuất ra tập tin Excel.");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = $"Xuất Excel — {reportTitle}",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                ExportGridToFile(dgv, reportTitle, sfd.FileName);
                DialogHelper.Success($"Đã xuất dữ liệu ra tập tin Excel (.xlsx) thành công!\nĐường dẫn: {sfd.FileName}");
            }
            catch (Exception ex)
            {
                DialogHelper.ShowException(ex, "Lỗi xuất Excel (ClosedXML)");
            }
        }
    }
}
