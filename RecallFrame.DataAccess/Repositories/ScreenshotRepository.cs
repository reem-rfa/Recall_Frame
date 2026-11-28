using System.Data;
using Microsoft.Data.SqlClient;
using RecallFrame.DataAccess.Database;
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
            ?? SqlConnectionFactory.ConnectionString;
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

    // The current source ID identifies the active folder configuration, not
    // the only historical source record allowed in the gallery. Relinking a
    // folder may create a new SourceId for the same physical path.
    // Match each screenshot's actual FilePath against that active folder.
    public async Task<IReadOnlyList<ScreenshotItem>> GetRecentBySourceAsync(int count, int sourceId)
    {
        if (sourceId <= 0) return Array.Empty<ScreenshotItem>();

        const string sql = @"SELECT
                s.ScreenshotId, s.SourceId, s.FilePath, s.FileName, s.Title,
                s.OcrText, s.AiDescription, s.OcrStatus, s.IsFavorite,
                s.CapturedAt, s.AddedAt, s.FileSize, s.Width, s.Height
            FROM dbo.Screenshots s

            INNER JOIN dbo.ScreenshotSources activeSource
                ON activeSource.SourceId = @SourceId
            CROSS APPLY (
                SELECT CASE
                    WHEN RIGHT(RTRIM(activeSource.FolderPath), 1) = N'\'
                        THEN RTRIM(activeSource.FolderPath)
                    ELSE RTRIM(activeSource.FolderPath) + N'\'
                END AS FolderPrefix
            ) activeFolder
            WHERE 1 = 1
            AND LEFT(s.FilePath, LEN(activeFolder.FolderPrefix)) = activeFolder.FolderPrefix
            AND (
                activeSource.IncludeSubfolders = 1
                OR CHARINDEX(N'\', SUBSTRING(s.FilePath,
                    LEN(activeFolder.FolderPrefix) + 1, 4000)) = 0
            )
            ORDER BY s.AddedAt DESC, s.ScreenshotId DESC;";

        var list = new List<ScreenshotItem>();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@SourceId", SqlDbType.Int).Value = sourceId;
        await using var reader = await command.ExecuteReaderAsync();
        // File existence belongs to the local filesystem, not SQL Server.
        // Filter before Take so a deleted recent screenshot cannot displace
        // a valid older screenshot from Home or the AI screenshot picker.
        int limit = count <= 0 ? 50 : count;
        while (await reader.ReadAsync())
        {
            var screenshot = MapScreenshot(reader);
            if (!File.Exists(screenshot.FilePath))
                continue;

            list.Add(screenshot);
            if (list.Count >= limit)
                break;
        }
        return list;
    }

    public async Task<IReadOnlyList<ScreenshotItem>> GetLibraryImagesAsync(int? sourceId, bool favoritesOnly = false)
    {
        if (sourceId == 0)
            return Array.Empty<ScreenshotItem>();

        const string sql = @"
SELECT s.ScreenshotId, s.SourceId, s.FilePath, s.FileName, s.Title,
       NULL AS OcrText, NULL AS AiDescription, s.OcrStatus, s.IsFavorite,
       s.CapturedAt, s.AddedAt, s.FileSize, s.Width, s.Height
FROM dbo.Screenshots AS s
LEFT JOIN dbo.ScreenshotSources AS src ON src.SourceId = @SourceId
CROSS APPLY (
    SELECT CASE WHEN RIGHT(RTRIM(src.FolderPath), 1) = N'\'
           THEN RTRIM(src.FolderPath) ELSE RTRIM(src.FolderPath) + N'\' END AS Prefix
) AS folder
WHERE (@FavoritesOnly = 0 OR s.IsFavorite = 1)
  AND (@SourceId IS NULL OR
       (LEFT(s.FilePath, LEN(folder.Prefix)) = folder.Prefix
        AND (src.IncludeSubfolders = 1 OR
             CHARINDEX(N'\', SUBSTRING(s.FilePath, LEN(folder.Prefix) + 1, 4000)) = 0)))
ORDER BY s.AddedAt DESC, s.ScreenshotId DESC;";

        var items = new List<ScreenshotItem>();
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@SourceId", SqlDbType.Int).Value = (object?)sourceId ?? DBNull.Value;
        command.Parameters.Add("@FavoritesOnly", SqlDbType.Bit).Value = favoritesOnly;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            ScreenshotItem item = MapScreenshot(reader);
            if (File.Exists(item.FilePath))
                items.Add(item);
        }
        return items;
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

    public async Task<(int Id, string Path)?> GetNextForAutoDescriptionAsync(
        int sourceId, string folderPath, bool includeSubfolders, int afterId, CancellationToken cancellationToken)
    {
        const string sql = @"
SELECT TOP (1) s.ScreenshotId, s.FilePath
FROM dbo.Screenshots s
INNER JOIN dbo.ScreenshotSources src ON src.SourceId = s.SourceId
WHERE s.SourceId = @SourceId AND src.FolderPath = @FolderPath
  AND src.IncludeSubfolders = @IncludeSubfolders
  AND src.SourceId = (SELECT MAX(SourceId) FROM dbo.ScreenshotSources WHERE MonitorEnabled = 1)
  AND s.ScreenshotId > @AfterId
  AND NULLIF(LTRIM(RTRIM(s.AiDescription)), N'') IS NULL
  AND LOWER(RIGHT(s.FilePath, CHARINDEX(N'.', REVERSE(s.FilePath) + N'.'))) IN
      (N'.png', N'.jpg', N'.jpeg', N'.webp', N'.gif')
ORDER BY s.ScreenshotId;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@SourceId", SqlDbType.Int).Value = sourceId;
        command.Parameters.Add("@FolderPath", SqlDbType.NVarChar, 450).Value = folderPath;
        command.Parameters.Add("@IncludeSubfolders", SqlDbType.Bit).Value = includeSubfolders;
        command.Parameters.Add("@AfterId", SqlDbType.Int).Value = afterId;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? (reader.GetInt32(0), reader.GetString(1)) : null;
    }

    public async Task SaveAutoDescriptionIfEmptyAsync(int screenshotId, string description, CancellationToken cancellationToken)
    {
        const string sql = @"
UPDATE dbo.Screenshots SET AiDescription = @Description
WHERE ScreenshotId = @Id AND NULLIF(LTRIM(RTRIM(AiDescription)), N'') IS NULL;";
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = screenshotId;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = description;
        await connection.OpenAsync(cancellationToken);
        await command.ExecuteNonQueryAsync(cancellationToken);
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

    /// <summary>Retrieve only file identifiers and paths for one monitored source.</summary>
    public async Task<IReadOnlyList<(int ScreenshotId, string FilePath)>> GetFilePathsBySourceAsync(int sourceId)
    {
        const string sql = @"SELECT ScreenshotId, FilePath FROM dbo.Screenshots WHERE SourceId = @SourceId;";
        var results = new List<(int ScreenshotId, string FilePath)>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@SourceId", SqlDbType.Int).Value = sourceId;
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            results.Add((reader.GetInt32(0), reader.GetString(1)));
        return results;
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

