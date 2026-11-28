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
        int? pageSize = null, CancellationToken cancellationToken = default,
        string? folderPath = null, bool includeSubfolders = true)
    {
        if (pageSize is < 1 or > 500)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        // An optional folder filter applies identically to counts and rows.
        // The delimiter on @FolderPrefix prevents matching sibling folders
        // such as "flags-other" when the selected folder is "flags".
        string? folderPrefix = null;
        if (!string.IsNullOrWhiteSpace(folderPath))
        {
            string normalized = Path.GetFullPath(folderPath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            folderPrefix = normalized + Path.DirectorySeparatorChar;
        }

        // Read eligible records first, then check physical existence in C#.
        // File.Exists cannot be evaluated reliably by SQL Server LocalDB.
        // Use the latest job when there is one, while keeping indexed images
        // that have no processing job.
        const string sql = @"
SELECT j.JobId, s.ScreenshotId, s.FileName, s.FilePath, COALESCE(j.Status, s.OcrStatus),
       s.AddedAt, COALESCE(j.AttemptCount, 0), j.ErrorMessage
FROM dbo.Screenshots AS s
OUTER APPLY (
    SELECT TOP (1) JobId, Status, AttemptCount, ErrorMessage
    FROM dbo.ProcessingJobs AS job
    WHERE job.ScreenshotId = s.ScreenshotId
    ORDER BY job.CreatedAt DESC, job.JobId DESC
) AS j
WHERE (@FolderPrefix IS NULL OR
    (LEFT(s.FilePath, LEN(@FolderPrefix)) = @FolderPrefix
     AND (@IncludeSubfolders = 1 OR
          CHARINDEX(N'\', SUBSTRING(s.FilePath, LEN(@FolderPrefix) + 1, 4000)) = 0)))
ORDER BY s.AddedAt DESC, s.ScreenshotId DESC;";

        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@FolderPrefix", SqlDbType.NVarChar, 1024).Value =
            (object?)folderPrefix ?? DBNull.Value;
        command.Parameters.Add("@IncludeSubfolders", SqlDbType.Bit).Value = includeSubfolders;
        await connection.OpenAsync(cancellationToken);
        var eligible = new List<ProcessingStatusItem>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var item = new ProcessingStatusItem(
                    reader.IsDBNull(0) ? null : reader.GetInt32(0), reader.GetInt32(1),
                    reader.GetString(2), reader.GetString(3), reader.GetString(4),
                    reader.GetDateTime(5), reader.GetInt32(6),
                    reader.IsDBNull(7) ? null : reader.GetString(7));
                // Missing files stay in SQL but are hidden from both scopes.
                if (!string.IsNullOrWhiteSpace(item.FilePath) && File.Exists(item.FilePath))
                    eligible.Add(item);
            }
        }

        int pending = eligible.Count(x => x.Status == "Pending");
        int processing = eligible.Count(x => x.Status == "Processing");
        int completed = eligible.Count(x => x.Status == "Completed");
        int failed = eligible.Count(x => x.Status == "Failed");
        IReadOnlyList<ProcessingStatusItem> items = pageSize.HasValue
            ? eligible.Take(pageSize.Value).ToList() : eligible;

        return new ProcessingStatusSnapshot(
            pending, processing, completed, failed, items);
    }
}

/// <summary>Counts each available screenshot once.</summary>
public sealed record ProcessingStatusSnapshot(
    int PendingCount,
    int ProcessingCount,
    int CompletedCount,
    int FailedCount,
    IReadOnlyList<ProcessingStatusItem> Items);

public sealed record ProcessingStatusItem(
    int? JobId,
    int ScreenshotId,
    string FileName,
    string FilePath,
    string Status,
    DateTime AddedAt,
    int AttemptCount,
    string? ErrorMessage);
