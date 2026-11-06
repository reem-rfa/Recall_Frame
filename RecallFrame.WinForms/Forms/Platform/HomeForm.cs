
using System.Drawing.Drawing2D;
using System.Globalization;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.WinForms.Forms.Platform;

// Home content only. MainForm owns the sidebar and MDI layout.
public sealed class HomeForm : Form
{
    private readonly IScreenshotRepository repository;
    private readonly Func<Task> scanNow;
    private readonly Action openSources;
    private readonly Action openProcessing;
    private readonly Action<int> openDetails;

    private readonly Panel viewport = new()
    {
        Dock = DockStyle.Fill,
        AutoScroll = true
    };

    private readonly Panel content = new()
    {
        BackColor = Color.Transparent
    };

    private readonly Label eyebrow =
        MakeLabel("RECALLFRAME WORKSPACE", 9, true);

    private readonly Label heading =
        MakeLabel("Home", 23, true);

    private readonly Label description =
        MakeLabel(
            "Your recent screenshots, searchable in seconds.",
            10);

    private readonly Label banner =
        MakeLabel(
            "Loading your local screenshot library...",
            10);

    private readonly Label recentHeading =
        MakeLabel("Recent screenshots", 14, true);

    private readonly Label recentInfo =
        MakeLabel("Added from your monitored folders", 9);

    private readonly TextBox filter = new()
    {
        PlaceholderText =
            "Filter recent screenshots by name or title..."
    };

    private readonly Button syncButton =
        MakeButton("Sync now", false);

    private readonly Button sourcesButton =
        MakeButton("Screenshot sources", true);

    private readonly Button processingButton =
        MakeButton("View processing", false);

    private readonly List<Panel> cards = new();

    private IReadOnlyList<ScreenshotItem> recentItems =
        Array.Empty<ScreenshotItem>();

    private bool busy;

    public HomeForm(
        IScreenshotRepository repository,
        Func<Task> scanNow,
        Action openSources,
        Action openProcessing,
        Action<int> openDetails)
    {
        this.repository = repository;
        this.scanNow = scanNow;
        this.openSources = openSources;
        this.openProcessing = openProcessing;
        this.openDetails = openDetails;

        Text = "Home";
        BackColor = Color.FromArgb(247, 249, 248);
        AutoScaleMode = AutoScaleMode.Dpi;

        Controls.Add(viewport);
        viewport.Controls.Add(content);

        foreach (Control control in new Control[]
        {
            eyebrow,
            heading,
            description,
            banner,
            recentHeading,
            recentInfo,
            filter,
            syncButton,
            sourcesButton,
            processingButton
        })
        {
            content.Controls.Add(control);
        }

        eyebrow.ForeColor = Color.FromArgb(43, 126, 96);
        heading.ForeColor = Color.FromArgb(26, 44, 39);

        description.ForeColor =
            recentInfo.ForeColor =
                Color.FromArgb(98, 112, 122);

        // Green status banner.
        banner.BackColor = Color.FromArgb(233, 247, 240);
        banner.ForeColor = Color.FromArgb(36, 111, 77);
        banner.Padding = new Padding(15, 0, 0, 0);

        recentHeading.ForeColor =
            Color.FromArgb(29, 43, 58);

        filter.Font = new Font("Segoe UI", 10F);

        // VIEW PROCESSING - FIGMA STYLE
        // Looks like a green underlined text link,
        // not a white button.
        processingButton.Text = "View processing  ›";

        processingButton.BackColor =
            Color.FromArgb(233, 247, 240);

        processingButton.ForeColor =
            Color.FromArgb(36, 111, 77);

        processingButton.Font = new Font(
            "Segoe UI",
            9F,
            FontStyle.Underline);

        processingButton.FlatStyle = FlatStyle.Flat;
        processingButton.FlatAppearance.BorderSize = 0;

        processingButton.FlatAppearance.MouseOverBackColor =
            Color.FromArgb(233, 247, 240);

        processingButton.FlatAppearance.MouseDownBackColor =
            Color.FromArgb(233, 247, 240);

        processingButton.UseVisualStyleBackColor = false;
        processingButton.Cursor = Cursors.Hand;
        processingButton.TextAlign = ContentAlignment.MiddleRight;

        syncButton.Click += async (_, _) =>
            await SyncAsync();

        sourcesButton.Click += (_, _) =>
            openSources();

        processingButton.Click += (_, _) =>
            openProcessing();

        filter.TextChanged += (_, _) =>
            DrawCards();

        viewport.ClientSizeChanged += (_, _) =>
            ArrangeContent();

        Shown += async (_, _) =>
            await RefreshAsync();

        ArrangeContent();

        // Keep the link visible above the green banner.
        processingButton.BringToFront();
    }

