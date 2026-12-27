namespace QuanLyKhachSan.UI.Helpers
{
    public static class UiTheme
    {
        public static readonly Color SidebarBg = Color.FromArgb(23, 43, 58);
        public static readonly Color SidebarHover = Color.FromArgb(35, 66, 78);
        public static readonly Color SidebarActive = Color.FromArgb(15, 118, 110);
        public static readonly Color HeaderBg = Color.White;
        public static readonly Color PageBg = Color.FromArgb(231, 238, 243);
        public static readonly Color CardBg = Color.White;

        public static readonly Color Primary = Color.FromArgb(15, 118, 110);
        public static readonly Color Success = Color.FromArgb(15, 118, 110);
        public static readonly Color Warning = Color.FromArgb(155, 81, 9);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Info = Color.FromArgb(32, 86, 108);
        public static readonly Color Purple = Color.FromArgb(55, 77, 99);
        public static readonly Color Secondary = Color.FromArgb(76, 96, 113);

        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(76, 96, 113);
        public static readonly Color BorderColor = Color.FromArgb(191, 206, 216);

        public static readonly Font FontTitle = new("Segoe UI Semibold", 14F, FontStyle.Bold);
        public static readonly Font FontSection = new("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        public static readonly Font FontBody = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontButton = new("Segoe UI Semibold", 9.25F, FontStyle.Bold);

        // Dùng cùng một đường phân cách cho thanh tiêu đề, vùng thao tác và chân bảng.
        public static void Divider(Control bar, bool top = false, bool accent = false)
        {
            bar.Paint += (_, e) =>
            {
                int y = top ? 0 : bar.ClientSize.Height - 1;
                using var pen = new Pen(BorderColor);
                e.Graphics.DrawLine(pen, 0, y, bar.ClientSize.Width, y);
                if (accent)
                {
                    int unit = Math.Max(1, bar.DeviceDpi / 96);
                    using var brush = new SolidBrush(Primary);
                    e.Graphics.FillRectangle(brush, 0, bar.Height / 4, 4 * unit, bar.Height / 2);
                }
            };
            bar.Resize += (_, _) => bar.Invalidate();
        }

        public static void Frame(Control surface)
        {
            surface.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics,
                surface.ClientRectangle, BorderColor, ButtonBorderStyle.Solid);
            surface.Resize += (_, _) => surface.Invalidate();
        }

        public static void StyleEditor(Form form)
        {
            form.BackColor = PageBg;
            foreach (var group in form.Controls.OfType<GroupBox>())
            {
                group.BackColor = CardBg;
                group.ForeColor = SidebarBg;
                foreach (var field in group.Controls.OfType<Label>())
                    if (field.Name.StartsWith("lblField")) field.ForeColor = TextMuted;
            }
        }

        public static void StyleNavigation(MenuStrip menu, ToolStrip tools, StatusStrip status, Panel header)
        {
            menu.ForeColor = tools.ForeColor = SidebarBg;
            tools.BackColor = Color.FromArgb(218, 231, 238);
            foreach (ToolStripItem item in tools.Items)
                if (item is ToolStripButton) item.Padding = new Padding(5, 3, 5, 3);
            Divider(menu);
            Divider(tools);
            Divider(status, top: true);
            Divider(header, accent: true);
        }

        public static void StyleButton(Button btn, Color bg, Color? fg = null)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = bg;
            btn.ForeColor = fg ?? Color.White;
            btn.Font = FontButton;
            if (btn.Name is "btnLamMoi" or "btnSua" or "btnXoa" or "btnHuy" or "btnThoat" or "btnCauHinhSQL" or "btnLogoutHeader" or "btnXuatExcel" or "btnXuatPdf")
            {
                btn.BackColor = Color.White;
                btn.ForeColor = btn.Name == "btnXoa" ? Color.Firebrick : TextDark;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(199, 213, 219);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 244, 243);
            }
            else btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(bg, .12f);
            btn.Cursor = Cursors.Hand;
        }

        public static void StylePrimaryButton(Button btn) => StyleButton(btn, Primary);
        public static void StyleSuccessButton(Button btn) => StyleButton(btn, Success);
        public static void StyleWarningButton(Button btn) => StyleButton(btn, Warning);
        public static void StyleDangerButton(Button btn) => StyleButton(btn, Danger);
        public static void StyleInfoButton(Button btn) => StyleButton(btn, Info);
        public static void StylePurpleButton(Button btn) => StyleButton(btn, Purple);
        public static void StyleSecondaryButton(Button btn) => StyleButton(btn, Secondary);

        public static void ArrangeToolbar(Panel panel, TextBox search, Label hint)
        {
            if (panel.Parent != null) panel.Parent.BackColor = PageBg;
            Divider(panel);
            if (hint.Parent != null)
            {
                hint.Parent.BackColor = Color.FromArgb(242, 247, 249);
                Divider(hint.Parent, top: true);
            }
            var order = new[] { "btnTimKiem", "btnLamMoi", "btnSua", "btnXoa", "btnXuatExcel", "btnInPdf", "btnMaQr", "btnThem" };
            var buttons = panel.Controls.OfType<Button>().OrderBy(x => Array.IndexOf(order, x.Name)).ToList();
            foreach (var btn in buttons)
            {
                btn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                btn.Text = btn.Name switch
                {
                    "btnXuatExcel" => "Excel", "btnMaQr" => "Mã QR", "btnInPdf" => "In PDF",
                    "btnLamMoi" => "Làm mới", "btnThem" => "+ Thêm mới", _ => btn.Text
                };
            }
            search.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            hint.AutoSize = true;
            void LayoutTools()
            {
                int D(int n) => n * panel.DeviceDpi / 96;
                int right = panel.ClientSize.Width - D(12);
                foreach (var btn in buttons.AsEnumerable().Reverse())
                {
                    int width = Math.Max(D(58), TextRenderer.MeasureText(btn.Text, btn.Font).Width + D(20));
                    btn.SetBounds(right - width, D(11), width, D(34));
                    right -= width + D(6);
                }
                search.Width = Math.Max(D(100), right - search.Left);
                hint.Visible = panel.Width > D(930);
                hint.Left = panel.Width - hint.Width - D(12);
            }
            panel.Resize += (_, _) => LayoutTools();
            panel.VisibleChanged += (_, _) => LayoutTools();
            LayoutTools();
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(191, 206, 216);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(213, 228, 235);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextDark;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(213, 228, 235);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextDark;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = FontBody;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 242, 235);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(14, 82, 79);
            dgv.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 246, 249);
            dgv.RowTemplate.Height = 39;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
        }

        private static void Dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is not DataGridView dgv) return;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                Type? t = col.ValueType;
                if (t == null) continue;
                Type u = Nullable.GetUnderlyingType(t) ?? t;
                if (u == typeof(decimal) || u == typeof(double) || u == typeof(float))
                {
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (u == typeof(int) || u == typeof(long))
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (u == typeof(DateTime))
                {
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        public static void AttachRightClickRowSelect(DataGridView dgv)
        {
            dgv.MouseDown -= Dgv_MouseDownSelectRow;
            dgv.MouseDown += Dgv_MouseDownSelectRow;
        }

        private static void Dgv_MouseDownSelectRow(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || sender is not DataGridView dgv) return;
            var hit = dgv.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0 && hit.RowIndex < dgv.Rows.Count)
            {
                dgv.ClearSelection();
                dgv.Rows[hit.RowIndex].Selected = true;
                int firstVisibleCol = 0;
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (col.Visible) { firstVisibleCol = col.Index; break; }
                }
                if (dgv.Columns.Count > firstVisibleCol)
                    dgv.CurrentCell = dgv.Rows[hit.RowIndex].Cells[firstVisibleCol];
            }
        }

        public static void BindLookup(ComboBox cbo, System.Collections.Generic.List<QuanLyKhachSan.DAL.Models.LookupOption> items, string? selectedValue = null)
        {
            // Người dùng có thể đóng form trong khi truy vấn đang chạy.
            if (cbo.IsDisposed || cbo.Disposing) return;
            cbo.DataSource = null;
            cbo.DisplayMember = "Display";
            cbo.ValueMember = "Value";
            cbo.DataSource = items;

            if (!string.IsNullOrWhiteSpace(selectedValue))
            {
                var found = items.FirstOrDefault(x => string.Equals(x.Value, selectedValue, StringComparison.OrdinalIgnoreCase));
                if (found != null)
                {
                    cbo.SelectedItem = found;
                    return;
                }
            }
            if (cbo.Items.Count > 0) cbo.SelectedIndex = 0;
        }

        public static string GetLookupValue(ComboBox cbo)
            => (cbo.SelectedItem as QuanLyKhachSan.DAL.Models.LookupOption)?.Value ?? "";

        public static QuanLyKhachSan.DAL.Models.LookupOption? GetLookupItem(ComboBox cbo)
            => cbo.SelectedItem as QuanLyKhachSan.DAL.Models.LookupOption;
    }
}
