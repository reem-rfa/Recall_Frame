using Microsoft.Data.SqlClient;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

// مسؤول عن كل عمليات المجموعات في قاعدة البيانات
public class CollectionRepository : ICollectionRepository
{
    // 1) إنشاء مجموعة جديدة وإرجاع رقمها
    public async Task<int> InsertAsync(string name)
    {
        name = ValidateName(name);

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();

        // منع تكرار اسم المجموعة
        if (await NameExistsAsync(conn, name, excludeId: 0))
            throw new InvalidOperationException("A collection with this name already exists.");

        string sql = "INSERT INTO dbo.Collections (Name) OUTPUT INSERTED.CollectionId VALUES (@Name)";
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Name", name);

        var newId = await cmd.ExecuteScalarAsync();
        return (int)newId!;
    }

    // 2) جلب جميع المجموعات مرتبة أبجديًا
    public async Task<IReadOnlyList<Collection>> GetAllAsync()
    {
        var list = new List<Collection>();
        string sql = "SELECT CollectionId, Name FROM dbo.Collections ORDER BY Name";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new Collection
            {
                CollectionId = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return list;
    }

    // 3) جلب مجموعة محددة (ترجع null إذا ما لقتها)
    public async Task<Collection?> GetByIdAsync(int collectionId)
    {
        string sql = "SELECT CollectionId, Name FROM dbo.Collections WHERE CollectionId = @Id";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", collectionId);
        await conn.OpenAsync();

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;

        return new Collection
        {
            CollectionId = reader.GetInt32(0),
            Name = reader.GetString(1)
        };
    }

    // 4) تعديل اسم مجموعة
    public async Task UpdateNameAsync(int collectionId, string newName)
    {
        newName = ValidateName(newName);

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();

        // منع التكرار مع مجموعة ثانية
        if (await NameExistsAsync(conn, newName, excludeId: collectionId))
            throw new InvalidOperationException("A collection with this name already exists.");

        string sql = "UPDATE dbo.Collections SET Name = @Name WHERE CollectionId = @Id";
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Name", newName);
        cmd.Parameters.AddWithValue("@Id", collectionId);
        await cmd.ExecuteNonQueryAsync();
    }

    // 5) حذف مجموعة: نحذف الربط ثم المجموعة، والصور نفسها ما تنحذف
    public async Task DeleteAsync(int collectionId)
    {
        string sql = @"
            BEGIN TRANSACTION;
            DELETE FROM dbo.CollectionScreenshots WHERE CollectionId = @Id;
            DELETE FROM dbo.Collections WHERE CollectionId = @Id;
            COMMIT TRANSACTION;";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", collectionId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    // 6) إضافة صورة إلى مجموعة بدون تكرار
    public async Task AddScreenshotAsync(int collectionId, int screenshotId)
    {
        string sql = @"
            IF NOT EXISTS (SELECT 1 FROM dbo.CollectionScreenshots
                           WHERE CollectionId = @CollectionId AND ScreenshotId = @ScreenshotId)
            INSERT INTO dbo.CollectionScreenshots (CollectionId, ScreenshotId)
            VALUES (@CollectionId, @ScreenshotId)";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CollectionId", collectionId);
        cmd.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    // 7) إزالة صورة من مجموعة والصورة تبقى في المكتبة
    public async Task RemoveScreenshotAsync(int collectionId, int screenshotId)
    {
        string sql = "DELETE FROM dbo.CollectionScreenshots WHERE CollectionId = @CollectionId AND ScreenshotId = @ScreenshotId";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CollectionId", collectionId);
        cmd.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    // 8) جلب صور مجموعة معيّنة (الأحدث أولًا)
    public async Task<IReadOnlyList<ScreenshotItem>> GetScreenshotsAsync(int collectionId)
    {
        var list = new List<ScreenshotItem>();
        string sql = @"
            SELECT s.ScreenshotId, s.SourceId, s.FilePath, s.FileName, s.Title, s.OcrText,
                   s.AiDescription, s.OcrStatus, s.IsFavorite, s.CapturedAt, s.AddedAt,
                   s.FileSize, s.Width, s.Height
            FROM dbo.Screenshots s
            INNER JOIN dbo.CollectionScreenshots cs ON cs.ScreenshotId = s.ScreenshotId
            WHERE cs.CollectionId = @CollectionId
            ORDER BY s.AddedAt DESC";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@CollectionId", collectionId);
        await conn.OpenAsync();

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new ScreenshotItem
            {
                ScreenshotId = reader.GetInt32(0),
                SourceId = reader.GetInt32(1),
                FilePath = reader.GetString(2),
                FileName = reader.GetString(3),
                Title = reader.GetString(4),
                OcrText = reader.IsDBNull(5) ? null : reader.GetString(5),
                AiDescription = reader.IsDBNull(6) ? null : reader.GetString(6),
                OcrStatus = Enum.Parse<OcrStatus>(reader.GetString(7)),
                IsFavorite = reader.GetBoolean(8),
                CapturedAt = reader.GetDateTime(9),
                AddedAt = reader.GetDateTime(10),
                FileSize = reader.GetInt64(11),
                Width = reader.GetInt32(12),
                Height = reader.GetInt32(13)
            });
        }

        return list;
    }

    // التحقق من اسم المجموعة: غير فارغ وما يزيد عن 100 حرف
    private static string ValidateName(string name)
    {
        name = (name ?? "").Trim();
        if (name == "")
            throw new ArgumentException("Collection name cannot be empty.");
        if (name.Length > 100)
            throw new ArgumentException("Collection name must be 100 characters or fewer.");
        return name;
    }

    // هل يوجد اسم مجموعة مطابق؟ (excludeId نستثني فيه المجموعة نفسها عند التعديل)
    private static async Task<bool> NameExistsAsync(SqlConnection conn, string name, int excludeId)
    {
        string sql = "SELECT COUNT(*) FROM dbo.Collections WHERE Name = @Name AND CollectionId <> @ExcludeId";
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Name", name);
        cmd.Parameters.AddWithValue("@ExcludeId", excludeId);

        var count = (int)(await cmd.ExecuteScalarAsync())!;
        return count > 0;
    }
}