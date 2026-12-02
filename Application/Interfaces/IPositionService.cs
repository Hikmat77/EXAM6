using Application.DTOs.positions;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IPositionService
{
    Task<ApiResponse<bool>> AddPositionAsync(CreatePositionDto dto);
    Task<ApiResponse<PositionDto>> GetPositionAsync(int id);
    Task<ApiResponse<PagedResponse<PositionDto>>> GetPositionsAsync(PositionFilter filter);
    Task<ApiResponse<bool>> DeactivatePositionAsync(int id);
}