    private static Label MakeLabel(
        string text,
        float size,
        bool bold = false)
    {
        return new Label
        {
            Text = text,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font(
                "Segoe UI",
                size,
                bold ? FontStyle.Bold : FontStyle.Regular)
        };
    }

    private static Button MakeButton(
        string text,
        bool primary)
    {
        Button button = new()
        {
            Text = text,
            Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            UseVisualStyleBackColor = false,

            BackColor = primary
                ? Color.FromArgb(34, 105, 192)
                : Color.White,

            ForeColor = primary
                ? Color.White
                : Color.FromArgb(35, 82, 142)
        };

        button.FlatAppearance.BorderColor =
            Color.FromArgb(206, 220, 233);

        button.FlatAppearance.BorderSize =
            primary ? 0 : 1;

        return button;
    }

    private async Task RefreshAsync()
    {
        if (busy || IsDisposed)
            return;

        busy = true;
        syncButton.Enabled = false;

        try
        {
            // Real records from SQL Server.
            recentItems = await repository.GetRecentAsync(24);

            if (IsDisposed)
                return;

            banner.Text = recentItems.Count == 0
                ? "No screenshots indexed yet. Choose a source folder to begin."
                : $"Local library ready  •  Showing {recentItems.Count} recent screenshots";

            DrawCards();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                banner.Text =
                    "Could not load screenshots: " + ex.Message;

                banner.BackColor =
                    Color.FromArgb(255, 238, 238);

                banner.ForeColor =
                    Color.FromArgb(170, 60, 60);

                // Match link background to the error banner.
                processingButton.BackColor = banner.BackColor;
                processingButton.FlatAppearance.MouseOverBackColor =
                    banner.BackColor;
                processingButton.FlatAppearance.MouseDownBackColor =
                    banner.BackColor;
            }
        }
        finally
        {
            busy = false;

            if (!IsDisposed)
                syncButton.Enabled = true;
        }
    }

    private async Task SyncAsync()
    {
        if (busy)
            return;

        busy = true;
        syncButton.Enabled = false;

        try
        {
            // Uses the existing folder monitor and processing queue.
            await scanNow();

            busy = false;
            await RefreshAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Screenshot sync",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        finally
        {
            busy = false;

            if (!IsDisposed)
                syncButton.Enabled = true;
        }
    }

    private void DrawCards()
    {
        // Dispose old thumbnail images before rebuilding the grid.
        foreach (Panel card in cards)
        {
            foreach (PictureBox picture
                     in card.Controls.OfType<PictureBox>())
            {
                Image? image = picture.Image;
                picture.Image = null;
                image?.Dispose();
            }

            content.Controls.Remove(card);
            card.Dispose();
        }

        cards.Clear();

        string query = filter.Text.Trim();

        var visible = recentItems
            .Where(item =>
                string.IsNullOrEmpty(query) ||
                item.FileName.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase) ||
                item.Title.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        recentInfo.Text = visible.Count == 0
            ? "No matching screenshots"
            : $"{visible.Count} recent screenshot(s)";

        foreach (ScreenshotItem item in visible)
        {
            Panel card = new()
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            PictureBox picture = new()
            {
                BackColor = Color.FromArgb(235, 240, 245),
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand
            };

            if (File.Exists(item.FilePath))
            {
                try
                {
                    picture.Image = MakeThumbnail(
                        item.FilePath);
                }
                catch (Exception)
                {
                    // Show an empty placeholder for invalid
                    // or unavailable image files.
                }
            }

            Label name = MakeLabel(
                string.IsNullOrWhiteSpace(item.Title)
                    ? item.FileName
                    : item.Title,
                10F,
                true);

            name.ForeColor =
                Color.FromArgb(31, 49, 64);

            name.AutoEllipsis = true;

            Label date = MakeLabel(
                item.AddedAt.ToString(
                    "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture),
                9F);

            date.ForeColor =
                Color.FromArgb(105, 120, 137);

            card.Controls.Add(picture);
            card.Controls.Add(name);
            card.Controls.Add(date);

            // Open the selected screenshot's details.
            Action onClick = () =>
                openDetails(item.ScreenshotId);

            card.Click += (_, _) => onClick();
            picture.Click += (_, _) => onClick();
            name.Click += (_, _) => onClick();
            date.Click += (_, _) => onClick();

            cards.Add(card);
            content.Controls.Add(card);
        }

        ArrangeContent();
    }

    private static Image MakeThumbnail(string path)
    {
        const int width = 360;
        const int height = 175;

        using Image original = Image.FromFile(path);

        Bitmap result = new(width, height);

        using (Graphics g = Graphics.FromImage(result))
        {
            g.Clear(Color.FromArgb(238, 242, 246));

            g.InterpolationMode =
                InterpolationMode.HighQualityBicubic;

            float scale = Math.Min(
                (float)width / original.Width,
                (float)height / original.Height);

            int w = Math.Max(
                1,
                (int)(original.Width * scale));

            int h = Math.Max(
                1,
                (int)(original.Height * scale));

            g.DrawImage(
                original,
                (width - w) / 2,
                (height - h) / 2,
                w,
                h);
        }

        return result;
    }

    private void ArrangeContent()
    {
        if (IsDisposed || Disposing)
            return;

        int width = Math.Max(
            620,
            viewport.ClientSize.Width - 70);

        content.Width = width;
        content.Left = 32;
        content.Top = 24;

        eyebrow.SetBounds(0, 0, width, 24);

        heading.SetBounds(0, 27, width - 365, 51);

        description.SetBounds(0, 80, width, 28);

        syncButton.SetBounds(
            width - 337, 34, 125, 41);

        sourcesButton.SetBounds(
            width - 200, 34, 200, 41);

        filter.SetBounds(
            0, 125, Math.Min(700, width), 38);

        banner.SetBounds(0, 182, width, 69);

        // Link is placed on the right side of the green bar.
        processingButton.SetBounds(
            width - 180, 197, 168, 39);

        recentHeading.SetBounds(
            0, 270, width, 31);

        recentInfo.SetBounds(
            0, 303, width, 24);

        // Responsive grid: 1, 2, or 3 cards per row.
        int columns = width >= 1030
            ? 3
            : width >= 670 ? 2 : 1;

        const int gap = 17;
        const int cardHeight = 253;
        const int galleryTop = 343;

        int cardWidth =
            (width - (columns - 1) * gap) / columns;

        for (int i = 0; i < cards.Count; i++)
        {
            Panel card = cards[i];

            int row = i / columns;
            int col = i % columns;

            card.SetBounds(
                col * (cardWidth + gap),
                galleryTop + row * (cardHeight + gap),
                cardWidth,
                cardHeight);

            PictureBox picture =
                card.Controls.OfType<PictureBox>().First();

            picture.SetBounds(
                0, 0, cardWidth - 2, 177);

            Label[] labels =
                card.Controls.OfType<Label>().ToArray();

            labels[0].SetBounds(
                12, 181, cardWidth - 25, 29);

            labels[1].SetBounds(
                12, 214, cardWidth - 25, 24);
        }

        int rows =
            (cards.Count + columns - 1) / columns;

        content.Height =
            galleryTop +
            Math.Max(1, rows) * (cardHeight + gap) + 10;

        Size scrollArea = new(
            content.Width + 65,
            content.Height + 35);

        if (viewport.AutoScrollMinSize != scrollArea)
            viewport.AutoScrollMinSize = scrollArea;
    }
}
