using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;

namespace RecallFrame.DataAccess.Repositories;

public class ScreenshotRepository : IScreenshotRepository
{
    private readonly string _connectionString;

    public ScreenshotRepository(string? connectionString = null)
    {
        _connectionString = connectionString
            ?? ConfigurationManager.ConnectionStrings["RecallFrameDatabase"]?.ConnectionString
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=RecallFrameDb;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public async Task<int> InsertAsync(ScreenshotItem screenshot)
    {
        const string sql = @"
            INSERT INTO dbo.Screenshots 
            (SourceId, FilePath, FileName, Title, OcrText, AiDescription, OcrStatus, IsFavorite, CapturedAt, AddedAt, FileSize, Width, Height)
            VALUES 
            (@SourceId, @FilePath, @FileName, @Title, @OcrText, @AiDescription, @OcrStatus, @IsFavorite, @CapturedAt, SYSDATETIME(), @FileSize, @Width, @Height);
            SELECT SCOPE_IDENTITY();";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@SourceId", screenshot.SourceId);
        command.Parameters.AddWithValue("@FilePath", screenshot.FilePath);
        command.Parameters.AddWithValue("@FileName", screenshot.FileName);
        command.Parameters.AddWithValue("@Title", screenshot.Title);
        command.Parameters.AddWithValue("@OcrText", (object?)screenshot.OcrText ?? DBNull.Value);
        command.Parameters.AddWithValue("@AiDescription", (object?)screenshot.AiDescription ?? DBNull.Value);
        command.Parameters.AddWithValue("@OcrStatus", screenshot.OcrStatus.ToString());
        command.Parameters.AddWithValue("@IsFavorite", screenshot.IsFavorite);
        command.Parameters.AddWithValue("@CapturedAt", screenshot.CapturedAt);
        command.Parameters.AddWithValue("@FileSize", screenshot.FileSize);
        command.Parameters.AddWithValue("@Width", screenshot.Width);
        command.Parameters.AddWithValue("@Height", screenshot.Height);

        var result = await command.ExecuteScalarAsync();
        var id = Convert.ToInt32(result);
        screenshot.ScreenshotId = id;
        return id;
    }

    public async Task<ScreenshotItem?> GetByIdAsync(int screenshotId)
    {
        const string sql = @"
            SELECT 
                ScreenshotId, SourceId, FilePath, FileName, Title, 
                OcrText, AiDescription, OcrStatus, IsFavorite, 
                CapturedAt, AddedAt, FileSize, Width, Height
            FROM dbo.Screenshots
            WHERE ScreenshotId = @ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapScreenshot(reader);
        }

        return null;
    }

    public async Task<IReadOnlyList<ScreenshotItem>> GetRecentAsync(int count)
    {
        const string sql = @"
            SELECT TOP (@Count)
                ScreenshotId, SourceId, FilePath, FileName, Title, 
                OcrText, AiDescription, OcrStatus, IsFavorite, 
                CapturedAt, AddedAt, FileSize, Width, Height
            FROM dbo.Screenshots
            ORDER BY AddedAt DESC, ScreenshotId DESC;";

        var list = new List<ScreenshotItem>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Count", count <= 0 ? 50 : count);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(MapScreenshot(reader));
        }

        return list;
    }

    public async Task UpdateTitleAsync(int screenshotId, string title)
    {
        const string sql = "UPDATE dbo.Screenshots SET Title = @Title WHERE ScreenshotId = @ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Title", title);
        command.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateOcrTextAsync(int screenshotId, string ocrText, OcrStatus status)
    {
        const string sql = @"
            UPDATE dbo.Screenshots 
            SET OcrText = @OcrText, OcrStatus = @Status 
            WHERE ScreenshotId = @ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@OcrText", (object?)ocrText ?? DBNull.Value);
        command.Parameters.AddWithValue("@Status", status.ToString());
        command.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task SetOcrStatusAsync(int screenshotId, OcrStatus status)
    {
        const string sql = "UPDATE dbo.Screenshots SET OcrStatus = @Status WHERE ScreenshotId = @ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Status", status.ToString());
        command.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAiDescriptionAsync(int screenshotId, string description)
    {
        const string sql = "UPDATE dbo.Screenshots SET AiDescription = @AiDescription WHERE ScreenshotId = @ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@AiDescription", (object?)description ?? DBNull.Value);
        command.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task SetFavoriteAsync(int screenshotId, bool isFavorite)
    {
        const string sql = "UPDATE dbo.Screenshots SET IsFavorite = @IsFavorite WHERE ScreenshotId = @ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IsFavorite", isFavorite);
        command.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(int screenshotId)
    {
        const string sql = "DELETE FROM dbo.Screenshots WHERE ScreenshotId = @ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ScreenshotId", screenshotId);

        await command.ExecuteNonQueryAsync();
    }

    private static ScreenshotItem MapScreenshot(SqlDataReader reader)
    {
        var statusStr = reader.GetString(7);
        if (!Enum.TryParse<OcrStatus>(statusStr, out var status))
        {
            status = OcrStatus.Pending;
        }

        return new ScreenshotItem
        {
            ScreenshotId = reader.GetInt32(0),
            SourceId = reader.GetInt32(1),
            FilePath = reader.GetString(2),
            FileName = reader.GetString(3),
            Title = reader.GetString(4),
            OcrText = reader.IsDBNull(5) ? null : reader.GetString(5),
            AiDescription = reader.IsDBNull(6) ? null : reader.GetString(6),
            OcrStatus = status,
            IsFavorite = reader.GetBoolean(8),
            CapturedAt = reader.GetDateTime(9),
            AddedAt = reader.GetDateTime(10),
            FileSize = reader.GetInt64(11),
            Width = reader.GetInt32(12),
            Height = reader.GetInt32(13)
        };
    }
}

