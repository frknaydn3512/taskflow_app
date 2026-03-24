using MediatR;

namespace TaskFlow.Application.Features.BoardLists.Commands.MoveBoardList;

public record MoveBoardListCommand(Guid ListId, int NewPosition) : IRequest;
