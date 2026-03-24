using MediatR;

namespace TaskFlow.Application.Features.BoardLists.Commands.CreateBoardList;

public record CreateBoardListCommand(string Title, Guid BoardId, int Position) : IRequest<Guid>;
