using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Database;
using RecallFrame.DataAccess.Repositories;

// اختبار تكامل ScreenshotRepository على LocalDB الحقيقي.
// يلمس فقط الصفوف اللي مسارها يبدأ بـ Marker، ويحذفها قبل الاختبار وبعده.
const string Marker = @"__RF_TEST__\";
const int SourceId = 1;

var results = new List<(string Name, bool Ok, string Detail)>();
void Check(string name, bool ok, string detail = "") => results.Add((name, ok, detail));

// نقرأ نفس connection string الخاصة بالتطبيق من App.config (بدون نسخها أو حفظها بمكان ثاني)
var configPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\..\..\RecallFrame.WinForms\App.config"));
if (!File.Exists(configPath)) { Console.WriteLine($"App.config غير موجود: {configPath}"); return 2; }
var cs = XDocument.Load(configPath).Descendants("add")
    .First(e => (string?)e.Attribute("name") == "RecallFrameDatabase").Attribute("connectionString")!.Value;
SqlConnectionFactory.Initialize(cs);

async Task<int> Scalar(string sql, params (string, object)[] p)
{
    await using var c = SqlConnectionFactory.CreateConnection();
    await using var cmd = new SqlCommand(sql, c);
    foreach (var (n, v) in p) cmd.Parameters.AddWithValue(n, v);
    await c.OpenAsync();
    return Convert.ToInt32(await cmd.ExecuteScalarAsync());
}
Task CleanTestRows() => Scalar("DELETE FROM dbo.Screenshots WHERE FilePath LIKE @P; SELECT 0", ("@P", Marker.Replace("_", "[_]") + "%"));

var repo = new ScreenshotRepository();
int id = 0;
try
{
    // تحقق قبل أي شيء: المصدر موجود؟
    if (await Scalar("SELECT COUNT(*) FROM dbo.ScreenshotSources WHERE SourceId = @S", ("@S", SourceId)) == 0)
    { Console.WriteLine($"SourceId={SourceId} was not found. Test stopped without changing anything."); return 2; }
    await CleanTestRows(); // يمنع تكرار FilePath لو توقف تشغيل سابق في النص
    int before = await Scalar("SELECT COUNT(*) FROM dbo.Screenshots");

    // 1 Insert
    var item = new ScreenshotItem
    {
        SourceId = SourceId, Title = "Test title", FileName = "test_a.png", FilePath = Marker + "test_a.png",
        OcrStatus = OcrStatus.Pending, CapturedAt = new DateTime(2026, 1, 2, 3, 4, 5),
        FileSize = 5_000_000_000L, Width = 1920, Height = 1080 // FileSize > int لاختبار BIGINT
    };
    id = await repo.InsertAsync(item);
    Check("InsertAsync", id > 0, $"id={id}");

    // 2 GetById
    var g = await repo.GetByIdAsync(id);
    Check("GetByIdAsync fields", g is not null && g.Title == "Test title" && g.FilePath == item.FilePath
        && g.SourceId == SourceId && g.FileName == "test_a.png" && g.FileSize == 5_000_000_000L
        && g.Width == 1920 && g.Height == 1080 && g.OcrStatus == OcrStatus.Pending
        && g.OcrText is null && g.AiDescription is null && !g.IsFavorite);
    Check("GetByIdAsync missing -> null", await repo.GetByIdAsync(-1) is null);

    // 3 UpdateTitle
    await repo.UpdateTitleAsync(id, "عنوان جديد New title");
    Check("UpdateTitleAsync", (await repo.GetByIdAsync(id))!.Title == "عنوان جديد New title");

    // 4 UpdateOcrText
    const string ocr = "مرحبا بالعالم Hello World";
    await repo.UpdateOcrTextAsync(id, ocr, OcrStatus.Completed);
    g = await repo.GetByIdAsync(id);
    Check("UpdateOcrTextAsync", g!.OcrText == ocr && g.OcrStatus == OcrStatus.Completed);

    // 5 SetOcrStatus
    await repo.SetOcrStatusAsync(id, OcrStatus.Failed);
    Check("SetOcrStatusAsync", (await repo.GetByIdAsync(id))!.OcrStatus == OcrStatus.Failed);

    // 6 AiDescription
    await repo.UpdateAiDescriptionAsync(id, "وصف يدوي manual");
    Check("UpdateAiDescriptionAsync", (await repo.GetByIdAsync(id))!.AiDescription == "وصف يدوي manual");

    // 7 Favorite
    await repo.SetFavoriteAsync(id, true);
    bool on = (await repo.GetByIdAsync(id))!.IsFavorite;
    await repo.SetFavoriteAsync(id, false);
    Check("SetFavoriteAsync true/false", on && !(await repo.GetByIdAsync(id))!.IsFavorite);

    // 8 GetRecent
    var recent = await repo.GetRecentAsync(10);
    Check("GetRecentAsync includes test row", recent.Any(r => r.ScreenshotId == id) && recent.Count <= 10);

    // Duplicate FilePath لازم يُرفض بسبب UNIQUE
    bool dupRejected = false;
    try { await repo.InsertAsync(item); } catch (SqlException e) when (e.Number is 2601 or 2627) { dupRejected = true; }
    Check("Duplicate FilePath rejected (UNIQUE)", dupRejected);

    // 9 Delete (سجل الاختبار فقط)
    await repo.DeleteAsync(id);
    Check("DeleteAsync", await repo.GetByIdAsync(id) is null);

    Check("No other rows touched (count back to start)", await Scalar("SELECT COUNT(*) FROM dbo.Screenshots") == before,
        $"before={before}");
}
catch (Exception e) { Check("Unexpected exception", false, e.Message); }
finally { await CleanTestRows(); }

foreach (var (n, ok, d) in results) Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {n} {d}");
Console.WriteLine(results.All(r => r.Ok) ? "\nكل الاختبارات نجحت" : "\nفيه اختبارات فشلت");
return results.All(r => r.Ok) ? 0 : 1;
