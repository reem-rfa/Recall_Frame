using Microsoft.Data.SqlClient;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

// مسؤول عن كل عمليات الوسوم في قاعدة البيانات
public class TagRepository : ITagRepository
{
    // 1) جلب جميع الوسوم
    public async Task<IReadOnlyList<Tag>> GetAllAsync()
    {
        var tags = new List<Tag>();
        string sql = "SELECT TagId, Name FROM dbo.Tags ORDER BY Name";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tags.Add(new Tag
            {
                TagId = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return tags;
    }

    // 2) جلب وسوم صورة معيّنة
    public async Task<IReadOnlyList<Tag>> GetByScreenshotIdAsync(int screenshotId)
    {
        var tags = new List<Tag>();
        string sql = @"
            SELECT t.TagId, t.Name
            FROM dbo.Tags t
            INNER JOIN dbo.ScreenshotTags st ON st.TagId = t.TagId
            WHERE st.ScreenshotId = @ScreenshotId
            ORDER BY t.Name";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ScreenshotId", screenshotId);
        await conn.OpenAsync();

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tags.Add(new Tag
            {
                TagId = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return tags;
    }

    // 3) إنشاء وسم جديد وإرجاع رقمه
    public async Task<int> InsertAsync(string name)
    {
        // التحقق من الاسم
        name = (name ?? "").Trim();
        if (name == "")
            throw new ArgumentException("اسم الوسم لا يمكن أن يكون فارغًا.");
        if (name.Length > 50)
            throw new ArgumentException("اسم الوسم يجب ألا يزيد عن 50 حرفًا.");

        await using var conn = SqlConnectionFactory.CreateConnection();
        await conn.OpenAsync();

        // إذا الوسم موجود نرجّع رقمه بدون تكرار
        string checkSql = "SELECT TagId FROM dbo.Tags WHERE Name = @Name";
        await using (var checkCmd = new SqlCommand(checkSql, conn))
        {
            checkCmd.Parameters.AddWithValue("@Name", name);
            var existingId = await checkCmd.ExecuteScalarAsync();
            if (existingId != null)
                return (int)existingId;
        }

        // إضافة الوسم الجديد وإرجاع رقمه
        string insertSql = "INSERT INTO dbo.Tags (Name) OUTPUT INSERTED.TagId VALUES (@Name)";
        await using var insertCmd = new SqlCommand(insertSql, conn);
        insertCmd.Parameters.AddWithValue("@Name", name);

        var newId = await insertCmd.ExecuteScalarAsync();
        return (int)newId!;
    }

    // 4) ربط وسم بصورة بدون تكرار
    public async Task AddToScreenshotAsync(int screenshotId, int tagId)
    {
        string sql = @"
            IF NOT EXISTS (SELECT 1 FROM dbo.ScreenshotTags
                           WHERE ScreenshotId = @ScreenshotId AND TagId = @TagId)
            INSERT INTO dbo.ScreenshotTags (ScreenshotId, TagId)
            VALUES (@ScreenshotId, @TagId)";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ScreenshotId", screenshotId);
        cmd.Parameters.AddWithValue("@TagId", tagId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    // 5) إزالة وسم من صورة والوسم يبقى في المكتبة
    public async Task RemoveFromScreenshotAsync(int screenshotId, int tagId)
    {
        string sql = "DELETE FROM dbo.ScreenshotTags WHERE ScreenshotId = @ScreenshotId AND TagId = @TagId";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ScreenshotId", screenshotId);
        cmd.Parameters.AddWithValue("@TagId", tagId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    // 6) حذف الوسم نهائيًا: الحذفين في عملية وحدة (Transaction)
    public async Task DeleteAsync(int tagId)
    {
        string sql = @"
            BEGIN TRANSACTION;
            DELETE FROM dbo.ScreenshotTags WHERE TagId = @TagId;
            DELETE FROM dbo.Tags WHERE TagId = @TagId;
            COMMIT TRANSACTION;";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TagId", tagId);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}