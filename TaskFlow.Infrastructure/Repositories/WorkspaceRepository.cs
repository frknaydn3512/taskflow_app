using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class WorkspaceRepository : IWorkspaceRepository
{
    private readonly ApplicationDbContext _context;

    public WorkspaceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Workspace>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _context.Workspaces.ToListAsync(cancellationToken);

    public async Task AddAsync(Workspace workspace, CancellationToken cancellationToken = default)
        => await _context.Workspaces.AddAsync(workspace, cancellationToken);
}