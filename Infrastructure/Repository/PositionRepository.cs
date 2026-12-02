using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class PositionRepository(AppDbContext appDbContext) : IPositionRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddPositionsAsync(Position positions)
    {
        await _context.Positions.AddAsync(positions);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<Position?> GetPositionAsync(int id)
    {
        return await _context.Positions.AsNoTracking()
            .FirstOrDefaultAsync(position => position.Id == id && position.IsActive);
    }

    public async Task<PagedResult<Position>> GetPositionsAsync(PositionFilter filter)
    {
        var query = _context.Positions.AsNoTracking().Where(x => x.IsActive == (filter.IsActive ?? true));
        if (!string.IsNullOrWhiteSpace(filter.Title))
        {
            var title = filter.Title.Trim();
            query = query.Where(x => EF.Functions.ILike(x.Title, $"%{title}%"));
        }
        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(x => x.Id).Skip(filter.Skip).Take(filter.PageSize).ToListAsync();
        return new PagedResult<Position>
        {
            Items = items,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> DeactivatePositionAsync(int id)
    {
        var position = await _context.Positions.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (position is null) return false;
        position.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }
}