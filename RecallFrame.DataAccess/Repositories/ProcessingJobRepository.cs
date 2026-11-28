using System.Data;
using Microsoft.Data.SqlClient;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;
using RecallFrame.Core.Models;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

/// <summary>
/// Persists processing jobs. The filtered unique SQL index prevents
/// more than one Pending/Processing job for a given screenshot.
/// </summary>
public sealed class ProcessingJobRepository : IProcessingJobRepository
{
    private const string Columns =
        "JobId, ScreenshotId, Status, CreatedAt, StartedAt, CompletedAt, AttemptCount, ErrorMessage";

    public async Task<int> InsertAsync(ProcessingJob job)
    {
        ArgumentNullException.ThrowIfNull(job);
        const string sql = @"
INSERT dbo.ProcessingJobs
    (ScreenshotId, Status, CreatedAt, StartedAt, CompletedAt, AttemptCount, ErrorMessage)
OUTPUT INSERTED.JobId
VALUES
    (@ScreenshotId, @Status, @CreatedAt, @StartedAt, @CompletedAt, @AttemptCount, @ErrorMessage);";

        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@ScreenshotId", SqlDbType.Int).Value = job.ScreenshotId;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = job.Status.ToString();
        command.Parameters.Add("@CreatedAt", SqlDbType.DateTime2).Value =
            job.CreatedAt == default ? DateTime.Now : job.CreatedAt;
        command.Parameters.Add("@StartedAt", SqlDbType.DateTime2).Value = (object?)job.StartedAt ?? DBNull.Value;
        command.Parameters.Add("@CompletedAt", SqlDbType.DateTime2).Value = (object?)job.CompletedAt ?? DBNull.Value;
        command.Parameters.Add("@AttemptCount", SqlDbType.Int).Value = job.AttemptCount;
        command.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar, -1).Value =
            (object?)job.ErrorMessage ?? DBNull.Value;
        await connection.OpenAsync();
        return (int)(await command.ExecuteScalarAsync()
            ?? throw new InvalidOperationException("Inserting the processing job returned no ID."));
    }

    public Task<ProcessingJob?> GetByIdAsync(int jobId) =>
        GetOneAsync("WHERE JobId = @Id", jobId);

    public Task<IReadOnlyList<ProcessingJob>> GetByScreenshotIdAsync(int screenshotId) =>
        GetManyAsync("WHERE ScreenshotId = @Id ORDER BY CreatedAt DESC, JobId DESC", screenshotId);

    public Task<IReadOnlyList<ProcessingJob>> GetPendingAsync() =>
        GetManyAsync("WHERE Status = N'Pending' ORDER BY CreatedAt, JobId", null);

    public Task MarkProcessingAsync(int jobId, DateTime startedAt) =>
        SetStateAsync(@"
UPDATE dbo.ProcessingJobs
SET Status = N'Processing', StartedAt = @Time, CompletedAt = NULL,
    ErrorMessage = NULL, AttemptCount = AttemptCount + 1
WHERE JobId = @Id AND Status = N'Pending';", jobId, startedAt);

    public Task MarkCompletedAsync(int jobId, DateTime completedAt) =>
        SetStateAsync(@"
UPDATE dbo.ProcessingJobs
SET Status = N'Completed', CompletedAt = @Time, ErrorMessage = NULL
WHERE JobId = @Id AND Status = N'Processing';", jobId, completedAt);

    public Task MarkFailedAsync(int jobId, DateTime completedAt, string errorMessage) =>
        SetStateAsync(@"
UPDATE dbo.ProcessingJobs
SET Status = N'Failed', CompletedAt = @Time, ErrorMessage = @Error
WHERE JobId = @Id AND Status IN (N'Pending', N'Processing');",
            jobId, completedAt, errorMessage);

    public async Task ResetForRetryAsync(int jobId)
    {
        const string resetJob = @"
UPDATE dbo.ProcessingJobs
SET Status = N'Pending', StartedAt = NULL, CompletedAt = NULL, ErrorMessage = NULL
OUTPUT INSERTED.ScreenshotId
WHERE JobId = @Id AND Status = N'Failed';";
        const string resetScreenshot = @"
UPDATE dbo.Screenshots
SET OcrStatus = N'Pending'
WHERE ScreenshotId = @Id AND OcrStatus <> N'Completed';";

        await using var connection = SqlConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        await using var jobCommand = new SqlCommand(resetJob, connection, transaction);
        jobCommand.Parameters.Add("@Id", SqlDbType.Int).Value = jobId;
        if (await jobCommand.ExecuteScalarAsync() is not int screenshotId)
            throw new InvalidOperationException($"Job {jobId} was not found in the required state.");

        await using var screenshotCommand = new SqlCommand(resetScreenshot, connection, transaction);
        screenshotCommand.Parameters.Add("@Id", SqlDbType.Int).Value = screenshotId;
        await screenshotCommand.ExecuteNonQueryAsync();
        await transaction.CommitAsync();
    }

    private static async Task<ProcessingJob?> GetOneAsync(string clause, int id)
    {
        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand($"SELECT {Columns} FROM dbo.ProcessingJobs {clause};", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    private static async Task<IReadOnlyList<ProcessingJob>> GetManyAsync(string clause, int? id)
    {
        var result = new List<ProcessingJob>();
        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand($"SELECT {Columns} FROM dbo.ProcessingJobs {clause};", connection);
        if (id.HasValue) command.Parameters.Add("@Id", SqlDbType.Int).Value = id.Value;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(Map(reader));
        return result;
    }

    private static async Task SetStateAsync(string sql, int jobId, DateTime? at, string? error = null)
    {
        await using var connection = SqlConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = jobId;
        if (sql.Contains("@Time", StringComparison.Ordinal))
            command.Parameters.Add("@Time", SqlDbType.DateTime2).Value = at ?? DateTime.Now;
        if (sql.Contains("@Error", StringComparison.Ordinal))
            command.Parameters.Add("@Error", SqlDbType.NVarChar, -1).Value =
                (object?)error ?? "Unknown processing error.";
        await connection.OpenAsync();
        int changed = await command.ExecuteNonQueryAsync();
        if (changed != 1)
            throw new InvalidOperationException($"Job {jobId} was not found in the required state.");
    }

    private static ProcessingJob Map(SqlDataReader reader) => new()
    {
        JobId = reader.GetInt32(0),
        ScreenshotId = reader.GetInt32(1),
        Status = Enum.Parse<OcrStatus>(reader.GetString(2)),
        CreatedAt = reader.GetDateTime(3),
        StartedAt = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
        CompletedAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
        AttemptCount = reader.GetInt32(6),
        ErrorMessage = reader.IsDBNull(7) ? null : reader.GetString(7)
    };
}
