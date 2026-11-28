
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Repositories;
using RecallFrame.Services.Monitoring;
using RecallFrame.WinForms.Forms.Platform;
using RecallFrame.WinForms.Controls;
using System.Diagnostics;

namespace RecallFrame.WinForms.Navigation;

using RecallFrame.Services.AI;
using RecallFrame.WinForms.Forms.Content;
using RecallFrame.WinForms.Forms.Library;

public sealed class MdiNavigationService : INavigationService
{
    private readonly MainForm mainForm;

    private readonly Dictionary<string, Form> openPages =
        new(StringComparer.OrdinalIgnoreCase);


    // Shared services for the entire running application.
    private readonly SourceRepository sourceRepository = new();
    private readonly LibraryFolderScope folderScope;
    private readonly FolderMonitorService folderMonitor;
    private readonly ProcessingQueueService processingQueue;

    private bool _openingAiTools;








    public MdiNavigationService(MainForm mainForm)
    {
        this.mainForm = mainForm;
        folderScope = new LibraryFolderScope(sourceRepository);

        // Reuse the existing repositories.
        var screenshots = new ScreenshotRepository();
        var jobs = new ProcessingJobRepository();

        // Shared processing queue.
        processingQueue = new ProcessingQueueService(
            screenshots,
            jobs
        );

        // One monitor instance per application.
        folderMonitor = new FolderMonitorService(
            screenshots,
            processingQueue
        );

        folderMonitor.MonitoringError += ex =>
            Debug.WriteLine("[RecallFrame monitor] " + ex);

        // Restore saved monitoring settings at startup.
        mainForm.Shown += MainForm_Shown;

        // Clean up monitoring when the application closes.
        mainForm.FormClosed += async (_, _) =>
        {
            try
            {
                await folderMonitor.DisposeAsync();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(
                    "[RecallFrame monitor cleanup] " + ex
                );
            }
        };
    }

    // START SAVED MONITORING AUTOMATICALLY
    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        try
        {
            ScreenshotSource? source =
                await sourceRepository.GetCurrentAsync();

            if (source is null || !source.MonitorEnabled)
                return;

            if (string.IsNullOrWhiteSpace(source.FolderPath) ||
                !Directory.Exists(source.FolderPath))
            {
                Debug.WriteLine(
                    "[RecallFrame monitor] Saved folder is unavailable."
                );
                return;
            }

            await folderMonitor.StartAsync(source);

            Debug.WriteLine(
                "[RecallFrame monitor] Monitoring started: " +
                source.FolderPath
            );
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                "[RecallFrame monitor startup] " + ex
            );

            MessageBox.Show(
                mainForm,
                "Could not start screenshot monitoring.\n\n" +
                ex.Message,
                "RecallFrame - Monitoring Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }
    }

    // MANUAL SCANNING
    private Task ScanSavedFolderAsync(
        ScreenshotSource source,
        CancellationToken token)
    {
        return folderMonitor.ScanNowAsync(source, token);
    }

    // APPLY MONITORING SETTINGS
    private Task ApplyMonitorSettingsAsync(
        ScreenshotSource source,
        CancellationToken token)
    {
        return source.MonitorEnabled
            ? folderMonitor.StartAsync(source, token)
            : folderMonitor.StopAsync();
    }

    // HOME SYNC
    // Uses the same saved source and monitoring service.
    private async Task SyncHomeAsync()
    {
        ScreenshotSource? source =
            await sourceRepository.GetCurrentAsync();

        if (source is null ||
            string.IsNullOrWhiteSpace(source.FolderPath) ||
            !Directory.Exists(source.FolderPath))
        {
            throw new InvalidOperationException(
                "Choose a valid screenshot folder in Screenshot Sources first."
            );
        }

        await folderMonitor.ScanNowAsync(
            source,
            CancellationToken.None
        );
    }

    // HOME - REAL FORM
    public void OpenHome() =>
        OpenPage(
            "home",
            "Home",
            "Your screenshot workspace is ready.",
            () => new HomeForm(
                new ScreenshotRepository(),
                SyncHomeAsync,
                OpenScreenshotSources,
                OpenProcessingStatus,
                OpenScreenshotDetails,
                OpenSearchResults,
                sourceRepository,
                folderScope
            )
        );

