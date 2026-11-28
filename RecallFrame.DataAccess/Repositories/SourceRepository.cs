using System.Data;
using Microsoft.Data.SqlClient;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

/// <summary>
/// Stores screenshot folder configurations in dbo.ScreenshotSources.
/// GetCurrentAsync returns only an active source; inactive historical rows
/// remain for screenshot foreign-key references.
/// Does not start/stop FileSystemWatcher; that belongs to the monitoring service.
/// </summary>
public sealed class SourceRepository : ISourceRepository
{
    public async Task<ScreenshotSource?> GetCurrentAsync()
    {
        const string sql = @"
SELECT TOP (1) SourceId, FolderPath, MonitorEnabled, IncludeSubfolders
FROM dbo.ScreenshotSources
WHERE MonitorEnabled = 1
ORDER BY SourceId DESC;";

        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new ScreenshotSource
        {
            SourceId = reader.GetInt32(0),
            FolderPath = reader.GetString(1),
            MonitorEnabled = reader.GetBoolean(2),
            IncludeSubfolders = reader.GetBoolean(3)
        };
    }

    public async Task<int> SaveAsync(ScreenshotSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (string.IsNullOrWhiteSpace(source.FolderPath))
            throw new ArgumentException("A screenshot folder is required.", nameof(source));
        if (source.FolderPath.Length > 450)
            throw new ArgumentException("The screenshot folder path exceeds 450 characters.", nameof(source));

        await using var connection = SqlConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = (SqlTransaction)
            await connection.BeginTransactionAsync(IsolationLevel.Serializable);

        int sourceId = 0;
        // Preserve past images' SourceId when the monitored folder changes.
        // Reuse a row only when the folder path is unchanged.
        if (source.SourceId > 0)
        {
            const string byIdSql = @"
SELECT FolderPath FROM dbo.ScreenshotSources WITH (UPDLOCK, HOLDLOCK)
WHERE SourceId = @SourceId;";
            await using var byId = new SqlCommand(byIdSql, connection, transaction);
            byId.Parameters.Add("@SourceId", SqlDbType.Int).Value = source.SourceId;
            string? existingPath = (string?)await byId.ExecuteScalarAsync();
            if (existingPath is null)
                throw new InvalidOperationException($"Screenshot source {source.SourceId} does not exist.");
            if (string.Equals(existingPath, source.FolderPath, StringComparison.OrdinalIgnoreCase))
                sourceId = source.SourceId;
        }
        else
        {
            const string latestSql = @"
SELECT TOP (1) SourceId, FolderPath
FROM dbo.ScreenshotSources WITH (UPDLOCK, HOLDLOCK)
ORDER BY SourceId DESC;";
            await using var latest = new SqlCommand(latestSql, connection, transaction);
            await using var reader = await latest.ExecuteReaderAsync();
            if (await reader.ReadAsync() &&
                string.Equals(reader.GetString(1), source.FolderPath, StringComparison.OrdinalIgnoreCase))
                sourceId = reader.GetInt32(0);
            await reader.CloseAsync();
        }

        if (sourceId == 0)
        {
            const string insertSql = @"
INSERT dbo.ScreenshotSources (FolderPath, MonitorEnabled, IncludeSubfolders)
OUTPUT INSERTED.SourceId
VALUES (@FolderPath, @MonitorEnabled, @IncludeSubfolders);";
            await using var insert = new SqlCommand(insertSql, connection, transaction);
            AddFields(insert, source);
            sourceId = (int)(await insert.ExecuteScalarAsync()
                ?? throw new InvalidOperationException("Inserting the screenshot source returned no ID."));
        }
        else
        {
            const string updateSql = @"
UPDATE dbo.ScreenshotSources
SET FolderPath = @FolderPath,
    MonitorEnabled = @MonitorEnabled,
    IncludeSubfolders = @IncludeSubfolders
WHERE SourceId = @SourceId;";
            await using var update = new SqlCommand(updateSql, connection, transaction);
            AddFields(update, source);
            update.Parameters.Add("@SourceId", SqlDbType.Int).Value = sourceId;
            int affected = await update.ExecuteNonQueryAsync();
            if (affected != 1)
                throw new InvalidOperationException($"Screenshot source {sourceId} does not exist.");
        }

        // Only one folder is monitored at a time; historical sources stay intact.
        const string disableOtherSql = @"
UPDATE dbo.ScreenshotSources SET MonitorEnabled = 0
WHERE SourceId <> @SourceId AND MonitorEnabled = 1;";
        await using (var disableOthers = new SqlCommand(disableOtherSql, connection, transaction))
        {
            disableOthers.Parameters.Add("@SourceId", SqlDbType.Int).Value = sourceId;
            await disableOthers.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
        source.SourceId = sourceId;
        return sourceId;
    }

    public async Task DeleteAsync(int sourceId)
    {
        // SQL intentionally prevents removing a source that still has screenshots.
        // To stop monitoring while preserving old images, save MonitorEnabled=false.
        const string sql = "DELETE FROM dbo.ScreenshotSources WHERE SourceId = @SourceId;";
        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@SourceId", SqlDbType.Int).Value = sourceId;
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    private static void AddFields(SqlCommand command, ScreenshotSource source)
    {
        command.Parameters.Add("@FolderPath", SqlDbType.NVarChar, 450).Value = source.FolderPath;
        command.Parameters.Add("@MonitorEnabled", SqlDbType.Bit).Value = source.MonitorEnabled;
        command.Parameters.Add("@IncludeSubfolders", SqlDbType.Bit).Value = source.IncludeSubfolders;
    }
}
