using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace RecallFrame.WinForms.Forms.Platform;

// The menu is isolated from the Designer so the original form/layout is preserved.
// Keep this file in RecallFrame.WinForms/Forms/Platform next to MainForm.cs.
public partial class MainForm
{
    // Keep the menu outline and the sidebar/content separator identical.
    private static Color WorkspaceDividerColor = Color.FromArgb(176, 191, 210);
    private const int SidebarDividerThickness = 2;

    // WinForms creates an MdiClient with a native sunken (3D) border.
    // That dark border was visible to the right of the sidebar and below
    // the MenuStrip, on top of our matching slate-colored separators.
    private const int GwlStyle = -16;
    private const int GwlExStyle = -20;
    private const int WsBorder = 0x00800000;
    private const int WsExClientEdge = 0x00000200;
    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpNoActivate = 0x0010;
    private const uint SwpFrameChanged = 0x0020;

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
    private static extern int SetWindowLong(IntPtr window, int index, int value);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(
        IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);

    private void RemoveNativeMdiBorder()
    {
        MdiClient? client = Controls.OfType<MdiClient>().FirstOrDefault();
        if (client is null || client.IsDisposed)
            return;

        // Ensure this stays flat if Windows recreates the MDI window handle.
        client.HandleCreated += (_, _) =>
        {
            if (!client.IsDisposed)
                FlattenMdiClient(client);
        };

        FlattenMdiClient(client);
    }

