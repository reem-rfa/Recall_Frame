
using RecallFrame.Core.Enums;

namespace RecallFrame.Core.DTOs;

public class SearchCriteria
{
    public string Query { get; set; } = string.Empty;

    public IReadOnlyList<SearchField> Fields { get; set; } =
        new[]
        {
            SearchField.Title,
            SearchField.OcrText,
            SearchField.Tags,
            SearchField.Description
        };
}
