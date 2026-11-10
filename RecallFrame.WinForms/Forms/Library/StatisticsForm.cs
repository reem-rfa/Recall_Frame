using RecallFrame.Core.Interfaces;

namespace RecallFrame.WinForms.Forms.Library;

// شاشة الإحصائيات: تعرض أرقام المكتبة من قاعدة البيانات
public partial class StatisticsForm : Form
{
    private readonly IStatisticsRepository _statistics;

    public StatisticsForm(IStatisticsRepository statistics)
    {
        InitializeComponent();
        _statistics = statistics;

        // تحديث الأرقام كل ما ترجعين للصفحة
        Activated += async (_, _) => await LoadStatisticsAsync();
    }

    // عند فتح الشاشة نجيب الأرقام
    private async void StatisticsForm_Load(object? sender, EventArgs e)
    {
        await LoadStatisticsAsync();
    }

    // جلب الأرقام من قاعدة البيانات وعرضها
    private async Task LoadStatisticsAsync()
    {
        try
        {
            var stats = await _statistics.GetStatisticsAsync();

            // البطاقات الأربع
            lblTotalValue.Text = stats.TotalScreenshots.ToString();
            lblOcrValue.Text = stats.CompletedCount.ToString();
            lblFavValue.Text = stats.FavoriteCount.ToString();
            lblColValue.Text = stats.CollectionCount.ToString();

            // النسب تحت الأرقام
            lblOcrNote.Text = Percent(stats.CompletedCount, stats.TotalScreenshots) + " of library";
            lblFavNote.Text = Percent(stats.FavoriteCount, stats.TotalScreenshots) + " of library";

            // بطاقة حالة المعالجة
            lblCompletedValue.Text = stats.CompletedCount.ToString();
            lblFailedValue.Text = stats.FailedCount.ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show("تعذر تحميل الإحصائيات: " + ex.Message, "Statistics",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // حساب النسبة المئوية بدون قسمة على صفر
    private static string Percent(int part, int total)
    {
        if (total == 0)
            return "0%";
        return (part * 100 / total) + "%";
    }
}