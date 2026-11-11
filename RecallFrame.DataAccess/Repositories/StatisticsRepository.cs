using Microsoft.Data.SqlClient;
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Interfaces;
using RecallFrame.DataAccess.Database;

namespace RecallFrame.DataAccess.Repositories;

// مسؤول عن حساب إحصائيات المكتبة من قاعدة البيانات
public class StatisticsRepository : IStatisticsRepository
{
    // جلب كل الأرقام في استعلام واحد
    public async Task<LibraryStatisticsDto> GetStatisticsAsync()
    {
        string sql = @"
            SELECT
                (SELECT COUNT(*) FROM dbo.Screenshots) AS TotalScreenshots,
                (SELECT COUNT(*) FROM dbo.Screenshots WHERE OcrStatus = N'Completed') AS CompletedCount,
                (SELECT COUNT(*) FROM dbo.Screenshots WHERE OcrStatus = N'Failed') AS FailedCount,
                (SELECT COUNT(*) FROM dbo.Screenshots WHERE IsFavorite = 1) AS FavoriteCount,
                (SELECT COUNT(*) FROM dbo.Collections) AS CollectionCount,
                (SELECT COUNT(*) FROM dbo.Screenshots WHERE OcrStatus IN (N'Pending', N'Processing')) AS PendingCount,
                (SELECT COUNT(*) FROM dbo.Screenshots WHERE AiDescription IS NOT NULL AND AiDescription <> N'') AS AiDescriptionCount,
                (SELECT COUNT(*) FROM dbo.CollectionScreenshots) AS GroupedItemsCount,
                (SELECT ISNULL(SUM(FileSize), 0) FROM dbo.Screenshots) AS TotalStorageBytes,
                (SELECT CAST(SUM(size) AS BIGINT) * 8192 FROM sys.database_files) AS DatabaseBytes,
                (SELECT MIN(CapturedAt) FROM dbo.Screenshots) AS OldestScreenshotAt";

        await using var conn = SqlConnectionFactory.CreateConnection();
        await using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new LibraryStatisticsDto
        {
            TotalScreenshots = reader.GetInt32(0),
            CompletedCount = reader.GetInt32(1),
            FailedCount = reader.GetInt32(2),
            FavoriteCount = reader.GetInt32(3),
            CollectionCount = reader.GetInt32(4),
            PendingCount = reader.GetInt32(5),
            AiDescriptionCount = reader.GetInt32(6),
            GroupedItemsCount = reader.GetInt32(7),
            TotalStorageBytes = reader.GetInt64(8),
            DatabaseBytes = reader.GetInt64(9),
            // إذا المكتبة فاضية ما فيه تاريخ
            OldestScreenshotAt = reader.IsDBNull(10) ? null : reader.GetDateTime(10)
        };
    }
}