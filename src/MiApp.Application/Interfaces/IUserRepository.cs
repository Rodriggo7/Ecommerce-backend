// MiApp.Application/Interfaces/IUserRepository.cs
using MiApp.Domain.Entities;
namespace MiApp.Application.Interfaces;
public interface IUserRepository
{
	Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
	Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
	Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
	Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default);
	Task<IEnumerable<User>> SearchByNameAsync(string term, CancellationToken ct = default);
	Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
	Task AddAsync(User user, CancellationToken ct = default);
	Task UpdateAsync(User user, CancellationToken ct = default);
	Task DeleteAsync(Guid id, CancellationToken ct = default);
}