    private static void FlattenMdiClient(MdiClient client)
    {
        if (client.IsDisposed || !client.IsHandleCreated)
            return;

        IntPtr handle = client.Handle;
        int exStyle = GetWindowLong(handle, GwlExStyle);
        int style = GetWindowLong(handle, GwlStyle);
        bool changed = false;

        if ((exStyle & WsExClientEdge) != 0)
        {
            SetWindowLong(handle, GwlExStyle, exStyle & ~WsExClientEdge);
            changed = true;
        }

        if ((style & WsBorder) != 0)
        {
            SetWindowLong(handle, GwlStyle, style & ~WsBorder);
            changed = true;
        }

        if (changed)
            SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0,
                SwpNoSize | SwpNoMove | SwpNoZOrder | SwpNoActivate | SwpFrameChanged);
    }

    private void ConfigureRecallFrameMenu()
    {
        // MdiClient's system-drawn 3D frame is separate from the menu renderer.
        // Hook the shown event because MainForm_Load initializes the MDI surface.
        Shown += (_, _) => RemoveNativeMdiBorder();

        // The Designer creates the original File/Navigate/Window/Help items.
        // Replace only the visible menu items, not the MenuStrip or the MDI shell.
        mainMenuStrip.SuspendLayout();
        try
        {
            mainMenuStrip.Items.Clear();
            // The Designer keeps AutoSize enabled by default. With an undocked
            // MenuStrip that makes its actual width stop after "Help", revealing
            // the form's gray background. MainForm.LayoutWorkspaceArea already
            // sets the correct full-width Bounds, so allow that width to stick.
            mainMenuStrip.AutoSize = false;
            mainMenuStrip.Dock = DockStyle.None;
            mainMenuStrip.GripStyle = ToolStripGripStyle.Hidden;
            mainMenuStrip.Font = new Font("Segoe UI", 9.5f);
            mainMenuStrip.BackColor = Color.FromArgb(232, 238, 246);
            mainMenuStrip.ForeColor = Color.FromArgb(43, 62, 84);
            mainMenuStrip.Padding = new Padding(8, 2, 4, 2);
            mainMenuStrip.ShowItemToolTips = true;
            // Paint the entire top strip in one light slate shade. Dropdowns
            // still use the normal Windows Forms professional appearance.
            mainMenuStrip.Renderer = new UniformMenuStripRenderer();

            // The resizable Splitter is the vertical line between the sidebar
            // and all pages. Its Designer color used to differ from menu lines.
            // Use the SAME divider color, with the same 2px thickness as the menu horizontal lines.
            sidebarSplitter.BackColor = WorkspaceDividerColor;
            sidebarSplitter.Width = SidebarDividerThickness;

            // Continue the menu's 2px TOP divider across the branding area.
            // Paint on brandingPanel (rather than sidebarPanel), because the
            // branding panel covers the sidebar's upper edge.
            brandingPanel.Paint += (_, e) =>
            {
                using var lineBrush = new SolidBrush(WorkspaceDividerColor);
                e.Graphics.FillRectangle(lineBrush, 0, 0,
                    brandingPanel.ClientSize.Width, SidebarDividerThickness);
            };
            brandingPanel.Invalidate();

            ToolStripMenuItem file = NewMenu("&File");
            file.DropDownItems.Add(MenuAction("Screenshot Sources", "folder",
                navigationService.OpenScreenshotSources,
                "Choose which folder RecallFrame monitors."));
            file.DropDownItems.Add(MenuAction("Sync Now", "refresh",
                async () => await SyncNowFromMenuAsync(),
                "Scan your saved screenshot folder and refresh Home.",
                Keys.Control | Keys.R));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(MenuAction("Preferences", "settings",
                ShowSettingsPendingMessage,
                "Switch between Light and Dark, and adjust navigation font size.",
                Keys.Control | Keys.Oemcomma));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(MenuAction("Exit", "exit", Close,
                "Close RecallFrame (with its unsaved changes prompt)."));

            ToolStripMenuItem library = NewMenu("&Library");
            library.DropDownItems.Add(MenuAction("Home", "home",
                () => NavigateFrom(homeButton, navigationService.OpenHome),
                "Recent screenshots and sync controls.",
                Keys.Control | Keys.H));
            library.DropDownItems.Add(MenuAction("Smart Search", "search",
                () => NavigateFrom(searchButton, navigationService.OpenSmartSearch),
                "Search your screenshot library.",
                Keys.Control | Keys.F));
            library.DropDownItems.Add(new ToolStripSeparator());
            library.DropDownItems.Add(MenuAction("Collections", "collections",
                () => NavigateFrom(collectionsButton, navigationService.OpenCollections),
                "Organize screenshots into collections."));
            library.DropDownItems.Add(MenuAction("Favorites", "star",
                () => NavigateFrom(favoritesButton, navigationService.OpenFavorites),
                "View favorite screenshots."));
            library.DropDownItems.Add(MenuAction("Statistics", "stats",
                () => NavigateFrom(statisticsButton, navigationService.OpenStatistics),
                "View your library statistics."));

            ToolStripMenuItem tools = NewMenu("&Tools");
            tools.DropDownItems.Add(MenuAction("AI Description", "sparkles",
                navigationService.OpenAiTools,
                "Choose a screenshot for its AI Description screen."));
            tools.DropDownItems.Add(MenuAction("Processing Status", "processing",
                navigationService.OpenProcessingStatus,
                "View OCR jobs and retry failed jobs."));

            ToolStripMenuItem help = NewMenu("&Help");
            help.DropDownItems.Add(MenuAction("User Guide", "help",
                ShowRecallFrameGuide,
                "Quick instructions for common RecallFrame tasks.",
                Keys.F1));
            help.DropDownItems.Add(MenuAction("Contact Us...", "mail",
                navigationService.OpenContactUs,
                "Report a problem, suggest a feature, or ask a question."));
            help.DropDownItems.Add(new ToolStripSeparator());
            help.DropDownItems.Add(MenuAction("About RecallFrame", "info",
                () => helpMenuItem_Click(this, EventArgs.Empty),
                "Information about this application."));

            mainMenuStrip.Items.AddRange(new ToolStripItem[]
            {
                file, library, tools, help
            });
        }
        finally
        {
            mainMenuStrip.ResumeLayout(true);
        }
    }

    // The renderer colors only the top MenuStrip; submenus remain conventional.
    private sealed class UniformMenuStripRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color BarColor = Color.FromArgb(232, 238, 246);
        private static readonly Color DividerColor = WorkspaceDividerColor;
        // Subtle slate hover instead of the Windows blue selection rectangle.
        private static readonly Color HoverColor = Color.FromArgb(218, 227, 238);

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            // Apply this only to File / Library / Tools / Help. Dropdown entries
            // keep their existing renderer and behavior.
            if (e.Item.Owner is MenuStrip)
            {
                var bounds = new Rectangle(Point.Empty, e.Item.Size);
                using var brush = new SolidBrush(
                    e.Item.Selected ? HoverColor : BarColor);
                e.Graphics.FillRectangle(brush, bounds);
                return;
            }

            base.OnRenderMenuItemBackground(e);
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is MenuStrip)
            {
                using var brush = new SolidBrush(BarColor);
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
                return;
            }

            base.OnRenderToolStripBackground(e);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is MenuStrip)
            {
                // Strong divider ABOVE the menu: separates File / Library / Tools / Help
                // from the Windows title bar. Keep the existing subtle bottom edge.
                int height = e.ToolStrip.ClientSize.Height;
                int width = e.ToolStrip.ClientSize.Width;
                if (height >= 3 && width > 0)
                {
                    using var dividerBrush = new SolidBrush(DividerColor);
                    // Match the upper and lower menu dividers (2 px each).
                    const int horizontalThickness = 2;
                    e.Graphics.FillRectangle(dividerBrush, 0, 0, width, horizontalThickness);
                    e.Graphics.FillRectangle(dividerBrush, 0, height - horizontalThickness,
                        width, horizontalThickness);

                    // DO NOT draw a left border here: the sidebarSplitter
                    // already occupies the two pixels immediately to the left.
                    // Painting another 2px beside it made the seam appear 4px wide.
                }
                return;
            }

            base.OnRenderToolStripBorder(e);
        }
    }

    private static ToolStripMenuItem NewMenu(string title)
    {
        return new ToolStripMenuItem(title)
        {
            ForeColor = Color.FromArgb(45, 63, 86),
            Padding = new Padding(8, 2, 8, 2)
        };
    }

    private static ToolStripMenuItem MenuAction(
        string title, string iconName, Action handler, string tooltip,
        Keys shortcut = Keys.None)
    {
        var item = new ToolStripMenuItem(title)
        {
            Image = CreateLineIcon(iconName),
            ImageScaling = ToolStripItemImageScaling.None,
            ToolTipText = tooltip,
            ShortcutKeys = shortcut,
            ShowShortcutKeys = shortcut != Keys.None,
            AutoSize = true,
            Padding = new Padding(4, 4, 12, 4)
        };
        item.Click += (_, _) => handler();
        return item;
    }

    private async Task SyncNowFromMenuAsync()
    {
        if (IsDisposed || Disposing)
            return;

        // Reuse Home's existing scan + UI refresh and the existing shared monitor.
        // The menu switches to Home so the newly indexed screenshots are visible.
        navigationService.OpenHome();
        HomeForm? home = MdiChildren.OfType<HomeForm>()
            .FirstOrDefault(page => !page.IsDisposed);

        if (home is null)
        {
            MessageBox.Show(this, "Could not open Home for synchronization.",
                "RecallFrame", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            await home.SyncFromMenuAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show(this, ex.Message, "RecallFrame - Sync",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ShowRecallFrameGuide()
    {
        using var guide = new Form
        {
            Text = "RecallFrame | User Guide",
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.Sizable,
            MinimumSize = new Size(520, 400),
            ClientSize = new Size(670, 520),
            ShowInTaskbar = false,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 10f)
        };

        var content = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 10f),
            ScrollBars = RichTextBoxScrollBars.Vertical,
            DetectUrls = false,
            TabStop = false,
            Text =
                "RECALLFRAME — QUICK USER GUIDE\n\n" +
                "1. Add screenshots\n" +
                "   Open File > Screenshot Sources and choose a folder. " +
                "Configure monitoring there.\n\n" +
                "2. Scan now\n" +
                "   Use File > Sync Now (Ctrl+R) to scan the selected folder. " +
                "The latest images appear on Home.\n\n" +
                "3. Find an image\n" +
                "   RecallFrame extracts Arabic and English text from queued screenshots automatically. " +
                "Type a remembered word on Home and press Enter, or use Library > Smart Search (Ctrl+F) " +
                "and select OCR text to search your library.\n\n" +
                "4. Organize your library\n" +
                "   Use Collections to group screenshots and Favorites to mark key items. " +
                "Opening a screenshot shows its details.\n\n" +
                "5. Review OCR work\n" +
                "   Use Tools > Processing Status to review Pending, Completed, " +
                "or Failed jobs. Retry is available for failed jobs.\n\n" +
                "6. Optional AI descriptions\n" +
                "   Use Tools > AI Description and choose an image. " +
                "Generating a Gemini description requires setup and your approval. " +
                "For automatic descriptions, use Settings > Automatic descriptions and approve the active folder. " +
                "To find saved descriptions, select AI descriptions in Smart Search.\n\n" +
                "SHORTCUTS\n" +
                "Ctrl+H  Home\n" +
                "Ctrl+F  Smart Search\n" +
                "Ctrl+R  Sync Now\n" +
                "Ctrl+,   Preferences\n" +
                "F1          User Guide\n"
        };

        var close = new Button
        {
            Text = "Close",
            Dock = DockStyle.Right,
            Width = 110,
            DialogResult = DialogResult.OK,
            FlatStyle = FlatStyle.Flat
        };
        close.FlatAppearance.BorderColor = Color.FromArgb(207, 217, 229);
        var footer = new Panel { Dock = DockStyle.Bottom, Height = 58, Padding = new Padding(16, 10, 18, 10) };
        footer.Controls.Add(close);
        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(25, 22, 25, 12) };
        body.Controls.Add(content);
        guide.Controls.Add(body);
        guide.Controls.Add(footer);
        guide.AcceptButton = close;
        guide.ShowDialog(this);
    }

    // Each icon is generated locally at runtime: no PNG, SVG, font package,
    // network download, or external dependency is needed.
    private static Bitmap CreateLineIcon(string kind)
    {
        var bitmap = new Bitmap(18, 18);
        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(52, 108, 177), 1.65f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        switch (kind)
        {
            case "folder":
                g.DrawLines(pen, new[] { new PointF(2, 6), new PointF(2, 14),
                    new PointF(16, 14), new PointF(16, 5), new PointF(9, 5),
                    new PointF(7, 3.5f), new PointF(2, 3.5f), new PointF(2, 6) });
                break;
            case "refresh":
                g.DrawArc(pen, 3, 3, 12, 12, 45, 285);
                g.DrawLines(pen, new[] { new PointF(13, 2.9f),
                    new PointF(15.5f, 3.5f), new PointF(15, 6.3f) });
                break;
            case "settings":
                g.DrawEllipse(pen, 3.4f, 3.4f, 11.2f, 11.2f);
                g.DrawEllipse(pen, 7.1f, 7.1f, 3.8f, 3.8f);
                for (int i = 0; i < 8; i++)
                {
                    double a = i * Math.PI / 4;
                    float x1 = 9 + (float)(5.6 * Math.Cos(a));
                    float y1 = 9 + (float)(5.6 * Math.Sin(a));
                    float x2 = 9 + (float)(7.0 * Math.Cos(a));
                    float y2 = 9 + (float)(7.0 * Math.Sin(a));
                    g.DrawLine(pen, x1, y1, x2, y2);
                }
                break;
            case "exit":
                g.DrawRectangle(pen, 2.3f, 3.0f, 8.4f, 12.0f);
                g.DrawLine(pen, 7.5f, 9f, 16f, 9f);
                g.DrawLines(pen, new[] { new PointF(12.5f, 5.8f),
                    new PointF(16f, 9f), new PointF(12.5f, 12.2f) });
                break;
            case "home":
                g.DrawLines(pen, new[] { new PointF(2, 8.2f),
                    new PointF(9, 2.7f), new PointF(16, 8.2f) });
                g.DrawLines(pen, new[] { new PointF(4, 8), new PointF(4, 15),
                    new PointF(14, 15), new PointF(14, 8) });
                g.DrawRectangle(pen, 7.5f, 10.4f, 3f, 4.6f);
                break;
            case "search":
                g.DrawEllipse(pen, 3, 2.8f, 9.2f, 9.2f);
                g.DrawLine(pen, 11f, 11f, 16f, 16f);
                break;
            case "collections":
                g.DrawRectangle(pen, 2, 3, 6, 5);
                g.DrawRectangle(pen, 10, 3, 6, 5);
                g.DrawRectangle(pen, 2, 10, 6, 5);
                g.DrawRectangle(pen, 10, 10, 6, 5);
                break;
            case "star":
                var points = new PointF[10];
                for (int i = 0; i < points.Length; i++)
                {
                    double a = -Math.PI / 2 + i * Math.PI / 5;
                    float r = i % 2 == 0 ? 7f : 3.2f;
                    points[i] = new PointF(9 + r * (float)Math.Cos(a),
                        9 + r * (float)Math.Sin(a));
                }
                g.DrawPolygon(pen, points);
                break;
            case "stats":
                g.DrawRectangle(pen, 2.5f, 9.5f, 2.5f, 5.5f);
                g.DrawRectangle(pen, 7.5f, 6.5f, 2.5f, 8.5f);
                g.DrawRectangle(pen, 12.5f, 3.5f, 2.5f, 11.5f);
                break;
            case "sparkles":
                g.DrawLine(pen, 9, 2, 9, 15);
                g.DrawLine(pen, 3, 8.5f, 15, 8.5f);
                g.DrawLine(pen, 5, 4.5f, 13, 12.5f);
                g.DrawLine(pen, 13, 4.5f, 5, 12.5f);
                break;
            case "processing":
                for (int i = 0; i < 3; i++)
                {
                    float y = 4f + i * 5f;
                    g.DrawRectangle(pen, 2.5f, y - 1.2f, 2.3f, 2.3f);
                    g.DrawLine(pen, 8, y, 16, y);
                }
                break;
            case "help":
                g.DrawEllipse(pen, 2.5f, 2.5f, 13f, 13f);
                using (var font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Pixel))
                    g.DrawString("?", font, Brushes.SteelBlue, 6.1f, 3f);
                break;
            case "mail":
                g.DrawRectangle(pen, 2.5f, 4.5f, 13f, 9f);
                g.DrawLines(pen, new[] { new PointF(2.8f, 5f),
                    new PointF(9f, 10f), new PointF(15.2f, 5f) });
                break;
            case "info":
                g.DrawEllipse(pen, 2.5f, 2.5f, 13f, 13f);
                g.DrawLine(pen, 9, 7.5f, 9, 12.5f);
                g.DrawEllipse(pen, 8.6f, 5, .8f, .8f);
                break;
        }
        return bitmap;
    }
}
