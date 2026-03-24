using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public interface IWorkspaceRepository
{
    Task<List<Workspace>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Workspace workspace, CancellationToken cancellationToken = default);
}