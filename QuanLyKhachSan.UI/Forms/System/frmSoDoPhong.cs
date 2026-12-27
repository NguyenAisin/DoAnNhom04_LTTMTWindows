using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.UI.Helpers;
using QuanLyKhachSan.DAL.Repositories;

namespace QuanLyKhachSan.UI.Forms;

public partial class frmSoDoPhong : Form
{
    private readonly DashboardService dashboard = new();
    private readonly DatPhongThanhToanService booking = new();
    private List<PhongTheoNgay> data = new();
    private bool loading;

    public frmSoDoPhong()
    {
        InitializeComponent();
        BackColor = UiTheme.PageBg;
        UiTheme.StylePrimaryButton(book);
        UiTheme.StyleInfoButton(reload);
        summary.Font = UiTheme.FontSection;
        summary.ForeColor = UiTheme.TextDark;
        UiTheme.Divider(summary);
        search.PlaceholderText = "Tìm phòng, khách, SĐT";
        state.Items.AddRange(new[] { "Tất cả trạng thái", "Trống", "Đã đặt trước", "Chờ nhận", "Đang lưu trú", "Đến hạn trả", "Quá hạn trả" });
        state.SelectedIndex = 0;
        search.TextChanged += (_, _) => DrawRooms();
        zone.SelectedIndexChanged += (_, _) => DrawRooms();
        state.SelectedIndexChanged += (_, _) => DrawRooms();
        Load += async (_, _) => await RefreshAsync();
        reload.Click += async (_, _) => await RefreshAsync();
        book.Click += async (_, _) => await OpenAsync(new frmDatNhanh());
        rooms.SizeChanged += (_, _) => ResizeGroups();
    }

    private async Task OpenAsync(Form dialog)
    {
        using (dialog)
            if (dialog.ShowDialog(this) == DialogResult.OK) await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (loading) return;
        loading = true;
        reload.Enabled = false;
        try
        {
            data = await dashboard.GetSoDoPhongAsync();
            if (IsDisposed) return;
            var previous = zone.Text;
            zone.Items.Clear();
            zone.Items.Add("Tất cả khu vực");
            foreach (var group in data.Select(x => x.KhuVuc ?? "Khác").Distinct().OrderBy(x => x))
                zone.Items.Add(group);
            zone.SelectedIndex = Math.Max(0, zone.Items.IndexOf(previous));
        }
        catch (Exception ex) { if (!IsDisposed) DialogHelper.ShowException(ex); }
        finally { loading = false; if (!IsDisposed) { reload.Enabled = true; DrawRooms(); } }
    }

    private int D(int size) => size * DeviceDpi / 96;
    private void ResizeGroups()
    {
        int width = Math.Max(D(210), rooms.ClientSize.Width - D(48));
        foreach (Control child in rooms.Controls)
            child.Width = child is Label ? width : width / Math.Max(1, width / D(223)) - D(12);
    }

