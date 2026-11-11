using System.Configuration;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using RecallFrame.Core.DTOs;
using RecallFrame.Core.Enums;
using RecallFrame.Core.Interfaces;

namespace RecallFrame.DataAccess.Repositories;

public class SearchRepository : ISearchRepository
{
    private readonly string _connectionString;

    public SearchRepository(string? connectionString = null)
    {
        _connectionString = connectionString
            ?? ConfigurationManager.ConnectionStrings["RecallFrameDatabase"]?.ConnectionString
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=RecallFrameDb;Trusted_Connection=True;TrustServerCertificate=True;";
    }

    public async Task<IReadOnlyList<SearchResultDto>> SearchAsync(SearchCriteria criteria)
    {
        if (criteria == null || string.IsNullOrWhiteSpace(criteria.Query))
        {
            return Array.Empty<SearchResultDto>();
        }

        var results = new List<SearchResultDto>();
        var trimmedQuery = criteria.Query.Trim();
        var searchPattern = $"%{trimmedQuery}%";

        var selectedFields = criteria.Fields ?? new[]
        {
            SearchField.Title,
            SearchField.OcrText,
            SearchField.Tags,
            SearchField.Description
        };

        if (selectedFields.Count == 0)
        {
            return Array.Empty<SearchResultDto>();
        }

        var whereClauses = new List<string>();

        if (selectedFields.Contains(SearchField.Title))
        {
            whereClauses.Add("s.Title LIKE @pattern");
        }

        if (selectedFields.Contains(SearchField.OcrText))
        {
            whereClauses.Add("s.OcrText LIKE @pattern");
        }

        if (selectedFields.Contains(SearchField.Description))
        {
            whereClauses.Add("s.AiDescription LIKE @pattern");
        }

        if (selectedFields.Contains(SearchField.Tags))
        {
            whereClauses.Add(@"EXISTS (
                SELECT 1 
                FROM dbo.ScreenshotTags st 
                INNER JOIN dbo.Tags t ON st.TagId = t.TagId 
                WHERE st.ScreenshotId = s.ScreenshotId AND t.Name LIKE @pattern
            )");
        }

        if (whereClauses.Count == 0)
        {
            return Array.Empty<SearchResultDto>();
        }

        var sqlBuilder = new StringBuilder();
        sqlBuilder.AppendLine(@"
            SELECT 
                s.ScreenshotId,
                s.Title,
                s.FilePath,
                s.OcrText,
                s.AiDescription,
                s.CapturedAt,
                (
                    SELECT STRING_AGG(t.Name, N', ')
                    FROM dbo.ScreenshotTags st
                    INNER JOIN dbo.Tags t ON st.TagId = t.TagId
                    WHERE st.ScreenshotId = s.ScreenshotId
                ) AS TagsList
            FROM dbo.Screenshots s
            WHERE ");

        sqlBuilder.AppendLine("(" + string.Join(" OR ", whereClauses) + ")");
        sqlBuilder.AppendLine("ORDER BY s.CapturedAt DESC, s.ScreenshotId DESC;");

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sqlBuilder.ToString(), connection);
        command.Parameters.Add(new SqlParameter("@pattern", SqlDbType.NVarChar) { Value = searchPattern });

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var screenshotId = reader.GetInt32(0);
            var title = reader.GetString(1);
            var filePath = reader.GetString(2);
            var ocrText = reader.IsDBNull(3) ? null : reader.GetString(3);
            var aiDesc = reader.IsDBNull(4) ? null : reader.GetString(4);
            var capturedAt = reader.GetDateTime(5);
            var tagsList = reader.IsDBNull(6) ? null : reader.GetString(6);

            var (matchedField, snippet) = DetermineMatchAndSnippet(
                trimmedQuery,
                selectedFields,
                title,
                ocrText,
                aiDesc,
                tagsList);

            results.Add(new SearchResultDto
            {
                ScreenshotId = screenshotId,
                Title = title,
                FilePath = filePath,
                Snippet = snippet,
                MatchedField = matchedField,
                CapturedAt = capturedAt
            });
        }

        return results;
    }

    private static (SearchField Field, string Snippet) DetermineMatchAndSnippet(
        string query,
        IReadOnlyList<SearchField> fields,
        string title,
        string? ocrText,
        string? aiDesc,
        string? tagsList)
    {
        // 1. Title match
        if (fields.Contains(SearchField.Title) && title.Contains(query, StringComparison.OrdinalIgnoreCase))
        {
            return (SearchField.Title, title);
        }

        // 2. OCR Text match
        if (fields.Contains(SearchField.OcrText) && !string.IsNullOrEmpty(ocrText))
        {
            var index = ocrText.IndexOf(query, StringComparison.OrdinalIgnoreCase);
            if (index >= 0)
            {
                return (SearchField.OcrText, ExtractSnippet(ocrText, index, query.Length));
            }
        }

        // 3. Description match
        if (fields.Contains(SearchField.Description) && !string.IsNullOrEmpty(aiDesc))
        {
            var index = aiDesc.IndexOf(query, StringComparison.OrdinalIgnoreCase);
            if (index >= 0)
            {
                return (SearchField.Description, ExtractSnippet(aiDesc, index, query.Length));
            }
        }

        // 4. Tags match
        if (fields.Contains(SearchField.Tags) && !string.IsNullOrEmpty(tagsList))
        {
            if (tagsList.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                return (SearchField.Tags, $"Tags: {tagsList}");
            }
        }

        // Fallback default
        return (fields.FirstOrDefault(), title);
    }

    private static string ExtractSnippet(string text, int matchIndex, int matchLength, int contextLength = 40)
    {
        var start = Math.Max(0, matchIndex - contextLength);
        var end = Math.Min(text.Length, matchIndex + matchLength + contextLength);

        var snippet = text.Substring(start, end - start).Replace("\r", " ").Replace("\n", " ").Trim();
        var prefix = start > 0 ? "..." : "";
        var suffix = end < text.Length ? "..." : "";

        return $"{prefix}{snippet}{suffix}";
    }
}

