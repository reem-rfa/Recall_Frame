using RecallFrame.Core.DTOs;
using RecallFrame.Core.Interfaces;

namespace RecallFrame.Services.Search;

public class SearchService : ISearchService
{
    private readonly ISearchRepository _searchRepository;

    public SearchService(ISearchRepository searchRepository)
    {
        _searchRepository = searchRepository ?? throw new ArgumentNullException(nameof(searchRepository));
    }

    public async Task<IReadOnlyList<SearchResultDto>> SearchAsync(SearchCriteria criteria)
    {
        if (criteria == null || string.IsNullOrWhiteSpace(criteria.Query))
        {
            return Array.Empty<SearchResultDto>();
        }

        return await _searchRepository.SearchAsync(criteria);
    }
}

