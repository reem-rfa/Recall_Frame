using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.WinForms.Forms.Library;

// شاشة المجموعات: إنشاء وتعديل وحذف المجموعات، وإضافة الصور لها وإزالتها
public partial class CollectionsForm : Form
{
    private readonly ICollectionRepository _collections;
    private readonly IScreenshotRepository _screenshots;

    public CollectionsForm(ICollectionRepository collections, IScreenshotRepository screenshots)
    {
        InitializeComponent();
        _collections = collections;
        _screenshots = screenshots;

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
    }

    // 1) تحميل كل المجموعات وعرضها كبطاقات
    private async Task LoadCollectionsAsync()
    {
        try
        {
            ClearCards();
            var list = await _collections.GetAllAsync();

            // حالة فارغة
            lblEmpty.Visible = list.Count == 0;

            foreach (var collection in list)
            {
                var items = await _collections.GetScreenshotsAsync(collection.CollectionId);
                flpCollections.Controls.Add(CreateCard(collection, items));
            }

            ResizeCards();
        }
        catch (Exception ex)
        {
            ShowError("تعذر تحميل المجموعات: " + ex.Message);
        }
    }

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
            ShowError("حدث خطأ: " + ex.Message);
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
            ShowError("حدث خطأ: " + ex.Message);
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
            ShowError("تعذر حذف المجموعة: " + ex.Message);
        }
    }

    // 5) نافذة صور المجموعة: صور مصغرة + إضافة + إزالة + رجوع
    private void OpenContents(Collection collection)
    {
        using var dialog = new Form();
        dialog.SuspendLayout();
        dialog.AutoScaleDimensions = new SizeF(7F, 15F);
        dialog.AutoScaleMode = AutoScaleMode.Font;
        dialog.Font = new Font("Segoe UI", 9F);
        dialog.BackColor = Color.White;
        dialog.Text = collection.Name;
        dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
        dialog.StartPosition = FormStartPosition.CenterParent;
        dialog.MinimizeBox = false;
        dialog.MaximizeBox = false;
        dialog.ClientSize = new Size(760, 560);

        var title = new Label
        {
            Text = collection.Name,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            AutoEllipsis = true,
            Location = new Point(16, 12),
            Size = new Size(728, 30)
        };

        var hint = new Label
        {
            Text = "Click a screenshot to select it. Double-click to view it.",
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true,
            Location = new Point(18, 44)
        };

        // منطقة الصور المصغرة
        var grid = new FlowLayoutPanel
        {
            Location = new Point(16, 70),
            Size = new Size(728, 422),
            AutoScroll = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(245, 247, 249)
        };

        var lblEmptyGrid = new Label
        {
            Text = "No screenshots in this collection yet.",
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true,
            Margin = new Padding(12),
            Visible = false
        };

        var btnAdd = new Button
        {
            Text = "+  Add screenshot",
            BackColor = Color.FromArgb(68, 111, 183),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(16, 508),
            Size = new Size(140, 36)
        };
        btnAdd.FlatAppearance.BorderSize = 0;

        var btnRemove = new Button
        {
            Text = "Remove",
            FlatStyle = FlatStyle.Flat,
            Location = new Point(166, 508),
            Size = new Size(110, 36)
        };

        var btnBack = new Button
        {
            Text = "Back",
            DialogResult = DialogResult.Cancel,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(634, 508),
            Size = new Size(110, 36)
        };

        dialog.Controls.AddRange(new Control[] { title, hint, grid, btnAdd, btnRemove, btnBack });
        dialog.CancelButton = btnBack;
        dialog.ResumeLayout(false);

        // الصورة المختارة حاليًا
        ScreenshotItem? selected = null;
        Panel? selectedCard = null;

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

        // إنشاء صورة مصغرة: صورة + عنوان
        Panel CreateThumb(ScreenshotItem item)
        {
            int W(int value) => dialog.LogicalToDeviceUnits(value);

            var card = new Panel
            {
                Size = new Size(W(168), W(150)),
                Margin = new Padding(W(6)),
                Padding = new Padding(W(4)),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };

            var picture = new PictureBox
            {
                Location = new Point(W(4), W(4)),
                Size = new Size(W(160), W(112)),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 247, 249),
                Image = LoadThumbnail(item.FilePath)
            };

            var lblName = new Label
            {
                Text = item.Title,
                AutoEllipsis = true,
                Location = new Point(W(4), W(120)),
                Size = new Size(W(160), W(24))
            };

            card.Controls.Add(lblName);
            card.Controls.Add(picture);

            // ضغطة وحدة: تحديد الصورة (لونها يتغير)
            EventHandler select = (_, _) =>
            {
                if (selectedCard != null)
                    selectedCard.BackColor = Color.White;
                card.BackColor = Color.FromArgb(200, 220, 245);
                selectedCard = card;
                selected = item;
            };

            // ضغطتين: فتح الصورة بحجم كبير
            EventHandler view = (_, _) => ShowPreview(item);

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
            var items = await _collections.GetScreenshotsAsync(collection.CollectionId);

            title.Text = $"{collection.Name}  ({items.Count})";
            grid.Controls.Add(lblEmptyGrid);
            lblEmptyGrid.Visible = items.Count == 0;

            foreach (var item in items)
                grid.Controls.Add(CreateThumb(item));
        }

        // إضافة صورة: نعرض الصور اللي مو موجودة في المجموعة
        btnAdd.Click += async (_, _) =>
        {
            try
            {
                var all = await _screenshots.GetRecentAsync(500);
                var existing = await _collections.GetScreenshotsAsync(collection.CollectionId);
                var candidates = all.Where(s => !existing.Any(x => x.ScreenshotId == s.ScreenshotId)).ToList();

                if (candidates.Count == 0)
                {
                    ShowInfo("لا توجد صور متاحة للإضافة.");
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
                ShowError("تعذر إضافة الصورة: " + ex.Message);
            }
        };

        // إزالة الصورة المحددة (الصورة تبقى في المكتبة)
        btnRemove.Click += async (_, _) =>
        {
            if (selected == null)
            {
                ShowInfo("اختاري صورة أولًا.");
                return;
            }

            try
            {
                await _collections.RemoveScreenshotAsync(collection.CollectionId, selected.ScreenshotId);
                await ReloadAsync();
            }
            catch (Exception ex)
            {
                ShowError("تعذر إزالة الصورة: " + ex.Message);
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
                ShowError("تعذر تحميل صور المجموعة: " + ex.Message);
            }
        };

        // عند الإغلاق نحرر ملفات الصور
        dialog.FormClosed += (_, _) => ClearGrid();

        dialog.ShowDialog(this);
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
            ShowInfo("ملف الصورة غير موجود.");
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