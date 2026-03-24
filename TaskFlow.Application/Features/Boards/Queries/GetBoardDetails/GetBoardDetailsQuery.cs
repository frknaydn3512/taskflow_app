using MediatR;

namespace TaskFlow.Application.Features.Boards.Queries.GetBoardDetails;

public record GetBoardDetailsQuery(Guid BoardId) : IRequest<BoardDetailsDto>;