    // SCREENSHOT SOURCES
    public void OpenScreenshotSources() =>
        OpenPage(
            "sources",
            "Screenshot Sources",
            "Connect and manage the places where screenshots are collected.",
            () => new ScreenshotSourcesForm(
                sourceRepository,
                ScanSavedFolderAsync,
                ApplyMonitorSettingsAsync
            )
        );

    // PROCESSING STATUS
    public void OpenProcessingStatus() =>
        OpenPage(
            "processing",
            "Processing Status",
            "Monitor OCR and image processing jobs.",
            () => new ProcessingStatusForm(
                new ProcessingStatusReadRepository(),
                processingQueue,
                OpenScreenshotDetails,
                OpenHome,
                folderScope
            )
        );


    // SCREENSHOT DETAILS - REAL FORM
    // Remember the actual MDI page that opened this screenshot.
    public void OpenScreenshotDetails(int screenshotId)
    {
        Form? originPage = mainForm.ActiveMdiChild;
        string detailsKey = $"details:{screenshotId}";

        OpenPage(
            detailsKey,
            "Screenshot Details",
            $"Details for screenshot #{screenshotId}.",
            () => new ScreenshotDetailsForm(
                screenshotId,
                new ScreenshotRepository(),
                this,
                new TagRepository()
            )
        );

        // Coming back from AI/OCR must preserve the original Back destination.
        if (originPage is AiDescriptionForm or OcrReaderForm)
            return;

        if (openPages.TryGetValue(detailsKey, out Form? page)
            && page is ScreenshotDetailsForm details
            && !ReferenceEquals(originPage, details))
        {
            details.BackAction = () =>
            {
                if (originPage is not null
                    && !originPage.IsDisposed
                    && ReferenceEquals(originPage.MdiParent, mainForm))
                {
                    mainForm.ActivateTabbedPage(originPage);
                }
                else
                {
                    OpenHome();
                }
            };
        }
    }

    // Open Details from a modal collection gallery. The gallery closes before
    // navigating here; Back restores the specific collection dialog, not merely
    // the parent Collections page. AI/OCR round-trips preserve this BackAction.
    public void OpenScreenshotDetailsFromCollection(
        int screenshotId,
        Form collectionPage,
        Action reopenCollection)
    {
        Form? originPage = collectionPage;
        OpenScreenshotDetails(screenshotId);

        if (!openPages.TryGetValue($"details:{screenshotId}", out Form? page)
            || page is not ScreenshotDetailsForm details)
            return;

        details.BackAction = () =>
        {
            if (originPage is null || originPage.IsDisposed
                || !ReferenceEquals(originPage.MdiParent, mainForm))
            {
                OpenCollections();
                return;
            }

            mainForm.ActivateTabbedPage(originPage);
            reopenCollection();
        };
    }

    // OCR READER - REAL FORM
    public void OpenOcrReader(int screenshotId) =>
        OpenPage(
            $"ocr:{screenshotId}",
            "OCR Reader",
            $"OCR text for screenshot #{screenshotId}.",
            () => new OcrReaderForm(
                screenshotId,
                new ScreenshotRepository(),
                this
            )
        );

    // AI DESCRIPTION
    //يسوي generate للوصف
    public void OpenAiDescription(int screenshotId) =>
       OpenPage(
           $"ai:{screenshotId}",
           "AI Description",
           $"AI-generated description for screenshot #{screenshotId}.",
           () => new AiDescriptionForm(
               screenshotId,
               new ScreenshotRepository(),
               this,
               GeminiImageDescriptionService.FromEnvironment()
           )
       );

