using RecallFrame.Core.DTOs;

namespace RecallFrame.Core.Interfaces;

public interface ISearchService
{
    Task<IReadOnlyList<SearchResultDto>> SearchAsync(SearchCriteria criteria);
}
