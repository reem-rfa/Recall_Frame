
using System.Globalization;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.WinForms.Navigation;

namespace RecallFrame.WinForms.Forms.Library;

// Displays favorite screenshots, newest first.
public partial class FavoritesForm : Form
{
    private readonly IScreenshotRepository _screenshots;
    private readonly INavigationService? _navigation;
    private readonly LibraryFolderScope? _folderScope;

    // Prevent overlapping loads that create duplicate cards.
    private readonly SemaphoreSlim _loadGate = new(1, 1);

    public FavoritesForm(
        IScreenshotRepository screenshots,
        INavigationService? navigation = null,
        LibraryFolderScope? folderScope = null)
    {
        InitializeComponent();

        _screenshots = screenshots;
        _navigation = navigation;
        _folderScope = folderScope;

        flpFavorites.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Bottom |
            AnchorStyles.Left |
            AnchorStyles.Right;

        flpFavorites.Resize += (_, _) => ResizeCards();

        // Refresh favorites when returning from another page.
        Activated += async (_, _) => await LoadFavoritesAsync();
    }

    private async void FavoritesForm_Load(object? sender, EventArgs e)
    {
        await LoadFavoritesAsync();
    }

    // Load favorites safely, one operation at a time.
    private async Task LoadFavoritesAsync()
    {
        if (IsDisposed || Disposing)
            return;

        await _loadGate.WaitAsync();

        try
        {
            if (IsDisposed || Disposing)
                return;

            var selection = _folderScope is null ? default : await _folderScope.GetSelectionAsync();
            var favorites = await _screenshots.GetLibraryImagesAsync(selection.SourceId, favoritesOnly: true);

            if (IsDisposed || Disposing)
                return;

            flpFavorites.SuspendLayout();

            try
            {
                // Remove old cards before drawing the new list.
                ClearCards();

                lblCount.Text = favorites.Count == 1
                    ? "1 favorite"
                    : $"{favorites.Count} favorites";

                lblEmpty.Visible = favorites.Count == 0;

                foreach (var item in favorites)
                {
                    flpFavorites.Controls.Add(CreateCard(item));
                }
            }
            finally
            {
                flpFavorites.ResumeLayout();
            }

            ResizeCards();
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                MessageBox.Show(
                    this,
                    "Could not load favorites: " + ex.Message,
                    "Favorites",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        finally
        {
            _loadGate.Release();
        }
    }

    // Remove favorite status without deleting the screenshot.
    private async Task RemoveFromFavoritesAsync(ScreenshotItem item)
    {
        try
        {
            await _screenshots.SetFavoriteAsync(
                item.ScreenshotId,
                false);

            await LoadFavoritesAsync();
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
            {
                MessageBox.Show(
                    this,
                    "Could not remove the screenshot from favorites: " + ex.Message,
                    "Favorites",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }

    // Create screenshot card.
    private Panel CreateCard(ScreenshotItem item)
    {
        int W(int value) => LogicalToDeviceUnits(value);

        var card = new Panel
        {
            Size = new Size(W(296), W(232)),
            Margin = new Padding(W(6)),
            BackColor = Color.White,
            Cursor = Cursors.Hand
        };

        var picture = new PictureBox
        {
            Location = new Point(0, 0),
            Size = new Size(W(296), W(172)),
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(245, 247, 249),
            Image = LoadThumbnail(item.FilePath),
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right
        };

        var btnStar = new Button
        {
            Text = "\uE735",
            Font = new Font("Segoe MDL2 Assets", 11F),
            ForeColor = Color.FromArgb(234, 179, 8),
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(W(34), W(34)),
            Location = new Point(W(252), W(128)),
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        btnStar.FlatAppearance.BorderColor =
            Color.FromArgb(229, 231, 235);

        btnStar.Click += async (_, _) =>
            await RemoveFromFavoritesAsync(item);

        picture.Controls.Add(btnStar);

        var lblName = new Label
        {
            Text = item.Title,
            Font = new Font(
                "Segoe UI",
                10.5F,
                FontStyle.Bold),
            AutoEllipsis = true,
            Location = new Point(0, W(180)),
            Size = new Size(W(296), W(24)),
            Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right
        };

        var lblDate = new Label
        {
            Text = FormatDate(item.AddedAt),
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true,
            Location = new Point(0, W(206))
        };

        card.Controls.Add(lblDate);
        card.Controls.Add(lblName);
        card.Controls.Add(picture);

        // Open screenshot details when clicking the card.
        EventHandler open = (_, _) =>
            _navigation?.OpenScreenshotDetails(item.ScreenshotId);

        card.Click += open;
        picture.Click += open;
        lblName.Click += open;
        lblDate.Click += open;

        return card;
    }

    // Responsive card layout.
    private void ResizeCards()
    {
        if (IsDisposed || Disposing)
            return;

        int gap = LogicalToDeviceUnits(12);

        int available = Math.Max(
            1,
            flpFavorites.ClientSize.Width -
            SystemInformation.VerticalScrollBarWidth);

        int columns = Math.Max(
            1,
            available / LogicalToDeviceUnits(300));

        int width = Math.Max(
            LogicalToDeviceUnits(150),
            available / columns - gap);

        flpFavorites.SuspendLayout();

        try
        {
            foreach (Control card in flpFavorites.Controls)
            {
                card.Width = width;
            }
        }
        finally
        {
            flpFavorites.ResumeLayout();
        }
    }

    private static string FormatDate(DateTime date)
    {
        var culture = CultureInfo.GetCultureInfo("en-US");
        var time = date.ToString("h:mm tt", culture);

        if (date.Date == DateTime.Today)
            return "Today, " + time;

        if (date.Date == DateTime.Today.AddDays(-1))
            return "Yesterday, " + time;

        return date.ToString("MMM d", culture) + ", " + time;
    }

    // Dispose old cards and thumbnails safely.
    private void ClearCards()
    {
        foreach (Control card in
            flpFavorites.Controls.Cast<Control>().ToList())
        {
            foreach (var picture in card.Controls.OfType<PictureBox>())
            {
                var image = picture.Image;
                picture.Image = null;
                image?.Dispose();
            }

            flpFavorites.Controls.Remove(card);
            card.Dispose();
        }
    }

    // Load thumbnail without locking the original file.
    private static Image? LoadThumbnail(string path)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            using var stream = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite);

            using var image = Image.FromStream(stream);

            return new Bitmap(image);
        }
        catch
        {
            return null;
        }
    }
}
