// MiApp.Application/Interfaces/IOrderRepository.cs
using MiApp.Domain.Entities;
namespace MiApp.Application.Interfaces;
public interface IOrderRepository
{
    // Trae la orden incluyendo sus items (Eager loading)
    Task<Order?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
}