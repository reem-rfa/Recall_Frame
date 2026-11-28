using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.WinForms.Navigation;
using RecallFrame.WinForms.Controls;

namespace RecallFrame.WinForms.Forms.Library;

// شاشة المجموعات: إنشاء وتعديل وحذف المجموعات، وإضافة الصور لها وإزالتها
public partial class CollectionsForm : Form
{
    private readonly ICollectionRepository _collections;
    private readonly IScreenshotRepository _screenshots;
    private readonly Action<int, Form, Action> _openDetailsFromCollection;
    private readonly LibraryFolderScope? _folderScope;
    private readonly SemaphoreSlim _loadGate = new(1);
    private bool _hasLoadedCollections;

    // Restore the same gallery window (including its resized dimensions)
    // when Screenshot Details navigates back to the collection.
    private sealed record GalleryReturnState(
        Rectangle NormalBounds,
        Size NormalClientSize,
        FormWindowState WindowState,
        int ScrollOffset);

    public CollectionsForm(
        ICollectionRepository collections,
        IScreenshotRepository screenshots,
        Action<int, Form, Action> openDetailsFromCollection,
        LibraryFolderScope? folderScope = null)
    {
        InitializeComponent();
        _collections = collections;
        _screenshots = screenshots;
        _openDetailsFromCollection = openDetailsFromCollection;
        _folderScope = folderScope;
        Activated += async (_, _) =>
        {
            if (_hasLoadedCollections)
                await LoadCollectionsAsync();
        };

        // الشاشة تتمدد مع حجم الصفحة (مثل Home)
        flpCollections.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlNote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        // نص الملاحظة ينزل سطر جديد إذا الصفحة ضيقة
        lblNoteText.AutoSize = false;
        lblNoteText.Width = pnlNote.ClientSize.Width - lblNoteText.Left - 10;
        lblNoteText.Height = pnlNote.ClientSize.Height - lblNoteText.Top;
        lblNoteText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        // نعيد توزيع البطاقات كل ما يتغير العرض
        flpCollections.Resize += (_, _) => ResizeCards();
    }

    // عند فتح الشاشة نحمّل المجموعات
    private async void CollectionsForm_Load(object? sender, EventArgs e)
    {
        await LoadCollectionsAsync();
        _hasLoadedCollections = true;
    }

    // 1) تحميل كل المجموعات وعرضها كبطاقات
    private async Task LoadCollectionsAsync()
    {
        if (IsDisposed || Disposing)
            return;

        await _loadGate.WaitAsync();
        try
        {
            if (IsDisposed || Disposing)
                return;
            var selection = await GetFolderSelectionAsync();
            var list = await _collections.GetAllAsync();
            if (IsDisposed || Disposing)
                return;
            ClearCards();

            // حالة فارغة
            lblEmpty.Visible = list.Count == 0;

            foreach (var collection in list)
            {
                var items = (await _collections.GetScreenshotsAsync(collection.CollectionId))
                    .Where(selection.Includes).ToList();
                if (IsDisposed || Disposing)
                    return;
                flpCollections.Controls.Add(CreateCard(collection, items));
            }

            ResizeCards();
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
                ShowError("Could not load collections: " + ex.Message);
        }
        finally
        {
            _loadGate.Release();
        }
    }

    private Task<LibraryFolderSelection> GetFolderSelectionAsync() =>
        _folderScope?.GetSelectionAsync() ?? Task.FromResult(default(LibraryFolderSelection));

    // 2) زر إنشاء مجموعة جديدة
    private async void btnNew_Click(object? sender, EventArgs e)
    {
        var name = Prompt("New collection", "اسم المجموعة:");
        if (name == null)
            return;

        try
        {
            await _collections.InsertAsync(name);
            await LoadCollectionsAsync();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Something went wrong: " + ex.Message);
        }
    }

