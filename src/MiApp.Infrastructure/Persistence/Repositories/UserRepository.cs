// Infrastructure/Repositories/UserRepository.cs
using Microsoft.EntityFrameworkCore;
using MiApp.Application.Interfaces;
using MiApp.Domain.Entities;
using MiApp.Infrastructure.Persistence;
namespace MiApp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
	private readonly ApplicationDbContext _ctx;
	public UserRepository(ApplicationDbContext ctx) => _ctx = ctx;

	public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
		=> await _ctx.Users.FindAsync(new object[] { id }, ct);

	public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
		=> await _ctx.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);

	public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
		=> await _ctx.Users.AnyAsync(u => u.Email == email, ct);

	public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default)
		=> await _ctx.Users.AsNoTracking().ToListAsync(ct);

	public async Task<IEnumerable<User>> SearchByNameAsync(string term, CancellationToken ct = default)
		=> await _ctx.Users.AsNoTracking().Where(u => u.Name.Contains(term)).ToListAsync(ct);

	public async Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
		=> await _ctx.Users.AnyAsync(u => u.Id == id, ct);

	public async Task AddAsync(User user, CancellationToken ct = default)
	{
		await _ctx.Users.AddAsync(user, ct);
		await _ctx.SaveChangesAsync(ct);
	}

	public async Task UpdateAsync(User user, CancellationToken ct = default)
	{
		_ctx.Users.Update(user);
		await _ctx.SaveChangesAsync(ct);
	}

	public async Task DeleteAsync(Guid id, CancellationToken ct = default)
	{
		var user = await _ctx.Users.FindAsync(new object[] { id }, ct);
		if (user is not null)
		{
			_ctx.Users.Remove(user);
			await _ctx.SaveChangesAsync(ct);
		}
	}
}