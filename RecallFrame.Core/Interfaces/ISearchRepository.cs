
using RecallFrame.Core.DTOs;

namespace RecallFrame.Core.Interfaces;

public interface ISearchRepository
{
    Task<IReadOnlyList<SearchResultDto>> SearchAsync(
        SearchCriteria criteria);
}