    // 3) إعادة تسمية مجموعة
    private async Task RenameAsync(Collection collection)
    {
        var name = Prompt("Rename collection", "الاسم الجديد:", collection.Name);
        if (name == null)
            return;

        try
        {
            await _collections.UpdateNameAsync(collection.CollectionId, name);
            await LoadCollectionsAsync();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Something went wrong: " + ex.Message);
        }
    }

    // 4) حذف مجموعة بعد التأكيد (الصور نفسها ما تنحذف)
    private async Task DeleteAsync(Collection collection)
    {
        var answer = MessageBox.Show(
            $"هل تريدين حذف مجموعة \"{collection.Name}\"؟\nالصور نفسها لن تُحذف من المكتبة.",
            "Delete collection", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            await _collections.DeleteAsync(collection.CollectionId);
            await LoadCollectionsAsync();
        }
        catch (Exception ex)
        {
            ShowError("Could not delete the collection: " + ex.Message);
        }
    }

    // 5) نافذة صور المجموعة: صور مصغرة + إضافة + إزالة + رجوع
    private void OpenContents(Collection collection, GalleryReturnState? restore = null)
    {
        using var dialog = new Form();
        int W(int value) => LogicalToDeviceUnits(value);
        Rectangle workArea = Screen.FromControl(this).WorkingArea;
        var defaultClientSize = new Size(
            Math.Min(W(820), workArea.Width - W(36)),
            Math.Min(W(510), workArea.Height - W(56)));
        dialog.SuspendLayout();
        dialog.AutoScaleMode = AutoScaleMode.None;
        dialog.Font = new Font("Segoe UI", 9F);
        dialog.BackColor = Color.White;
        dialog.Text = collection.Name;
        dialog.FormBorderStyle = FormBorderStyle.Sizable;
        dialog.SizeGripStyle = SizeGripStyle.Show;
        dialog.MinimumSize = new Size(
            Math.Min(W(420), workArea.Width - W(20)),
            Math.Min(W(310), workArea.Height - W(20)));
        dialog.StartPosition = restore is null
            ? FormStartPosition.CenterParent
            : FormStartPosition.Manual;
        dialog.MinimizeBox = false;
        dialog.MaximizeBox = true;
        dialog.ClientSize = defaultClientSize;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(W(18)),
            ColumnCount = 1,
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Double-click closes the modal gallery before opening an MDI page.
        // Keeping a modal dialog open would block Screenshot Details.
        int? requestedDetailsId = null;
        GalleryReturnState? returnState = null;

        var title = new Label
        {
            Text = collection.Name,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            Height = W(32),
            Margin = new Padding(0, 0, 0, W(4)),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var hint = new Label
        {
            Text = "Click to select for removal. Double-click to open Screenshot Details.",
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, W(10))
        };
        void FitHint() => hint.MaximumSize = new Size(
            Math.Max(1, dialog.ClientSize.Width - layout.Padding.Horizontal), 0);
        dialog.ClientSizeChanged += (_, _) => FitHint();
        FitHint();

        // منطقة الصور المصغرة
        var grid = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(245, 247, 249),
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = Padding.Empty
        };

