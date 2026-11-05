
using RecallFrame.Core.DTOs;

namespace RecallFrame.Core.Interfaces;

public interface IStatisticsRepository
{
    Task<LibraryStatisticsDto> GetStatisticsAsync();
}
