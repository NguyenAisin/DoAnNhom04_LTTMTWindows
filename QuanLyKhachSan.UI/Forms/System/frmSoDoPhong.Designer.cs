namespace QuanLyKhachSan.UI.Forms;

partial class frmSoDoPhong
{
    private System.ComponentModel.IContainer components = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private ComboBox zone = null!;
    private ComboBox state = null!;
    private TextBox search = null!;
    private Button reload = null!;
    private Button book = null!;
    private Label summary = null!;
    private FlowLayoutPanel rooms = null!;

    private void InitializeComponent()
    {
        zone = new ComboBox();
        state = new ComboBox();
        search = new TextBox();
        reload = new Button();
        book = new Button();
        summary = new Label();
        rooms = new FlowLayoutPanel();
        SuspendLayout();
        zone.Name = "zone";
        zone.Location = new Point(20, 19);
        zone.Size = new Size(157, 26);
        zone.TabIndex = 0;
        zone.DropDownStyle = ComboBoxStyle.DropDownList;
        state.Name = "state";
        state.Location = new Point(186, 19);
        state.Size = new Size(155, 26);
        state.TabIndex = 1;
        state.DropDownStyle = ComboBoxStyle.DropDownList;
        search.Name = "search";
        search.Location = new Point(350, 19);
        search.Size = new Size(190, 26);
        search.TabIndex = 2;
        reload.Name = "reload";
        reload.Location = new Point(552, 14);
        reload.Size = new Size(90, 34);
        reload.TabIndex = 3;
        reload.Text = "Làm mới";
        book.Name = "book";
        book.Location = new Point(652, 14);
        book.Size = new Size(144, 34);
        book.TabIndex = 4;
        book.Text = "+ Đặt phòng";
        summary.Name = "summary";
        summary.Location = new Point(20, 65);
        summary.Size = new Size(780, 24);
        summary.TabIndex = 5;
        rooms.Name = "rooms";
        rooms.Location = new Point(0, 98);
        rooms.Size = new Size(1060, 522);
        rooms.TabIndex = 6;
        rooms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rooms.AutoScroll = true;
        rooms.Padding = new Padding(12, 0, 0, 12);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1060, 620);
        Controls.Add(rooms);
        Controls.Add(summary);
        Controls.Add(book);
        Controls.Add(reload);
        Controls.Add(search);
        Controls.Add(state);
        Controls.Add(zone);
        Name = "frmSoDoPhong";
        Text = "Sơ đồ phòng";
        ResumeLayout(false);
    }
}