        var lblEmptyGrid = new Label
        {
            Text = "No screenshots in this collection yet.",
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true,
            Margin = new Padding(W(12)),
            Visible = false
        };

        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, W(12), 0, 0)
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var btnAdd = new Button
        {
            Text = "+  Add screenshot",
            BackColor = Color.FromArgb(68, 111, 183),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 0, W(8), 0)
        };
        btnAdd.FlatAppearance.BorderSize = 0;

        var btnRemove = new Button
        {
            Text = "Remove",
            FlatStyle = FlatStyle.Flat,
            Margin = Padding.Empty
        };

        var btnBack = new Button
        {
            Name = "btnBack",
            AccessibleName = "Back to Collections",
            DialogResult = DialogResult.Cancel,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(W(8), 0, 0, 0)
        };

        foreach (Button action in new[] { btnAdd, btnRemove, btnBack })
        {
            action.AutoSize = true;
            action.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            action.Dock = DockStyle.Fill;
            action.MinimumSize = new Size(W(82), W(36));
            action.Padding = new Padding(W(12), W(4), W(12), W(4));
        }
        btnBack.MinimumSize = new Size(W(36), W(36));
        btnBack.Padding = Padding.Empty;
        footer.Controls.Add(btnAdd, 0, 0);
        footer.Controls.Add(btnRemove, 1, 0);
        footer.Controls.Add(btnBack, 3, 0);
        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(hint, 0, 1);
        layout.Controls.Add(grid, 0, 2);
        layout.Controls.Add(footer, 0, 3);
        dialog.Controls.Add(layout);
        dialog.CancelButton = btnBack;
        dialog.ResumeLayout(false);

        // الصورة المختارة حاليًا
        ScreenshotItem? selected = null;
        Panel? selectedCard = null;

        // Make cards fill the row precisely. Change the number of columns
        // as the window gets narrower/wider, while keeping all images in Zoom.
        bool layingOutCards = false;
        void LayoutThumbnails()
        {
            if (layingOutCards || grid.IsDisposed)
                return;

            var cards = grid.Controls.OfType<Panel>().ToList();
            if (cards.Count == 0)
                return;

            layingOutCards = true;
            try
            {
                int margin = W(6);
                (int Width, int PhotoHeight, int Height, int Columns) MeasureCards(int width)
                {
                    int columns = Math.Min(cards.Count, Math.Max(1, width / W(230)));
                    int cardWidth = Math.Clamp(width / columns - 2 * margin, W(16), W(430));
                    int photoHeight = Math.Clamp((int)(cardWidth * 0.58), W(80), W(235));
                    int cardHeight = photoHeight + grid.Font.Height + W(22);
                    return (cardWidth, photoHeight, cardHeight, columns);
                }

                // Compute the columns from the unscrolled width, then reserve the
                // vertical scrollbar once if the cards won't all fit vertically.
                int contentWidth = Math.Max(1, grid.Width - W(4));
                var metrics = MeasureCards(contentWidth);
                int rows = (cards.Count + metrics.Columns - 1) / metrics.Columns;
                if (grid.VerticalScroll.Visible || rows * (metrics.Height + 2 * margin) > grid.Height - W(2))
                    metrics = MeasureCards(contentWidth - Math.Max(
                        SystemInformation.VerticalScrollBarWidth, grid.Width - grid.ClientSize.Width));

                grid.SuspendLayout();
                foreach (Panel card in cards)
                {
                    card.Size = new Size(metrics.Width, metrics.Height);
                    if (card.Controls.OfType<PictureBox>().FirstOrDefault() is PictureBox picture)
                        picture.SetBounds(W(4), W(4), metrics.Width - W(8), metrics.PhotoHeight);
                    if (card.Controls.OfType<Label>().FirstOrDefault() is Label name)
                        name.SetBounds(W(4), metrics.PhotoHeight + W(10),
                            metrics.Width - W(8), name.Font.Height + W(6));
                }
            }
            finally
            {
                grid.ResumeLayout(true);
                grid.PerformLayout();
                layingOutCards = false;
            }
        }

        bool layoutQueued = false;
        grid.ClientSizeChanged += (_, _) =>
        {
            if (layoutQueued || !grid.IsHandleCreated || grid.Disposing)
                return;
            layoutQueued = true;
            // Scrollbar changes can occur during the parent layout pass.
            grid.BeginInvoke((Action)(() =>
            {
                layoutQueued = false;
                if (!grid.IsDisposed && !grid.Disposing)
                    LayoutThumbnails();
            }));
        };

        if (restore is not null)
        {
            // Restore the previous client size once the window frame exists.
            dialog.Shown += (_, _) =>
            {
                dialog.SuspendLayout();
                try
                {
                    if (restore.WindowState == FormWindowState.Maximized)
                    {
                        dialog.Bounds = restore.NormalBounds;
                        dialog.WindowState = FormWindowState.Maximized;
                    }
                    else
                    {
                        Rectangle screen = Screen.FromRectangle(restore.NormalBounds).WorkingArea;
                        int chromeWidth = Math.Max(0, dialog.Width - dialog.ClientSize.Width);
                        int chromeHeight = Math.Max(0, dialog.Height - dialog.ClientSize.Height);
                        dialog.ClientSize = new Size(
                            Math.Min(restore.NormalClientSize.Width,
                                Math.Max(1, screen.Width - chromeWidth)),
                            Math.Min(restore.NormalClientSize.Height,
                                Math.Max(1, screen.Height - chromeHeight)));

                        dialog.Location = new Point(
                            Math.Clamp(restore.NormalBounds.X,
                                screen.Left, Math.Max(screen.Left, screen.Right - dialog.Width)),
                            Math.Clamp(restore.NormalBounds.Y,
                                screen.Top, Math.Max(screen.Top, screen.Bottom - dialog.Height)));
                    }
                }
                finally
                {
                    dialog.ResumeLayout(true);
                }
                LayoutThumbnails();
            };
        }

        // مسح الصور المصغرة وتحرير ملفاتها
        void ClearGrid()
        {
            foreach (Control control in grid.Controls.Cast<Control>().ToList())
            {
                if (control == lblEmptyGrid)
                    continue;
                foreach (var picture in control.Controls.OfType<PictureBox>())
                    picture.Image?.Dispose();
                control.Dispose();
            }
            grid.Controls.Clear();
            selected = null;
            selectedCard = null;
        }

        // New cards are sized by LayoutThumbnails, after the gallery loads.
        Panel CreateThumb(ScreenshotItem item)
        {
            int margin = W(6);
            int cardWidth = W(220);
            int photoHeight = W(120);

            var card = new Panel
            {
                Size = new Size(cardWidth, photoHeight + W(36)),
                Margin = new Padding(margin),
                Padding = new Padding(W(4)),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };

            var picture = new PictureBox
            {
                Location = new Point(W(4), W(4)),
                Size = new Size(cardWidth - W(8), photoHeight),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 247, 249),
                Image = LoadThumbnail(item.FilePath)
            };

            var lblName = new Label
            {
                Text = item.Title,
                AutoEllipsis = true,
                Location = new Point(W(4), photoHeight + W(10)),
                Size = new Size(cardWidth - W(8), W(24))
            };

            card.Controls.Add(lblName);
            card.Controls.Add(picture);

            // ضغطة وحدة: تحديد الصورة (لونها يتغير)
            EventHandler select = (_, _) =>
            {
                bool dark = grid.BackColor.GetBrightness() < .4f;
                if (selectedCard != null)
                    selectedCard.BackColor = dark ? RecallPalette.NightSurface : RecallPalette.Surface;
                card.BackColor = dark ? RecallPalette.NightSelection : RecallPalette.Selection;
                selectedCard = card;
                selected = item;
            };

            // Double-click: navigate to the real Screenshot Details page.
            // Do not keep the collection modal open over the MDI workspace.
            EventHandler view = (_, _) =>
            {
                requestedDetailsId = item.ScreenshotId;
                returnState = new GalleryReturnState(
                    dialog.WindowState == FormWindowState.Normal
                        ? dialog.Bounds
                        : dialog.RestoreBounds,
                    dialog.WindowState == FormWindowState.Normal
                        ? dialog.ClientSize
                        : defaultClientSize,
                    dialog.WindowState,
                    Math.Max(0, -grid.AutoScrollPosition.Y));
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            foreach (Control control in new Control[] { card, picture, lblName })
            {
                control.Click += select;
                control.DoubleClick += view;
            }

            return card;
        }

        // إعادة تحميل صور المجموعة داخل النافذة
        async Task ReloadAsync()
        {
            ClearGrid();
            var selection = await GetFolderSelectionAsync();
            var items = (await _collections.GetScreenshotsAsync(collection.CollectionId))
                .Where(selection.Includes).ToList();
            if (dialog.IsDisposed || dialog.Disposing)
                return;

            title.Text = $"{collection.Name}  ({items.Count})";
            grid.Controls.Add(lblEmptyGrid);
            lblEmptyGrid.Visible = items.Count == 0;

            grid.SuspendLayout();
            try
            {
                foreach (var item in items)
                    grid.Controls.Add(CreateThumb(item));
            }
            finally
            {
                grid.ResumeLayout(true);
            }
            LayoutThumbnails();
            if (restore is not null && restore.ScrollOffset > 0)
                grid.AutoScrollPosition = new Point(0, restore.ScrollOffset);
        }

        // إضافة صورة: نعرض الصور اللي مو موجودة في المجموعة
        btnAdd.Click += async (_, _) =>
        {
            try
            {
                var selection = await GetFolderSelectionAsync();
                var all = await _screenshots.GetLibraryImagesAsync(selection.SourceId);
                var existing = await _collections.GetScreenshotsAsync(collection.CollectionId);
                var candidates = all.Where(s => !existing.Any(x => x.ScreenshotId == s.ScreenshotId)).ToList();

                if (candidates.Count == 0)
                {
                    ShowInfo("There are no screenshots available to add.");
                    return;
                }

                var picked = PickScreenshot(candidates);
                if (picked == null)
                    return;

                await _collections.AddScreenshotAsync(collection.CollectionId, picked.ScreenshotId);
                await ReloadAsync();
            }
            catch (Exception ex)
            {
                ShowError("Could not add the screenshot: " + ex.Message);
            }
        };

        // إزالة الصورة المحددة (الصورة تبقى في المكتبة)
        btnRemove.Click += async (_, _) =>
        {
            if (selected == null)
            {
                ShowInfo("Please select a screenshot first.");
                return;
            }

            try
            {
                await _collections.RemoveScreenshotAsync(collection.CollectionId, selected.ScreenshotId);
                await ReloadAsync();
            }
            catch (Exception ex)
            {
                ShowError("Could not remove the screenshot: " + ex.Message);
            }
        };

        dialog.Load += async (_, _) =>
        {
            try
            {
                await ReloadAsync();
            }
            catch (Exception ex)
            {
                ShowError("Could not load the collection's screenshots: " + ex.Message);
            }
        };

        // عند الإغلاق نحرر ملفات الصور
        dialog.FormClosed += (_, _) => ClearGrid();

        dialog.ShowDialog(this);

        // After ShowDialog exits, the gallery is no longer modal: the normal
        // navigation service can activate Screenshot Details safely.
        if (requestedDetailsId is int screenshotId && returnState is not null)
        {
            GalleryReturnState previousWindow = returnState;
            _openDetailsFromCollection(
                screenshotId,
                this,
                () => OpenContents(collection, previousWindow));
        }
    }

    // نافذة تعرض الصورة بحجم كبير
    private void ShowPreview(ScreenshotItem item)
    {
        using var preview = new Form();
        preview.Text = item.Title;
        preview.StartPosition = FormStartPosition.CenterParent;
        preview.MinimizeBox = false;
        preview.ShowInTaskbar = false;
        preview.BackColor = Color.FromArgb(30, 30, 30);
        preview.ClientSize = new Size(LogicalToDeviceUnits(900), LogicalToDeviceUnits(600));

        var picture = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = LoadThumbnail(item.FilePath)
        };
        preview.Controls.Add(picture);

        if (picture.Image == null)
        {
            ShowInfo("The screenshot file could not be found.");
            return;
        }

        preview.ShowDialog(this);
        picture.Image?.Dispose();
    }

    // إنشاء بطاقة مجموعة مثل Figma: كولاج صور + اسم وعدد فوق الصورة + زر (...)
    private Panel CreateCard(Collection collection, IReadOnlyList<ScreenshotItem> items)
    {
        int W(int value) => LogicalToDeviceUnits(value);

        var card = new Panel
        {
            Size = new Size(W(296), W(185)),
            Margin = new Padding(W(6)),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Cursor = Cursors.Hand
        };

        // الصورة الكبيرة يسار + صورتين صغار يمين
        var bigPicture = CreatePicture(items, 0, new Point(0, 0), new Size(W(196), W(183)));
        var smallTop = CreatePicture(items, 1, new Point(W(198), 0), new Size(W(96), W(90)));
        var smallBottom = CreatePicture(items, 2, new Point(W(198), W(92)), new Size(W(96), W(91)));

        // الصورة الكبيرة تتمدد مع البطاقة، والصغار تلزق يمين
        bigPicture.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        smallTop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        smallBottom.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        // شريط فوق الصورة الكبيرة فيه أيقونة المجلد والاسم والعدد
        var overlay = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = W(58),
            BackColor = Color.FromArgb(215, 255, 255, 255)
        };

        var folderIcon = new Label
        {
            Text = "\uE8B7",
            Font = new Font("Segoe MDL2 Assets", 12F),
            ForeColor = Color.FromArgb(68, 111, 183),
            BackColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(W(10), W(12)),
            Size = new Size(W(34), W(34))
        };

        var lblName = new Label
        {
            Text = collection.Name,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            BackColor = Color.Transparent,
            AutoEllipsis = true,
            Location = new Point(W(52), W(8)),
            Size = new Size(W(140), W(22)),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var lblCount = new Label
        {
            Text = items.Count + " screenshots",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(75, 85, 99),
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(W(52), W(32))
        };

        overlay.Controls.Add(lblCount);
        overlay.Controls.Add(lblName);
        overlay.Controls.Add(folderIcon);
        bigPicture.Controls.Add(overlay);

        // قائمة (...) فيها إعادة التسمية والحذف
        var menu = new ContextMenuStrip();
        menu.Items.Add("Rename", null, async (_, _) => await RenameAsync(collection));
        menu.Items.Add("Delete", null, async (_, _) => await DeleteAsync(collection));

        var btnMore = new Button
        {
            Text = "...",
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            Size = new Size(W(32), W(24)),
            Location = new Point(W(58), W(62))
        };
        btnMore.FlatAppearance.BorderSize = 0;
        btnMore.Click += (_, _) => menu.Show(btnMore, new Point(0, btnMore.Height));
        smallBottom.Controls.Add(btnMore);

        card.Controls.Add(smallBottom);
        card.Controls.Add(smallTop);
        card.Controls.Add(bigPicture);
        card.ContextMenuStrip = menu;

        // الضغط على البطاقة يفتح نافذة صور المجموعة
        EventHandler open = (_, _) =>
        {
            OpenContents(collection);
            // نحدّث البطاقات بعد إغلاق النافذة (عشان يتحدّث العدد والصور)
            BeginInvoke(new Action(async () => await LoadCollectionsAsync()));
        };
        foreach (Control control in new Control[] { card, bigPicture, smallTop, smallBottom, overlay, folderIcon, lblName, lblCount })
            control.Click += open;

        return card;
    }

    // توزيع البطاقات على عرض الصفحة بالتساوي (مثل Home)
    private void ResizeCards()
    {
        int gap = LogicalToDeviceUnits(12);
        int available = flpCollections.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;

        // 3 بطاقات في السطر مثل Home، وأقل إذا الصفحة ضيقة
        int columns = available >= LogicalToDeviceUnits(780) ? 3
                    : available >= LogicalToDeviceUnits(520) ? 2
                    : 1;
        int width = available / columns - gap;

        flpCollections.SuspendLayout();
        foreach (Control card in flpCollections.Controls)
            card.Width = width;
        flpCollections.ResumeLayout();
    }

    // صورة من الكولاج (رمادي فاتح إذا ما فيه صورة كافية)
    private static PictureBox CreatePicture(IReadOnlyList<ScreenshotItem> items, int index, Point location, Size size)
    {
        return new PictureBox
        {
            Location = location,
            Size = size,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(245, 247, 249),
            Image = items.Count > index ? LoadThumbnail(items[index].FilePath) : null
        };
    }

    // مسح البطاقات القديمة وتحرير الصور (عشان ما تنقفل ملفات الصور)
    private void ClearCards()
    {
        foreach (Control card in flpCollections.Controls.Cast<Control>().ToList())
        {
            foreach (var picture in card.Controls.OfType<PictureBox>())
                picture.Image?.Dispose();
            card.ContextMenuStrip?.Dispose();
            card.Dispose();
        }
        flpCollections.Controls.Clear();
    }

    // تحميل صورة مصغرة بدون قفل الملف (ترجع null إذا الملف مفقود)
    private static Image? LoadThumbnail(string path)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var image = Image.FromStream(stream);
            return new Bitmap(image);
        }
        catch
        {
            return null;
        }
    }

    // نافذة صغيرة تطلب نص من المستخدمة (ترجع null إذا ضغطت Cancel)
    private static string? Prompt(string title, string message, string value = "")
    {
        using var dialog = new Form();
        dialog.SuspendLayout();
        dialog.AutoScaleDimensions = new SizeF(7F, 15F);
        dialog.AutoScaleMode = AutoScaleMode.Font;
        dialog.Font = new Font("Segoe UI", 9F);
        dialog.Text = title;
        dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.MinimizeBox = false;
        dialog.MaximizeBox = false;
        dialog.ClientSize = new Size(360, 120);

        var label = new Label { Text = message, Location = new Point(12, 12), AutoSize = true };
        var textBox = new TextBox { Text = value, Location = new Point(12, 38), Width = 336, MaxLength = 100 };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(192, 78), Width = 75 };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(273, 78), Width = 75 };

        dialog.Controls.AddRange(new Control[] { label, textBox, ok, cancel });
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;
        dialog.ResumeLayout(false);

        return dialog.ShowDialog() == DialogResult.OK ? textBox.Text : null;
    }

    // نافذة صغيرة لاختيار صورة من القائمة (ترجع null إذا ضغطت Cancel)
    private static ScreenshotItem? PickScreenshot(List<ScreenshotItem> items)
    {
        using var dialog = new Form();
        dialog.SuspendLayout();
        dialog.AutoScaleDimensions = new SizeF(7F, 15F);
        dialog.AutoScaleMode = AutoScaleMode.Font;
        dialog.Font = new Font("Segoe UI", 9F);
        dialog.Text = "Add screenshot";
        dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.MinimizeBox = false;
        dialog.MaximizeBox = false;
        dialog.ClientSize = new Size(400, 340);

        var list = new ListBox { Location = new Point(12, 12), Size = new Size(376, 270), FormattingEnabled = true };
        list.Format += (_, e) => { if (e.ListItem is ScreenshotItem s) e.Value = s.Title; };
        foreach (var item in items)
            list.Items.Add(item);

        var ok = new Button { Text = "Add", DialogResult = DialogResult.OK, Location = new Point(232, 298), Width = 75 };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(313, 298), Width = 75 };

        dialog.Controls.AddRange(new Control[] { list, ok, cancel });
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;
        dialog.ResumeLayout(false);

        if (dialog.ShowDialog() != DialogResult.OK)
            return null;
        return list.SelectedItem as ScreenshotItem;
    }

    private static void ShowError(string message) =>
        MessageBox.Show(message, "Collections", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void ShowInfo(string message) =>
        MessageBox.Show(message, "Collections", MessageBoxButtons.OK, MessageBoxIcon.Information);
}
