using System.Globalization;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;

namespace RecallFrame.WinForms.Forms.Content;

// الفورم تتكلم مع Interfaces فقط (لا SQL هنا). الاستدعاء:
//   new ScreenshotDetailsForm(id, screenshotRepository, navigationService, tagRepository)
// tagRepository اختياري إلى أن تسلّم الطالبة 4 الـTagRepository.
public partial class ScreenshotDetailsForm : Form
{
    private const int MaxTitleLength = 200; // Screenshots.Title NVARCHAR(200)
    private const int MaxTagLength = 50;    // Tags.Name NVARCHAR(50)

    private static readonly Color Primary = Color.FromArgb(68, 111, 183);
    private static readonly Color Ink = Color.FromArgb(33, 43, 54);

    private readonly int _screenshotId;
    private readonly IScreenshotRepository? _screenshots;
    private readonly INavigationService? _navigation;
    private readonly ITagRepository? _tags;

    private bool _loaded;         // تحمّلت بيانات الصورة بنجاح
    private bool _busy;           // عملية حفظ شغالة (تمنع الضغط المتكرر)
    private bool _tagsAvailable;  // الوسوم متاحة وتحمّلت
    private bool _isFavorite;

    // Set by the navigation service so Back returns to the page that opened Details.
    public Action? BackAction { get; set; }