    private void DrawRooms()
    {
        if (loading || IsDisposed) return;
        var list = data.Where(x => (zone.SelectedIndex <= 0 || (x.KhuVuc ?? "Khác") == zone.Text)
            && (state.SelectedIndex == 0 || x.TrangThai == state.Text)
            && $"{x.MaPhong} {x.SoPhong} {x.TenKH} {x.SDT}".Contains(search.Text.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList();
        summary.Text = list.Count == 0 ? "Không có phòng phù hợp" :
            $"{list.Count} phòng    /    {list.Count(x => x.TrangThai == "Trống")} trống    •    {list.Count(x => x.TrangThai == "Chờ nhận")} chờ nhận    •    {list.Count(x => x.TrangThai is "Đến hạn trả" or "Quá hạn trả")} cần trả";
        rooms.SuspendLayout();
        rooms.AutoScrollPosition = Point.Empty;
        while (rooms.Controls.Count > 0) rooms.Controls[0].Dispose();
        foreach (var group in list.GroupBy(x => x.KhuVuc ?? "Khác").OrderBy(g => g.Key))
        {
            var label = new Label { Text = $"{group.Key}    /    {group.Count()} phòng", Height = D(28),
                Font = UiTheme.FontSection, ForeColor = UiTheme.TextMuted, Margin = new Padding(D(6),D(12),0,0) };
            rooms.Controls.Add(label);
            rooms.SetFlowBreak(label, true);
            foreach (var item in group) rooms.Controls.Add(Card(item));
        }
        ResizeGroups();
        rooms.ResumeLayout(true);
        ResizeGroups();
    }

    private Control Card(PhongTheoNgay p)
    {
        var color = p.TrangThai switch
        {
            "Trống" => UiTheme.Primary, "Đã đặt trước" => Color.SaddleBrown,
            "Chờ nhận" => UiTheme.Warning, "Quá hạn trả" => Color.Firebrick,
            "Đến hạn trả" => Color.DarkSlateBlue, _ => Color.FromArgb(38, 89, 155)
        };
        var card = new Panel { BackColor = Color.White, Size = new Size(D(216), D(166)), Margin = new Padding(D(6)) };
        card.Paint += (_, e) =>
        {
            int width = D(2);
            const ButtonBorderStyle style = ButtonBorderStyle.Solid;
            ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle,
                color, width, style, color, width, style,
                color, width, style, color, width, style);
        };
        card.Resize += (_, _) => card.Invalidate();
        void Row(string text, int y, Font font, Color fg)
        {
            var label = new Label { AutoEllipsis = true, Text = text, Font = font, ForeColor = fg,
                Location = new Point(D(13),D(y)), Size = new Size(card.Width-D(26),D(27)),
                Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right };
            if (y == 67 && p.TenKH != null)
            {
                label.Cursor = Cursors.Hand;
                label.ForeColor = UiTheme.Primary;
                label.Click += (_, _) => DialogHelper.Info($"{p.TenKH}   •   {p.SDT}\nPhòng {p.SoPhong}   /   {p.MaPDP}\n{p.NgayNhan:dd/MM/yyyy} – {p.NgayTra:dd/MM/yyyy}", "Thông tin khách");
            }
            card.Controls.Add(label);
        }
        Row($"Phòng {p.SoPhong ?? p.MaPhong}", 12, UiTheme.FontTitle, UiTheme.TextDark);
        Row(p.TrangThai, 42, UiTheme.FontButton, color);
        Row(p.TenKH ?? $"{p.DonGia:N0} đ / đêm", 67, UiTheme.FontBody, UiTheme.TextDark);
        Row(p.MaPDP == null ? "Có thể đặt ngay" : $"{p.MaPDP}    {p.NgayNhan:dd/MM} – {p.NgayTra:dd/MM}", 90, UiTheme.FontBody, UiTheme.TextMuted);
        bool active = p.TrangThai is "Đang lưu trú" or "Quá hạn trả" or "Đến hạn trả";
        var action = new Button { Text = active ? "Trả phòng" : p.TrangThai switch
            { "Trống" => "Đặt phòng", "Chờ nhận" => "Nhận phòng", _ => "Xem phiếu" },
            Location = new Point(D(12), D(121)), Size = new Size(D(97), D(32)) };
        UiTheme.StyleButton(action, color);
        action.Click += async (_, _) =>
        {
            try
            {
                if (p.MaPDP == null) await OpenAsync(new frmDatNhanh(p.MaPhong));
                else if (active) await OpenAsync(new frmHoaDonEdit($"{p.MaPhong}|{p.MaPDP}"));
                else if (p.TrangThai == "Chờ nhận" && DialogHelper.Confirm($"Nhận phòng {p.SoPhong} cho {p.TenKH}?"))
                {
                    action.Enabled = false;
                    await booking.CheckInAsync(p.MaPhong, p.MaPDP);
                    await RefreshAsync();
                }
                else if (p.TrangThai != "Chờ nhận")
                    DialogHelper.Info($"{p.MaPDP}   •   Phòng {p.SoPhong}\n{p.TenKH}   /   {p.SDT}\n{p.NgayNhan:dd/MM/yyyy} – {p.NgayTra:dd/MM/yyyy}\n{p.DonGia:N0} đ / đêm");
            }
            catch (Exception ex) { DialogHelper.ShowException(ex); }
            finally { if (!action.IsDisposed) action.Enabled = true; }
        };
        card.Controls.Add(action);
        if (active)
        {
            var extra = new Button { Text = "Dịch vụ", Location = new Point(D(115), D(121)), Size = new Size(D(78),D(32)) };
            UiTheme.StyleButton(extra, UiTheme.PageBg, UiTheme.TextDark);
            extra.FlatAppearance.MouseOverBackColor = Color.LightCyan;
            extra.Click += async (_, _) =>
            {
                try
                {
                    var detail = (await booking.SearchCTPhieuDatPhongAsync(p.MaPDP!))
                        .Single(x => x.MaPDP == p.MaPDP && x.MaPhong == p.MaPhong);
                    if (!IsDisposed) await OpenAsync(new frmCTPhieuSuDungEdit(detail.MaPhieuSD));
                }
                catch (Exception ex) { DialogHelper.ShowException(ex); }
            };
            card.Controls.Add(extra);
        }
        return card;
    }
}
