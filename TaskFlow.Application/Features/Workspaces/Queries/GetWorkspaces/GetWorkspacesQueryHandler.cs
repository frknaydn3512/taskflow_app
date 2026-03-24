using MediatR;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Features.Workspaces.Queries.GetWorkspaces;

public class GetWorkspacesQueryHandler : IRequestHandler<GetWorkspacesQuery, List<WorkspaceDto>>
{
    private readonly IWorkspaceRepository _workspaceRepository;

    public GetWorkspacesQueryHandler(IWorkspaceRepository workspaceRepository)
    {
        _workspaceRepository = workspaceRepository;
    }

    public async Task<List<WorkspaceDto>> Handle(GetWorkspacesQuery request, CancellationToken cancellationToken)
    {
        var workspaces = await _workspaceRepository.GetAllAsync(cancellationToken);
        return workspaces.Select(w => new WorkspaceDto(w.Id, w.Name)).ToList();
    }
}