using MediatR;

namespace TaskFlow.Application.Features.Workspaces.Queries.GetWorkspaces;

public record GetWorkspacesQuery : IRequest<List<WorkspaceDto>>;

public record WorkspaceDto(Guid Id, string Name);