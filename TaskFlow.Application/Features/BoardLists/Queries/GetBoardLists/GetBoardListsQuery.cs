using MediatR;

namespace TaskFlow.Application.Features.BoardLists.Queries.GetBoardLists;

public record GetBoardListsQuery(Guid BoardId) : IRequest<List<BoardListDto>>;