    // Open AI Description from the sidebar. Let the user choose a screenshot.
    public async void OpenAiTools()
    {
        if (_openingAiTools || mainForm.IsDisposed)
            return;

        _openingAiTools = true;
        try
        {
            // Sidebar always lets the user choose a screenshot.
            // The Details page's AI button still opens that image directly.
            LibraryFolderSelection selection = await folderScope.GetSelectionAsync();
            if (selection.SourceId == 0)
            {
                MessageBox.Show(mainForm,
                    "Choose an active screenshot folder in Screenshot Sources first.",
                    "AI Tools", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            IReadOnlyList<ScreenshotItem> screenshots =
                await new ScreenshotRepository().GetLibraryImagesAsync(selection.SourceId);

            if (mainForm.IsDisposed)
                return;

            if (screenshots.Count == 0)
            {
                MessageBox.Show(
                    mainForm,
                    "No screenshots found. Add a screenshot from Home first.",
                    "AI Tools",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int? targetId = ChooseScreenshotForAi(screenshots);

            if (targetId is null || mainForm.IsDisposed)
                return;

            // Create/activate Details first so AI Back returns to Details,
            // and Details Back returns to the page that launched AI Tools.
            OpenScreenshotDetails(targetId.Value);
            OpenAiDescription(targetId.Value);
        }
        catch (Exception ex)
        {
            if (!mainForm.IsDisposed)
            {
                MessageBox.Show(
                    mainForm,
                    "Could not open AI Description: " + ex.Message,
                    "AI Tools",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        finally
        {
            _openingAiTools = false;
        }
    }

    // A visual screenshot picker for the AI Tools sidebar.
    // No image is sent to Gemini by this picker: it only selects a local screenshot.
    private int? ChooseScreenshotForAi(IReadOnlyList<ScreenshotItem> screenshots)
    {
        int Px(int value) => mainForm.LogicalToDeviceUnits(value);
        using var dialog = new Form
        {
            Text = "AI Tools | Choose a screenshot",
            StartPosition = FormStartPosition.CenterParent,
            // Same resize/maximize behavior as the Collections gallery.
            FormBorderStyle = FormBorderStyle.Sizable,
            SizeGripStyle = SizeGripStyle.Show,
            MinimumSize = new Size(640, 470),
            // Wider default view: three equally sized screenshots fit comfortably.
            ClientSize = new Size(1060, 650),
            MinimizeBox = false,
            MaximizeBox = true,
            ShowInTaskbar = false,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 10F),
            AutoScaleMode = AutoScaleMode.Dpi
        };

        Color blue = Color.FromArgb(45, 103, 176);
        Color slate = Color.FromArgb(40, 55, 78);
        Color muted = Color.FromArgb(112, 127, 150);

        // Four regions: heading, search, visual gallery and footer.
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(22, 20, 22, 16),
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.White
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // Header, search, and footer grow to fit DPI-scaled text and controls.
        // The gallery receives all remaining space.
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Responsive header: labels grow vertically rather than clipping.
        var heading = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 12)
        };
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        heading.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        heading.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        heading.Controls.Add(new Label
        {
            Text = "Choose a screenshot",
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = slate,
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 8)
        }, 0, 0);
        heading.Controls.Add(new Label
        {
            Text = "Select an image to open its AI Description page.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = muted,
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = Padding.Empty
        }, 0, 1);

        // Responsive search row: always show label above the input.
        var searchPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 12)
        };
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var searchLabel = new Label
        {
            Text = "Search your screenshots",
            ForeColor = slate,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 6)
        };
        var search = new TextBox
        {
            Dock = DockStyle.Top,
            PlaceholderText = "Search by title or file name...",
            Font = new Font("Segoe UI", 10F),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = Padding.Empty
        };
        searchPanel.Controls.Add(searchLabel, 0, 0);
        searchPanel.Controls.Add(search, 0, 1);

        var gallery = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = Color.FromArgb(246, 248, 252),
            // Reserve space after the final row so its bottom border and file
            // name are completely visible when the gallery is scrolled down.
            Padding = new Padding(8, 8, 8, 32)
        };

