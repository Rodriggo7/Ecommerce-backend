using Microsoft.EntityFrameworkCore;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Infrastructure.Persistence;

namespace MiApp.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _ctx;

    public CategoryRepository(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Categories.FindAsync(new object[] { id }, ct);

    public async Task<IEnumerable<Category>> GetAllAsync(CancellationToken ct = default)
        => await _ctx.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    public async Task<Category?> GetByNameAsync(string name, CancellationToken ct = default)
        => await _ctx.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Name == name, ct);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Categories.AnyAsync(c => c.Id == id, ct);

    public async Task AddAsync(Category category, CancellationToken ct = default)
    {
        await _ctx.Categories.AddAsync(category, ct);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Category category, CancellationToken ct = default)
    {
        _ctx.Categories.Update(category);
        await _ctx.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var category = await _ctx.Categories.FindAsync(new object[] { id }, ct);
        if (category is not null)
        {
            _ctx.Categories.Remove(category);
            await _ctx.SaveChangesAsync(ct);
        }
    }
}