    // يحتاجه Visual Studio Designer فقط ليعرض الفورم. لا تستخدمينه بالكود.
    public ScreenshotDetailsForm()
    {
        InitializeComponent();
        ApplyState();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && _loaded && !_busy)
            {
                await RefreshOcrStatusAsync();
            }
        };
    }

    public ScreenshotDetailsForm(int screenshotId, IScreenshotRepository screenshots,
        INavigationService navigation, ITagRepository? tags = null) : this()
    {
        _screenshotId = screenshotId;
        _screenshots = screenshots;
        _navigation = navigation;
        _tags = tags;
    }

    // تجيب بيانات الصورة من قاعدة البيانات وتفعّل الأزرار
    private async void ScreenshotDetailsForm_Load(object? sender, EventArgs e)
    {
        ApplyState();
        if (_screenshots is null) return; // وضع الـDesigner


        try
        {
            var item = await _screenshots.GetByIdAsync(_screenshotId);
            if (IsDisposed) return;
            if (item is null) { ShowFeedback($"Screenshot #{_screenshotId} was not found.", error: true); return; }

            txtTitle.Text = item.Title;
            lblCaptured.Text = item.CapturedAt.ToString("MMM d, yyyy 'at' h:mm tt", CultureInfo.InvariantCulture);
            lblFileSize.Text = FormatSize(item.FileSize);
            lblDimensions.Text = item.Width > 0 ? $"{item.Width} × {item.Height}" : "-";
            ShowLocation(item.FilePath);
            ShowOcrStatus(item.OcrStatus);
            ApplyFavorite(item.IsFavorite);
            await LoadImageAsync(item.FilePath);
            if (IsDisposed) return;

            _loaded = true;
            ApplyState();
            await LoadTagsAsync(); // لو فشلت الوسوم، باقي الفورم يبقى شغّال
        }
        catch (Exception ex)
        {
            if (!IsDisposed) ShowFeedback("Could not load screenshot: " + ex.Message, error: true);
        }
    }

    // ---------- الصورة ----------
    private async Task LoadImageAsync(string path)
    {
        try
        {
            var bytes = await File.ReadAllBytesAsync(path); // نقرأ الملف كاملًا فلا يبقى مقفولًا

            using var stream = new MemoryStream(bytes);
            using var loadedImage = Image.FromStream(stream);
            var newImage = new Bitmap(loadedImage); // نسخة مستقلة عن الـstream

            if (IsDisposed) { newImage.Dispose(); return; }

            var oldImage = picScreenshot.Image;
            picScreenshot.Image = newImage;
            oldImage?.Dispose();
            lblImageMissing.Visible = false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException)
        {
            if (IsDisposed) return;
            var oldImage = picScreenshot.Image;
            picScreenshot.Image = null;
            oldImage?.Dispose();
            lblImageMissing.Visible = true;
        }
    }

    // ---------- الموقع ----------
    private void ShowLocation(string filePath)
    {
        var folder = Path.GetDirectoryName(filePath);
        string shown = string.IsNullOrEmpty(folder) ? filePath : ShortenFolder(folder);
        lblLocation.Text = shown;
        toolTip1.SetToolTip(lblLocation, filePath); // المسار الكامل عند التمرير
    }

    private static string ShortenFolder(string folder)
    {
        var parts = folder.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar },
            StringSplitOptions.RemoveEmptyEntries);
        return parts.Length <= 2 ? folder : @"...\" + string.Join(@"\", parts[^2..]);
    }

    // ---------- الوسوم ----------
    private async Task LoadTagsAsync()
    {
        if (_tags is null)
        {
            _tagsAvailable = false;
            ShowTagsMessage("Tags are not available yet.");
            ApplyState();
            return;
        }
        try
        {
            var tags = await _tags.GetByScreenshotIdAsync(_screenshotId);
            if (IsDisposed) return;
            RenderTags(tags.Select(t => (t.TagId, t.Name)).ToList());
            _tagsAvailable = true;
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            _tagsAvailable = false;
            ShowTagsMessage("Tags could not be loaded.");
            ShowFeedback("Could not load tags: " + ex.Message, error: true);
        }
        ApplyState();
    }

    private void ClearTagControls()
    {
        foreach (var control in pnlTags.Controls.Cast<Control>().Where(c => c != lnkAddTag).ToArray())
        {
            pnlTags.Controls.Remove(control);
            control.Dispose();
        }
    }

    private void RenderTags(List<(int Id, string Name)> tags)
    {
        ClearTagControls();
        foreach (var (id, name) in tags) pnlTags.Controls.Add(CreateChip(id, name));
        if (tags.Count == 0) pnlTags.Controls.Add(CreateHint("No tags yet"));
        pnlTags.Controls.SetChildIndex(lnkAddTag, pnlTags.Controls.Count - 1); // "+ Add tag" دائمًا آخر شيء
    }

    private void ShowTagsMessage(string text)
    {
        ClearTagControls();
        pnlTags.Controls.Add(CreateHint(text));
        pnlTags.Controls.SetChildIndex(lnkAddTag, pnlTags.Controls.Count - 1);
    }

    private static Label CreateHint(string text) => new()
    {
        AutoSize = true,
        Text = text,
        ForeColor = Color.FromArgb(111, 126, 145),
        Font = new Font("Segoe UI", 9.5F),
        Margin = new Padding(0, 4, 8, 6)
    };

    // شريحة وسم: الاسم + × لإزالته من هذي الصورة فقط
    private Control CreateChip(int tagId, string name)
    {
        var chip = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            BackColor = Color.FromArgb(232, 241, 251),
            Margin = new Padding(0, 0, 6, 6),
            Padding = new Padding(8, 3, 4, 3)
        };
        var label = new Label
        {
            AutoSize = true,
            Text = name,
            ForeColor = Primary,
            Font = new Font("Segoe UI", 9.5F),
            Margin = new Padding(0, 0, 6, 0)
        };
        var remove = new Label
        {
            AutoSize = true,
            Text = "×",
            ForeColor = Primary,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Margin = Padding.Empty
        };
        toolTip1.SetToolTip(remove, $"Remove \"{name}\" from this screenshot");
        remove.Click += async (_, _) => await RemoveTagAsync(tagId, name);
        chip.Controls.Add(label);
        chip.Controls.Add(remove);
        return chip;
    }

    private Task RemoveTagAsync(int tagId, string name) => RunBusyAsync(async () =>
    {
        try
        {
            // RemoveFromScreenshotAsync فقط. لا DeleteAsync أبدًا، لأنه يحذف الوسم من المكتبة كلها.
            await _tags!.RemoveFromScreenshotAsync(_screenshotId, tagId);
            if (IsDisposed) return;
            await LoadTagsAsync();
            ShowFeedback($"Removed \"{name}\" from this screenshot.");
        }
        catch (Exception ex) { if (!IsDisposed) ShowFeedback("Could not remove tag: " + ex.Message, error: true); }
    });

    private async void lnkAddTag_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (_tags is null || !_loaded || _busy) return;
        await RunBusyAsync(async () =>
        {
            try
            {
                var all = await _tags.GetAllAsync();
                var current = await _tags.GetByScreenshotIdAsync(_screenshotId);
                if (IsDisposed) return;

                var currentIds = current.Select(t => t.TagId).ToHashSet();
                var suggestions = all.Where(t => !currentIds.Contains(t.TagId))
                                     .Select(t => t.Name).OrderBy(n => n).ToList();

                var name = PromptForTagName(suggestions)?.Trim();
                if (name is null) return; // المستخدم ألغى
                if (name.Length == 0) { ShowFeedback("Tag name cannot be empty.", error: true); return; }
                if (name.Length > MaxTagLength) { ShowFeedback($"Tag name cannot exceed {MaxTagLength} characters.", error: true); return; }

                var existing = all.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
                if (existing is not null && currentIds.Contains(existing.TagId))
                { ShowFeedback($"This screenshot already has the tag \"{existing.Name}\".", error: true); return; }

                int tagId = existing?.TagId ?? await _tags.InsertAsync(name); // ننشئ وسمًا جديدًا فقط إذا ما كان موجودًا
                await _tags.AddToScreenshotAsync(_screenshotId, tagId);
                if (IsDisposed) return;
                await LoadTagsAsync();
                ShowFeedback($"Tag \"{name}\" added.");
            }
            catch (Exception ex) { if (!IsDisposed) ShowFeedback("Could not add tag: " + ex.Message, error: true); }
        });
    }

    // نافذة صغيرة جاهزة (مو فورم رئيسي): تختارين وسمًا موجودًا أو تكتبين اسمًا جديدًا
    private string? PromptForTagName(IReadOnlyList<string> suggestions)
    {
        int Px(int logical) => LogicalToDeviceUnits(logical);

        using var dialog = new Form
        {
            Text = "Add tag",
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            AutoScaleMode = AutoScaleMode.None,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Font = Font,
            Padding = new Padding(Px(16))
        };
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDown,
            MaxLength = MaxTagLength,
            Width = Px(280),
            AutoCompleteMode = AutoCompleteMode.SuggestAppend,
            AutoCompleteSource = AutoCompleteSource.ListItems,
            Margin = new Padding(0, Px(6), 0, Px(12))
        };
        combo.Items.AddRange(suggestions.Cast<object>().ToArray());
        var ok = new Button { Text = "Add", DialogResult = DialogResult.OK, AutoSize = true, MinimumSize = new Size(Px(80), Px(30)) };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true, MinimumSize = new Size(Px(80), Px(30)) };
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
        buttons.Controls.Add(ok);
        buttons.Controls.Add(cancel);
        var layout = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false
        };
        layout.Controls.Add(new Label { AutoSize = true, Text = "Choose an existing tag or type a new one:" });
        layout.Controls.Add(combo);
        layout.Controls.Add(buttons);
        dialog.Controls.Add(layout);
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;

        return dialog.ShowDialog(this) == DialogResult.OK ? combo.Text : null;
    }

    // ---------- العنوان ----------
    private async void btnSaveTitle_Click(object? sender, EventArgs e)
    {
        var title = txtTitle.Text.Trim();
        if (title.Length == 0) { ShowFeedback("Title cannot be empty.", error: true); return; }
        if (title.Length > MaxTitleLength) { ShowFeedback($"Title cannot exceed {MaxTitleLength} characters.", error: true); return; }

        await RunBusyAsync(async () =>
        {
            try
            {
                await _screenshots!.UpdateTitleAsync(_screenshotId, title);
                if (!IsDisposed) { txtTitle.Text = title; ShowFeedback("Title saved."); }
            }
            catch (Exception ex) { if (!IsDisposed) ShowFeedback("Could not save title: " + ex.Message, error: true); }
        });
    }

    // ---------- المفضلة ----------
    private async void btnFavorite_Click(object? sender, EventArgs e) => await RunBusyAsync(async () =>
    {
        var target = !_isFavorite;
        try
        {
            await _screenshots!.SetFavoriteAsync(_screenshotId, target);
            if (IsDisposed) return;
            ApplyFavorite(target); // نغيّر الزر بعد نجاح الحفظ فقط
            ShowFeedback(target ? "Added to Favorites." : "Removed from Favorites.");
        }
        catch (Exception ex) { if (!IsDisposed) ShowFeedback("Could not update favorite: " + ex.Message, error: true); }
    });

    private void ApplyFavorite(bool isFavorite)
    {
        _isFavorite = isFavorite;
        btnFavorite.Text = isFavorite ? "★  Favorited" : "☆  Favorite";
        btnFavorite.BackColor = isFavorite ? Color.FromArgb(232, 241, 251) : Color.White;
        btnFavorite.ForeColor = isFavorite ? Primary : Ink;
    }

    // ---------- التنقل ----------
    private void btnOpenOcr_Click(object? sender, EventArgs e) => _navigation?.OpenOcrReader(_screenshotId);
    private void btnAiDescription_Click(object? sender, EventArgs e) => _navigation?.OpenAiDescription(_screenshotId);

    // ---------- مساعدات ----------
    // يشغّل عملية حفظ مرة واحدة فقط في نفس الوقت ويعطّل الأزرار أثناءها
    private async Task RunBusyAsync(Func<Task> action)
    {
        if (_busy) return;
        _busy = true;
        ApplyState();
        try { await action(); }
        finally { _busy = false; if (!IsDisposed) ApplyState(); }
    }

    private void ApplyState()
    {
        bool ready = _loaded && !_busy;
        txtTitle.Enabled = btnSaveTitle.Enabled = btnFavorite.Enabled = ready;
        btnOpenOcr.Enabled = btnAiDescription.Enabled = ready;
        lnkAddTag.Enabled = ready && _tagsAvailable;
        btnBack.Enabled = BackAction is not null || _navigation is not null;
    }

    private void ShowFeedback(string text, bool error = false)
    {
        lblFeedback.ForeColor = error ? Color.FromArgb(176, 58, 46) : Color.FromArgb(46, 125, 80);
        lblFeedback.Text = text;
        toolTip1.SetToolTip(lblFeedback, text);
    }
    private bool _refreshingOcrStatus = false;

    private async Task RefreshOcrStatusAsync()
    {
        if (_screenshots is null ||
            !_loaded ||
            IsDisposed ||
            _refreshingOcrStatus)
        {
            return;
        }

        _refreshingOcrStatus = true;

        try
        {
            var screenshot =
                await _screenshots.GetByIdAsync(_screenshotId);

            if (IsDisposed || screenshot is null)
                return;

            ShowOcrStatus(screenshot.OcrStatus);
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                ShowFeedback(
                    "Could not refresh OCR status: " + ex.Message,
                    error: true);
            }
        }
        finally
        {
            _refreshingOcrStatus = false;
        }
    }

    private void ShowOcrStatus(OcrStatus status)
    {
        lblOcrStatus.Text = status.ToString();
        lblOcrStatus.BackColor = status switch
        {
            OcrStatus.Completed => Color.FromArgb(236, 247, 240),
            OcrStatus.Failed => Color.FromArgb(251, 241, 240),
            OcrStatus.Processing => Color.FromArgb(232, 241, 251),
            _ => Color.FromArgb(252, 247, 226) // Pending
        };
    }

    private static string FormatSize(long bytes) => bytes switch
    {
        <= 0 => "-",
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:0.#} KB",
        _ => $"{bytes / 1024.0 / 1024.0:0.#} MB"
    };

    private void btnBack_Click(object sender, EventArgs e)
    {
        if (BackAction is not null)
        {
            BackAction();
            return;
        }

        // Safe fallback if the original page is no longer available.
        _navigation?.OpenHome();
    }
}
