using System.Data;
using Microsoft.Data.SqlClient;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

/// <summary>
/// Read-only projection for the Processing Status page. Does not change the
/// existing IProcessingJobRepository or the leader's ProcessingJobRepository.
/// </summary>
public sealed class ProcessingStatusReadRepository
{
    public async Task<ProcessingStatusSnapshot> GetSnapshotAsync(
        int pageSize = 200, CancellationToken cancellationToken = default)
    {
        if (pageSize is < 1 or > 500)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        const string sql = @"
SELECT
    COUNT(CASE WHEN Status = N'Pending' THEN 1 END) AS PendingCount,
    COUNT(CASE WHEN Status = N'Processing' THEN 1 END) AS ProcessingCount,
    COUNT(CASE WHEN Status = N'Completed' THEN 1 END) AS CompletedCount,
    COUNT(CASE WHEN Status = N'Failed' THEN 1 END) AS FailedCount
FROM dbo.ProcessingJobs;

SELECT TOP (@PageSize)
    j.JobId, j.ScreenshotId, s.FileName, s.FilePath, j.Status,
    j.CreatedAt, j.AttemptCount, j.ErrorMessage
FROM dbo.ProcessingJobs AS j
INNER JOIN dbo.Screenshots AS s ON s.ScreenshotId = j.ScreenshotId
ORDER BY j.CreatedAt DESC, j.JobId DESC;";

        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("Could not read processing counts.");

        int pending = reader.GetInt32(0);
        int processing = reader.GetInt32(1);
        int completed = reader.GetInt32(2);
        int failed = reader.GetInt32(3);

        var items = new List<ProcessingStatusItem>();
        if (await reader.NextResultAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add(new ProcessingStatusItem(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetDateTime(5),
                    reader.GetInt32(6),
                    reader.IsDBNull(7) ? null : reader.GetString(7)));
            }
        }

        return new ProcessingStatusSnapshot(
            pending, processing, completed, failed, items);
    }
}

/// <summary>Actual SQL counts are job counts, not unique screenshot counts.</summary>
public sealed record ProcessingStatusSnapshot(
    int PendingCount,
    int ProcessingCount,
    int CompletedCount,
    int FailedCount,
    IReadOnlyList<ProcessingStatusItem> Items);

public sealed record ProcessingStatusItem(
    int JobId,
    int ScreenshotId,
    string FileName,
    string FilePath,
    string Status,
    DateTime CreatedAt,
    int AttemptCount,
    string? ErrorMessage);
