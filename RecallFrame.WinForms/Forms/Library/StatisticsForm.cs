using System.Globalization;
using RecallFrame.Core.Interfaces;

namespace RecallFrame.WinForms.Forms.Library;

// شاشة الإحصائيات: تعرض أرقام المكتبة من قاعدة البيانات
public partial class StatisticsForm : Form
{
    private readonly IStatisticsRepository _statistics;

    // أرقام بطاقة المعالجة
    private Label lblCompletedValue = null!;
    private Label lblPendingValue = null!;
    private Label lblFailedValue = null!;
    private Label lblAiValue = null!;

    // أرقام بطاقة التخزين
    private Label lblImageFilesValue = null!;
    private Label lblDatabaseValue = null!;
    private Label lblAverageValue = null!;
    private Label lblOldestValue = null!;

    public StatisticsForm(IStatisticsRepository statistics)
    {
        InitializeComponent();
        _statistics = statistics;

        // تحديث الأرقام كل ما ترجعين للصفحة
        Activated += async (_, _) => await LoadStatisticsAsync();

        // ترتيب البطاقات كل ما يتغير حجم الصفحة
        Resize += (_, _) => ArrangeLayout();
    }

    // عند فتح الشاشة نرتب البطاقات ونجيب الأرقام
    private async void StatisticsForm_Load(object? sender, EventArgs e)
    {
        BuildRows();
        ArrangeLayout();
        await LoadStatisticsAsync();
    }

    // إنشاء صفوف بطاقتي المعالجة والتخزين
    private void BuildRows()
    {
        // صفوف بطاقة المعالجة
        lblCompletedValue = AddRow(pnlProcessing, 0, "Successfully processed");
        lblPendingValue = AddRow(pnlProcessing, 1, "Pending");
        lblFailedValue = AddRow(pnlProcessing, 2, "Failed");
        lblFailedValue.ForeColor = Color.FromArgb(192, 57, 43);
        lblAiValue = AddRow(pnlProcessing, 3, "With AI descriptions");

        // صفوف بطاقة التخزين
        lblImageFilesValue = AddRow(pnlStorage, 0, "Image files");
        lblDatabaseValue = AddRow(pnlStorage, 1, "Database size");
        lblAverageValue = AddRow(pnlStorage, 2, "Average file size");
        lblOldestValue = AddRow(pnlStorage, 3, "Oldest screenshot");
    }

