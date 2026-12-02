using Domain.Models;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IPositionRepository
{
    Task<bool> AddPositionsAsync(Position positions);
    Task<Position?> GetPositionAsync(int id);
    Task<PagedResult<Position>> GetPositionsAsync(PositionFilter filter);
    Task<bool> DeactivatePositionAsync(int id);
}