        // Explicit footer row and vertical alignment keep the selection hint
        // fully visible at 100% and higher Windows display scaling.
        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, Px(8), 0, Px(6)),
            Margin = Padding.Empty
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var selectionText = new Label
        {
            Text = "Select a screenshot to continue",
            ForeColor = muted,
            Dock = DockStyle.Fill,
            AutoSize = false,
            Margin = new Padding(Px(4), 0, Px(8), 0),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        int actionHeight = Px(36);
        var actionPadding = new Padding(Px(12), Px(4), Px(12), Px(4));
        var open = new Button
        {
            Text = "Open AI Description",
            DialogResult = DialogResult.OK,
            Enabled = false,
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(Px(152), actionHeight),
            Padding = actionPadding,
            Margin = Padding.Empty,
            FlatStyle = FlatStyle.Flat,
            BackColor = blue,
            ForeColor = Color.White,
            UseVisualStyleBackColor = false
        };
        open.FlatAppearance.BorderSize = 0;
        var cancel = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(Px(88), actionHeight),
            Padding = actionPadding,
            Margin = new Padding(0, 0, Px(8), 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = slate
        };
        cancel.FlatAppearance.BorderColor = Color.FromArgb(215, 224, 235);
        footer.Controls.Add(selectionText, 0, 0);
        footer.Controls.Add(cancel, 1, 0);
        footer.Controls.Add(open, 2, 0);

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(searchPanel, 0, 1);
        layout.Controls.Add(gallery, 0, 2);
        layout.Controls.Add(footer, 0, 3);
        dialog.Controls.Add(layout);
        dialog.AcceptButton = open;
        dialog.CancelButton = cancel;

        int? selectedId = null;
        var previews = new Dictionary<int, Bitmap?>();
        var visualCards = new List<(int Id, Panel Card, Label Badge)>();

        // The default dialog opens with three cards per row. Resizing the dialog
        // automatically switches to 1, 2, 4, or 5 columns as appropriate.
        // Use the *actual* client width and card margins rather than reserving
        // another scrollbar width (WinForms already excludes it from ClientSize).
        int initialGalleryWidth = 0;
        bool fittingGallery = false;
        float galleryDpiScale = 1f;
        void FitGalleryCards()
        {
            if (fittingGallery || gallery.IsDisposed)
                return;

            var cards = gallery.Controls.OfType<Panel>().ToList();
            if (cards.Count == 0 || gallery.ClientSize.Width <= 0)
                return;

            fittingGallery = true;
            try
            {
                int W(int value) => Math.Max(1, (int)Math.Ceiling(value * galleryDpiScale));
                int availableWidth = Math.Max(1,
                    gallery.ClientSize.Width - gallery.Padding.Horizontal - 2);

                // Anchor the breakpoints to the real opening width. This
                // ensures three columns by default even at different DPI values.
                int baseWidth = initialGalleryWidth > 0
                    ? initialGalleryWidth : availableWidth;
                double scale = (double)availableWidth / Math.Max(1, baseWidth);
                int columns = scale < 0.55 ? 1
                    : scale < 0.79 ? 2
                    : scale < 1.35 ? 3
                    : scale < 1.70 ? 4 : 5;

                // At the narrowest window sizes, keep the cards readable.
                const int horizontalMargins = 12; // Padding(6) on each side
                while (columns > 1 &&
                       (availableWidth - columns * horizontalMargins) / columns < W(145))
                    columns--;

                int cardWidth = Math.Max(W(145),
                    (availableWidth - columns * horizontalMargins) / columns);
                int photoHeight = Math.Clamp(
                    (int)Math.Round((cardWidth - W(18)) * 114.0 / 206.0),
                    W(96), W(195));

                gallery.SuspendLayout();
                try
                {
                    foreach (Panel card in cards)
                    {
                        card.Size = new Size(cardWidth, photoHeight + W(90));
                        if (card.Controls.OfType<PictureBox>().FirstOrDefault() is PictureBox picture)
                        {
                            picture.SetBounds(W(9), W(9), cardWidth - W(18), photoHeight);
                            if (picture.Controls.OfType<Label>().FirstOrDefault() is Label badge)
                                badge.Location = new Point(Math.Max(0, picture.Width - W(92)), 0);
                        }
                        if (card.Controls.OfType<Label>().FirstOrDefault(x => x.Name == "AiGalleryTitle") is Label name)
                            name.SetBounds(W(10), photoHeight + W(17), cardWidth - W(20), W(37));
                        if (card.Controls.OfType<Label>().FirstOrDefault(x => x.Name == "AiGalleryFileName") is Label filename)
                            filename.SetBounds(W(10), photoHeight + W(60), cardWidth - W(20), W(19));
                    }
                }
                finally
                {
                    gallery.ResumeLayout(true);
                }

                // Recalculate the scrollable extent from the actual card
                // positions. FlowLayoutPanel can keep an outdated scroll
                // range after we resize cards programmatically; then the
                // final row's bottom edge appears cut off by the footer.
                gallery.PerformLayout();
                int lastCardBottom = cards.Max(card => card.Bottom)
                    - gallery.AutoScrollPosition.Y;
                int requiredScrollHeight = lastCardBottom
                    + gallery.Padding.Bottom + W(8);
                if (gallery.AutoScrollMinSize.Height != requiredScrollHeight)
                    gallery.AutoScrollMinSize = new Size(0, requiredScrollHeight);
            }
            finally
            {
                fittingGallery = false;
            }
        }

        gallery.Resize += (_, _) => FitGalleryCards();

        // A small, in-memory preview. Original screenshot files are never locked or modified.
        Bitmap? GetPreview(ScreenshotItem item)
        {
            if (previews.TryGetValue(item.ScreenshotId, out Bitmap? existing))
                return existing;

            Bitmap? result = null;
            try
            {
                if (File.Exists(item.FilePath))
                {
                    using var stream = new FileStream(item.FilePath, FileMode.Open,
                        FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    using var image = Image.FromStream(stream);
                    result = new Bitmap(206, 114);
                    using var graphics = Graphics.FromImage(result);
                    graphics.Clear(Color.FromArgb(242, 245, 249));
                    graphics.InterpolationMode =
                        System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    float scale = Math.Min(206f / image.Width, 114f / image.Height);
                    int width = Math.Max(1, (int)Math.Round(image.Width * scale));
                    int height = Math.Max(1, (int)Math.Round(image.Height * scale));
                    graphics.DrawImage(image, (206 - width) / 2, (114 - height) / 2,
                        width, height);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                or ArgumentException or OutOfMemoryException)
            {
                result?.Dispose();
                result = null;
            }

            previews[item.ScreenshotId] = result;
            return result;
        }

        void SelectScreenshot(ScreenshotItem item)
        {
            selectedId = item.ScreenshotId;
            open.Enabled = true;
            string title = string.IsNullOrWhiteSpace(item.Title)
                ? item.FileName : item.Title;
            selectionText.Text = "Selected: " + title;

            foreach (var (id, card, badge) in visualCards)
            {
                bool selected = id == selectedId;
                card.BackColor = selected ? RecallPalette.Selection : RecallPalette.Surface;
                badge.Visible = selected;
                card.Invalidate();
            }
        }

        void RenderCards()
        {
            string term = search.Text.Trim();
            var matches = screenshots.Where(item =>
                string.IsNullOrEmpty(term) ||
                (item.Title?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (item.FileName?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();

            if (selectedId.HasValue &&
                !matches.Any(item => item.ScreenshotId == selectedId.Value))
            {
                selectedId = null;
                open.Enabled = false;
                selectionText.Text = "Select a screenshot to continue";
            }

            gallery.SuspendLayout();
            try
            {
                foreach (Control old in gallery.Controls.Cast<Control>().ToArray())
                {
                    gallery.Controls.Remove(old);
                    old.Dispose();
                }
                visualCards.Clear();

                if (matches.Count == 0)
                {
                    gallery.Controls.Add(new Label
                    {
                        Text = "No screenshots match your search.",
                        ForeColor = muted,
                        Font = new Font("Segoe UI", 11F),
                        AutoSize = true,
                        Margin = new Padding(20)
                    });
                    return;
                }

                foreach (ScreenshotItem item in matches)
                {
                    string title = string.IsNullOrWhiteSpace(item.Title)
                        ? item.FileName : item.Title;
                    var card = new Panel
                    {
                        Size = new Size(230, 204),
                        Margin = new Padding(6),
                        Padding = new Padding(8),
                        BackColor = item.ScreenshotId == selectedId
                            ? RecallPalette.Selection : RecallPalette.Surface,
                        BorderStyle = BorderStyle.FixedSingle,
                        Cursor = Cursors.Hand
                    };
                    var picture = new PictureBox
                    {
                        Image = GetPreview(item),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Location = new Point(9, 9),
                        Size = new Size(206, 114),
                        BackColor = Color.FromArgb(242, 245, 249),
                        Cursor = Cursors.Hand
                    };
                    var badge = new Label
                    {
                        Text = "SELECTED",
                        TextAlign = ContentAlignment.MiddleCenter,
                        BackColor = blue,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                        Location = new Point(122, 8),
                        Size = new Size(84, 24),
                        Visible = item.ScreenshotId == selectedId
                    };
                    picture.Controls.Add(badge);
                    badge.BringToFront();
                    var name = new Label
                    {
                        Name = "AiGalleryTitle",
                        Text = title,
                        Location = new Point(10, 131),
                        Size = new Size(206, 37),
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        ForeColor = slate,
                        AutoEllipsis = true,
                        Cursor = Cursors.Hand
                    };
                    var filename = new Label
                    {
                        Name = "AiGalleryFileName",
                        Text = item.FileName,
                        Location = new Point(10, 174),
                        Size = new Size(206, 19),
                        Font = new Font("Segoe UI", 8F),
                        ForeColor = muted,
                        AutoEllipsis = true,
                        Cursor = Cursors.Hand
                    };
                    card.Controls.Add(picture);
                    card.Controls.Add(name);
                    card.Controls.Add(filename);
                    visualCards.Add((item.ScreenshotId, card, badge));

                    void choose(object? _, EventArgs __) => SelectScreenshot(item);
                    void chooseAndOpen(object? _, EventArgs __)
                    {
                        SelectScreenshot(item);
                        dialog.DialogResult = DialogResult.OK;
                    }
                    card.Click += choose;
                    picture.Click += choose;
                    badge.Click += choose;
                    name.Click += choose;
                    filename.Click += choose;
                    card.DoubleClick += chooseAndOpen;
                    picture.DoubleClick += chooseAndOpen;
                    gallery.Controls.Add(card);
                }
            }
            finally
            {
                gallery.ResumeLayout();
            }
            FitGalleryCards();
        }

        search.TextChanged += (_, _) => RenderCards();
        RenderCards();
        dialog.Shown += (_, _) =>
        {
            // Keep the picker within the usable desktop area at any display scaling.
            // Use the actual display DPI; LogicalToDeviceUnits is protected on Form.
            using (Graphics graphics = dialog.CreateGraphics())
                galleryDpiScale = Math.Max(1f, graphics.DpiX / 96f);

            Rectangle workArea = Screen.FromControl(mainForm).WorkingArea;
            int maxWidth = Math.Max(dialog.MinimumSize.Width, workArea.Width - 40);
            int maxHeight = Math.Max(dialog.MinimumSize.Height, workArea.Height - 40);
            if (dialog.Width > maxWidth || dialog.Height > maxHeight)
            {
                dialog.Size = new Size(Math.Min(dialog.Width, maxWidth),
                                       Math.Min(dialog.Height, maxHeight));
                // StartPosition has no effect after the dialog is already shown.
                dialog.Location = new Point(
                    Math.Clamp(mainForm.Left + (mainForm.Width - dialog.Width) / 2,
                        workArea.Left, Math.Max(workArea.Left, workArea.Right - dialog.Width)),
                    Math.Clamp(mainForm.Top + (mainForm.Height - dialog.Height) / 2,
                        workArea.Top, Math.Max(workArea.Top, workArea.Bottom - dialog.Height)));
            }
            // Record the first fully laid-out gallery width, then enforce
            // the three-column default without losing selection or thumbnails.
            initialGalleryWidth = Math.Max(1,
                gallery.ClientSize.Width - gallery.Padding.Horizontal - 2);
            FitGalleryCards();
            search.Focus();
        };

        try
        {
            return dialog.ShowDialog(mainForm) == DialogResult.OK
                ? selectedId : null;
        }
        finally
        {
            foreach (var bitmap in previews.Values)
                bitmap?.Dispose();
        }
    }

    // SMART SEARCH

    public void OpenSmartSearch() =>
        OpenPage(
            "smart-search", "Smart Search",
            "Search your screenshot library by text, tags, and meaning.",
            () => new RecallFrame.WinForms.Forms.SmartSearchForm
            {
                OpenResultsAction = OpenSearchResults
            }
        );

    // Student 3's real results page with her layout (not a placeholder).
    public async void OpenSearchResults(SearchCriteria criteria)
    {
        if (criteria is null || string.IsNullOrWhiteSpace(criteria.Query)) return;
        Form? origin = mainForm.ActiveMdiChild;
        LibraryFolderSelection selection;
        try
        {
            selection = await folderScope.GetSelectionAsync();
        }
        catch (Exception error)
        {
            if (!mainForm.IsDisposed)
                MessageBox.Show(mainForm, error.Message, "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (mainForm.IsDisposed || !ReferenceEquals(mainForm.ActiveMdiChild, origin) ||
            selection.CurrentOnly != folderScope.CurrentFolderOnly)
            return;
        int? sourceId = selection.SourceId;
        string query = criteria.Query.Trim();
        // Home and Smart Search both contribute to the same local history.
        RecallFrame.WinForms.Forms.SmartSearchForm.RecordRecentQuery(query);
        // Fields are part of the key so independent searches don't silently reuse stale results.
        string key = "results:" + query + ":" + string.Join(",", criteria.Fields.OrderBy(f => f))
            + ":source:" + (sourceId?.ToString() ?? "all");
        // Refresh an existing results page instead of showing a stale cached list.
        if (openPages.TryGetValue(key, out Form? existing)
            && existing is RecallFrame.WinForms.Forms.SearchResultsForm results
            && !results.IsDisposed)
        {
            results.BackAction = () => ReturnToSearchOrigin(origin);
            mainForm.ActivateTabbedPage(results);
            results.ExecuteSearch();
            return;
        }
        OpenPage(key, "Search Results", $"Results for \"{query}\".",
            () => new RecallFrame.WinForms.Forms.SearchResultsForm(
                query, criteria.Fields.ToList(), sourceId: sourceId)
            {
                OpenPreviewAction = OpenScreenshotDetails,
                BackAction = () => ReturnToSearchOrigin(origin)
            });
    }

    private void ReturnToSearchOrigin(Form? origin)
    {
        if (origin is not null && !origin.IsDisposed &&
            ReferenceEquals(origin.MdiParent, mainForm))
            mainForm.ActivateTabbedPage(origin);
        else
            OpenHome();
    }

    // Keep old navigation callers compatible, but always open RecallFrame's
    // approved ScreenshotDetailsForm (no extra three-dot menu).
    public void OpenImagePreview(int screenshotId) => OpenScreenshotDetails(screenshotId);

    // COLLECTIONS
    public void OpenCollections() =>
         OpenPage(
             "collections",
             "Collections",
             "Organize screenshots into curated collections.",
             () => new CollectionsForm(
                 new CollectionRepository(),
                 new ScreenshotRepository(),
                 OpenScreenshotDetailsFromCollection,
                 folderScope
             )
         );

    // FAVORITES
    public void OpenFavorites() =>
        OpenPage(
            "favorites",
            "Favorites",
            "Your favorite screenshots appear here.",
            () => new FavoritesForm(
                new ScreenshotRepository(),
                this,
                folderScope
            )
        );

    // STATISTICS
    public void OpenStatistics() =>
        OpenPage(
            "statistics",
            "Statistics",
            "Insights into your screenshot library.",
            () => new StatisticsForm(
                new StatisticsRepository()
            )
        );

    // SHARED MDI NAVIGATION
    // Help > Contact Us... (menu only; not in the sidebar).
    public void OpenContactUs() =>
        OpenPage(
            "contact-us",
            "Contact Us",
            "Send a message to the RecallFrame team.",
            () => new ContactUsForm(new ContactMessageRepository()));

    private void OpenPage(
        string key,
        string title,
        string description,
        Func<Form>? formFactory = null)
    {
        if (openPages.TryGetValue(key, out Form? existing)
            && !existing.IsDisposed)
        {
            mainForm.ActivateTabbedPage(existing);
            return;
        }

        Form page = formFactory?.Invoke()
            ?? new TemporaryNavigationForm(title, description);

        page.Text = title;
        page.MdiParent = mainForm;
        page.FormBorderStyle = FormBorderStyle.None;
        page.WindowState = FormWindowState.Normal;
        page.ShowInTaskbar = false;
        page.Tag = false;

        page.FormClosed += (_, _) => openPages.Remove(key);

        openPages[key] = page;

        page.Show();

        // Keep MDI pages without window chrome.
        page.WindowState = FormWindowState.Normal;
        page.FormBorderStyle = FormBorderStyle.None;
        page.ControlBox = false;

        mainForm.RegisterMdiPage(page);
    }
}

// TEMPORARY PAGES FOR SCREENS NOT YET INTEGRATED
internal sealed class TemporaryNavigationForm : Form
{
    public TemporaryNavigationForm(
        string title,
        string description)
    {
        Text = title;
        BackColor = Color.FromArgb(247, 249, 248);
        Padding = new Padding(44, 38, 44, 38);
        StartPosition = FormStartPosition.Manual;

        Label eyebrow = new()
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(65, 126, 104),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Text = "RECALLFRAME WORKSPACE"
        };

        Label heading = new()
        {
            AutoSize = true,
            ForeColor = Color.FromArgb(30, 42, 37),
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            Text = title,
            Margin = new Padding(0, 12, 0, 12)
        };

        Label body = new()
        {
            AutoSize = true,
            MaximumSize = new Size(680, 0),
            ForeColor = Color.FromArgb(96, 111, 104),
            Font = new Font("Segoe UI", 11F),
            Text = description + Environment.NewLine +
                   Environment.NewLine +
                   "This destination is pending integration with its student-owned screen."
        };

        FlowLayoutPanel content = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        content.Controls.Add(eyebrow);
        content.Controls.Add(heading);
        content.Controls.Add(body);

        Controls.Add(content);
    }
}