    // جلب الأرقام من قاعدة البيانات وعرضها
    private async Task LoadStatisticsAsync()
    {
        // الصفوف تنبني عند فتح الشاشة، فما نحمّل قبلها
        if (lblCompletedValue == null)
            return;

        try
        {
            var stats = await _statistics.GetStatisticsAsync();

            // البطاقات الأربع
            lblTotalValue.Text = stats.TotalScreenshots.ToString();
            lblOcrValue.Text = stats.CompletedCount.ToString();
            lblFavValue.Text = stats.FavoriteCount.ToString();
            lblColValue.Text = stats.CollectionCount.ToString();

            // النصوص تحت الأرقام
            lblOcrNote.Text = Percent(stats.CompletedCount, stats.TotalScreenshots) + " of library";
            lblFavNote.Text = Percent(stats.FavoriteCount, stats.TotalScreenshots) + " of library";
            lblColNote.Text = stats.GroupedItemsCount + " grouped items";

            // بطاقة المعالجة
            lblCompletedValue.Text = stats.CompletedCount.ToString();
            lblPendingValue.Text = stats.PendingCount.ToString();
            lblFailedValue.Text = stats.FailedCount.ToString();
            lblAiValue.Text = stats.AiDescriptionCount.ToString();

            // بطاقة التخزين
            lblImageFilesValue.Text = FormatSize(stats.TotalStorageBytes);
            lblDatabaseValue.Text = FormatSize(stats.DatabaseBytes);
            lblAverageValue.Text = stats.TotalScreenshots == 0
                ? "0 B"
                : FormatSize(stats.TotalStorageBytes / stats.TotalScreenshots);
            lblOldestValue.Text = stats.OldestScreenshotAt == null
                ? "-"
                : stats.OldestScreenshotAt.Value.ToString("MMM d, yyyy", CultureInfo.GetCultureInfo("en-US"));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not load statistics: " + ex.Message, "Statistics",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // إضافة صف داخل بطاقة: خط فاصل + اسم يسار + رقم يمين (ترجع label الرقم)
    private Label AddRow(Panel panel, int row, string caption)
    {
        int W(int value) => LogicalToDeviceUnits(value);
        int top = W(50) + row * W(42);

        var line = new Panel
        {
            BackColor = Color.FromArgb(229, 231, 235),
            Location = new Point(W(15), top),
            Size = new Size(panel.ClientSize.Width - W(30), 1),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var lblCaption = new Label
        {
            Text = caption,
            ForeColor = Color.FromArgb(107, 114, 128),
            AutoSize = true,
            Location = new Point(W(15), top + W(12))
        };

        var lblValue = new Label
        {
            Text = "0",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight,
            Size = new Size(W(140), W(20)),
            Location = new Point(panel.ClientSize.Width - W(155), top + W(10)),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        panel.Controls.Add(line);
        panel.Controls.Add(lblCaption);
        panel.Controls.Add(lblValue);
        return lblValue;
    }

    // توزيع البطاقات حسب عرض الصفحة: 4 في السطر إذا عريضة، و2 إذا ضيقة
    private void ArrangeLayout()
    {
        int W(int value) => LogicalToDeviceUnits(value);
        int margin = W(30);
        int gap = W(15);
        int width = Math.Max(ClientSize.Width - margin * 2, W(300));

        // نبدأ من مكان التمرير الحالي عشان ما تتلخبط الأماكن لو الصفحة منزّلة
        int left = margin + AutoScrollPosition.X;
        int top = W(115) + AutoScrollPosition.Y;

        bool wide = width >= W(860);
        int columns = wide ? 4 : 2;
        int cardWidth = (width - gap * (columns - 1)) / columns;
        int cardHeight = pnlTotal.Height;

        // البطاقات الأربع
        Panel[] cards = { pnlTotal, pnlOcr, pnlFav, pnlCol };
        for (int i = 0; i < cards.Length; i++)
        {
            int col = i % columns;
            int row = i / columns;
            cards[i].SetBounds(left + col * (cardWidth + gap), top + row * (cardHeight + gap), cardWidth, cardHeight);
        }
        top += (cards.Length / columns) * (cardHeight + gap);

        // بطاقتي المعالجة والتخزين: جنب بعض إذا عريضة، وتحت بعض إذا ضيقة
        int boxHeight = pnlProcessing.Height;
        if (wide)
        {
            int half = (width - gap) / 2;
            pnlProcessing.SetBounds(left, top, half, boxHeight);
            pnlStorage.SetBounds(left + half + gap, top, half, boxHeight);
            top += boxHeight + gap;
        }
        else
        {
            pnlProcessing.SetBounds(left, top, width, boxHeight);
            top += boxHeight + gap;
            pnlStorage.SetBounds(left, top, width, boxHeight);
            top += boxHeight + gap;
        }

        // الملاحظة تحت الكل بعرض الصفحة
        pnlNote.SetBounds(left, top + W(5), width, pnlNote.Height);
    }

    // تحويل الحجم من بايت إلى KB / MB / GB
    private static string FormatSize(long bytes)
    {
        var culture = CultureInfo.InvariantCulture;
        if (bytes >= 1024L * 1024 * 1024)
            return (bytes / (1024.0 * 1024 * 1024)).ToString("0.##", culture) + " GB";
        if (bytes >= 1024 * 1024)
            return (bytes / (1024.0 * 1024)).ToString("0.#", culture) + " MB";
        if (bytes >= 1024)
            return (bytes / 1024.0).ToString("0", culture) + " KB";
        return bytes + " B";
    }

    // حساب النسبة المئوية بدون قسمة على صفر
    private static string Percent(int part, int total)
    {
        if (total == 0)
            return "0%";
        return (part * 100 / total) + "%";
    }
}