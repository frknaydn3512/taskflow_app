using MediatR;

namespace TaskFlow.Application.Features.Workspaces.Commands.CreateWorkspace;

public record CreateWorkspaceCommand(string Name, string TenantId) : IRequest<Guid>;