
using RecallFrame.Core.Enums;

namespace RecallFrame.Core.DTOs;

public class SearchCriteria
{
    public string Query { get; set; } = string.Empty;

    // Null searches the entire saved library; a value scopes results to one folder.
    public int? SourceId { get; set; }

    public IReadOnlyList<SearchField> Fields { get; set; } =
        new[]
        {
            SearchField.Title,
            SearchField.OcrText,
            SearchField.Tags,
            SearchField.Description
        };
}
