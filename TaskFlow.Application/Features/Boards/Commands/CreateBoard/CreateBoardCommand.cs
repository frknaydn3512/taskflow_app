using MediatR;

namespace TaskFlow.Application.Features.Boards.Commands.CreateBoard;

public record CreateBoardCommand(string Title, Guid WorkspaceId) : IRequest<Guid>;