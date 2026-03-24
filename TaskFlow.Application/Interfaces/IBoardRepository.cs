using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public interface IBoardRepository
{
    Task<List<Board>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Board?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Board board, CancellationToken cancellationToken = default);
    Task DeleteAsync(Board board, CancellationToken cancellationToken = default);
}