using System.Net;
using Application.DTOs.positions;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class PositionService(IPositionRepository repository) : IPositionService
{
    public async Task<ApiResponse<bool>> AddPositionAsync(CreatePositionDto dto)
    {
        var added = await repository.AddPositionsAsync(new Position
        {
            Title = dto.Title.Trim(),
            MinSalary = dto.MinSalary,
            MaxSalary = dto.MaxSalary
        });
        return added
            ? ApiResponse<bool>.SuccessResponse(true, "Added!", HttpStatusCode.Created)
            : ApiResponse<bool>.FailureResponse("Position was not added.", HttpStatusCode.InternalServerError);
    }

    public async Task<ApiResponse<bool>> DeactivatePositionAsync(int id)
    {
        var deactivated = await repository.DeactivatePositionAsync(id);
        return deactivated
            ? ApiResponse<bool>.SuccessResponse(true, "Position deactivated.")
            : ApiResponse<bool>.FailureResponse("Position not found or already inactive.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<PositionDto>> GetPositionAsync(int id)
    {
        var position = await repository.GetPositionAsync(id);
        return position is null
            ? ApiResponse<PositionDto>.FailureResponse("Position not found.", HttpStatusCode.NotFound)
            : ApiResponse<PositionDto>.SuccessResponse(ToDto(position), "Position with given id.");
    }

    public async Task<ApiResponse<PagedResponse<PositionDto>>> GetPositionsAsync(PositionFilter filter)
    {
        var result = await repository.GetPositionsAsync(filter);
        return ApiResponse<PagedResponse<PositionDto>>.SuccessResponse(new PagedResponse<PositionDto>
        {
            Items = result.Items.Select(ToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages
        }, "List of positions.");
    }

    private static PositionDto ToDto(Position position) => new()
    {
        Id = position.Id,
        Title = position.Title,
        MinSalary = position.MinSalary,
        MaxSalary = position.MaxSalary,
        IsActive = position.IsActive
    };
}
