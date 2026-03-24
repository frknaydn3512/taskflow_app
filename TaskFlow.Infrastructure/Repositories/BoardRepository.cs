using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class BoardRepository : IBoardRepository
{
    private readonly ApplicationDbContext _context;

    public BoardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Board>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Boards.ToListAsync(cancellationToken);

    public async Task<Board?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Boards.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task AddAsync(Board board, CancellationToken cancellationToken = default)
        => await _context.Boards.AddAsync(board, cancellationToken);

    public async Task DeleteAsync(Board board, CancellationToken cancellationToken = default)
    {
        _context.Boards.Remove(board);
        await Task.CompletedTask;
    }
}