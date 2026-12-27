using QuanLyKhachSan.BLL.Services;
using QuanLyKhachSan.UI.Helpers;


namespace QuanLyKhachSan.UI.Forms;

public partial class frmDatNhanh : Form
{
    private readonly DatPhongThanhToanService service = new();
    private readonly PhongKhuVucService inventory = new();
    private readonly string? initial;
    private int request;
    private bool ready;

    public frmDatNhanh(string maPhong) : this() => initial = maPhong;

    public frmDatNhanh()
    {
        InitializeComponent();
        BackColor = Color.White;
        UiTheme.Divider(heading);
        heading.Font = UiTheme.FontTitle;
        estimate.ForeColor = UiTheme.Primary;
        estimate.Font = UiTheme.FontButton;
        UiTheme.StylePrimaryButton(save);
        UiTheme.StyleInfoButton(add);
        UiTheme.StyleSecondaryButton(cancel);
        start.MinDate = DateTime.Today;
        end.MinDate = DateTime.Today.AddDays(1);
        save.Enabled = false;
        Load += async (_, _) =>
        {
            try
            {
                var items = await service.GetKhachHangLookupAsync();
                if (IsDisposed) return;
                UiTheme.BindLookup(customer, items);
                customer.SelectedIndex = -1;
                ready = true;
                await FilterAsync(initial);
            }
            catch (Exception ex) { DialogHelper.ShowException(ex); }
        };
        start.ValueChanged += async (_, _) =>
        {
            if (!ready) return;
            end.MinDate = start.Value.Date.AddDays(1);
            await FilterAsync(initial);
        };
        end.ValueChanged += async (_, _) => { if (ready) await FilterAsync(initial); };
        room.SelectedIndexChanged += (_, _) => UpdatePrice();
        add.Click += async (_, _) =>
        {
            using var editor = new frmKhachHangEdit();
            if (editor.ShowDialog(this) != DialogResult.OK) return;
            try { UiTheme.BindLookup(customer, await service.GetKhachHangLookupAsync(), editor.MaDaLuu()); }
            catch (Exception ex) { DialogHelper.ShowException(ex); }
        };
        save.Click += Save;
    }

    private void UpdatePrice()
    {
        var nights = (end.Value.Date - start.Value.Date).Days;
        var item = UiTheme.GetLookupItem(room);
        estimate.Text = item == null ? "Chưa chọn phòng" : $"{nights} đêm   •   {nights * item.ExtraPrice:N0} đ";
    }

    private async Task FilterAsync(string? preferred)
    {
        int id = ++request;
        save.Enabled = false;
        try
        {
            var list = await inventory.GetAvailablePhongLookupAsync(start.Value, end.Value);
            if (IsDisposed || id != request) return;
            UiTheme.BindLookup(room, list, preferred ?? UiTheme.GetLookupValue(room));
            if (preferred != null && !list.Any(x => x.Value == preferred)) room.SelectedIndex = -1;
            roomLabel.Text = list.Count == 0 ? "Không còn phòng trống trong khoảng ngày này" : $"Phòng còn trống ({list.Count})";
            UpdatePrice();
            save.Enabled = list.Count > 0;
        }
        catch (Exception ex) { if (id == request) DialogHelper.ShowException(ex); }
    }

    private async void Save(object? sender, EventArgs e)
    {
        Enabled = false;
        try
        {
            string id = await service.DatNhanhAsync(UiTheme.GetLookupValue(room), UiTheme.GetLookupValue(customer),
                start.Value, end.Value, deposit.Value);
            DialogHelper.Success($"Đã tạo phiếu {id} cho phòng {UiTheme.GetLookupValue(room)}.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { DialogHelper.ShowException(ex); }
        finally { Enabled = true; }
    }
}
