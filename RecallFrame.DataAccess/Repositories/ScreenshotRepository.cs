using Microsoft.Data.SqlClient;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

// الباب الوحيد لجدول Screenshots. كل SQL الخاص بالصور هنا فقط، والفورمات تنادي IScreenshotRepository.
public class ScreenshotRepository : IScreenshotRepository
{
    private const string SelectColumns =
        "ScreenshotId, SourceId, FilePath, FileName, Title, OcrText, AiDescription, OcrStatus, " +
        "IsFavorite, CapturedAt, AddedAt, FileSize, Width, Height";

    public async Task<int> InsertAsync(ScreenshotItem s)
    {
        const string sql = @"
INSERT INTO dbo.Screenshots (SourceId, FilePath, FileName, Title, OcrStatus, CapturedAt, FileSize, Width, Height)
OUTPUT INSERTED.ScreenshotId
VALUES (@SourceId, @FilePath, @FileName, @Title, @OcrStatus, @CapturedAt, @FileSize, @Width, @Height);";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@SourceId", s.SourceId);
        cmd.Parameters.AddWithValue("@FilePath", s.FilePath);
        cmd.Parameters.AddWithValue("@FileName", s.FileName);
        cmd.Parameters.AddWithValue("@Title", s.Title);
        cmd.Parameters.AddWithValue("@OcrStatus", s.OcrStatus.ToString());
        cmd.Parameters.AddWithValue("@CapturedAt", s.CapturedAt);
        cmd.Parameters.AddWithValue("@FileSize", s.FileSize);
        cmd.Parameters.AddWithValue("@Width", s.Width);
        cmd.Parameters.AddWithValue("@Height", s.Height);
        await conn.OpenAsync();
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<ScreenshotItem?> GetByIdAsync(int screenshotId)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(
            $"SELECT {SelectColumns} FROM dbo.Screenshots WHERE ScreenshotId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", screenshotId);
        await conn.OpenAsync();
        await using var r = await cmd.ExecuteReaderAsync();
        return await r.ReadAsync() ? Map(r) : null;
    }

    public async Task<IReadOnlyList<ScreenshotItem>> GetRecentAsync(int count)
    {
        var list = new List<ScreenshotItem>();
        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(
            $"SELECT TOP (@Count) {SelectColumns} FROM dbo.Screenshots ORDER BY AddedAt DESC, ScreenshotId DESC", conn);
        cmd.Parameters.AddWithValue("@Count", count);
        await conn.OpenAsync();
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync()) list.Add(Map(r));
        return list;
    }

    public Task UpdateTitleAsync(int id, string title) =>
        ExecAsync("UPDATE dbo.Screenshots SET Title = @V WHERE ScreenshotId = @Id", id, title);

    public Task UpdateOcrTextAsync(int id, string ocrText, OcrStatus status) =>
        ExecAsync("UPDATE dbo.Screenshots SET OcrText = @V, OcrStatus = @S WHERE ScreenshotId = @Id",
                  id, ocrText, status.ToString());

    public Task SetOcrStatusAsync(int id, OcrStatus status) =>
        ExecAsync("UPDATE dbo.Screenshots SET OcrStatus = @V WHERE ScreenshotId = @Id", id, status.ToString());

    public Task UpdateAiDescriptionAsync(int id, string description) =>
        ExecAsync("UPDATE dbo.Screenshots SET AiDescription = @V WHERE ScreenshotId = @Id", id, description);

    public Task SetFavoriteAsync(int id, bool isFavorite) =>
        ExecAsync("UPDATE dbo.Screenshots SET IsFavorite = @V WHERE ScreenshotId = @Id", id, isFavorite);

    public Task DeleteAsync(int id) =>
        ExecAsync("DELETE FROM dbo.Screenshots WHERE ScreenshotId = @Id", id, null);

    // ينفّذ أمرًا بسيطًا: @Id دائمًا، و@V و@S اختياريان.
    private static async Task ExecAsync(string sql, int id, object? value, object? status = null)
    {
        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        if (sql.Contains("@V")) cmd.Parameters.AddWithValue("@V", value ?? DBNull.Value);
        if (sql.Contains("@S")) cmd.Parameters.AddWithValue("@S", status ?? DBNull.Value);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    private static ScreenshotItem Map(SqlDataReader r) => new()
    {
        ScreenshotId = r.GetInt32(0),
        SourceId = r.GetInt32(1),
        FilePath = r.GetString(2),
        FileName = r.GetString(3),
        Title = r.GetString(4),
        OcrText = r.IsDBNull(5) ? null : r.GetString(5),
        AiDescription = r.IsDBNull(6) ? null : r.GetString(6),
        OcrStatus = Enum.Parse<OcrStatus>(r.GetString(7)),
        IsFavorite = r.GetBoolean(8),
        CapturedAt = r.GetDateTime(9),
        AddedAt = r.GetDateTime(10),
        FileSize = r.GetInt64(11),
        Width = r.GetInt32(12),
        Height = r.GetInt32(13)
    };
}
