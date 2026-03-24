using MediatR;

namespace TaskFlow.Application.Features.Boards.Queries.GetBoards;

public record GetBoardsQuery : IRequest<List<BoardDto>>;

public record BoardDto(Guid Id, string Title, Guid WorkspaceId, DateTime CreatedAt);