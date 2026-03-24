using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Features.Boards.Queries.GetBoardDetails;

public class GetBoardDetailsQueryHandler : IRequestHandler<GetBoardDetailsQuery, BoardDetailsDto>
{
    private readonly IApplicationDbContext _context;

    public GetBoardDetailsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BoardDetailsDto> Handle(GetBoardDetailsQuery request, CancellationToken cancellationToken)
    {
        var board = await _context.Boards
            .Include(b => b.BoardLists)
                .ThenInclude(l => l.Cards)
            .FirstOrDefaultAsync(b => b.Id == request.BoardId, cancellationToken)
            ?? throw new Exception("Tahta bulunamadı.");

        return new BoardDetailsDto(
            board.Id,
            board.Title,
            board.BoardLists
                .OrderBy(l => l.Position)
                .Select(l => new BoardListWithCardsDto(
                    l.Id,
                    l.Title,
                    l.Position,
                    l.Cards
                        .Select(c => new CardDto(c.Id, c.Title, c.Status.ToString(), 0)) // Position yet to be implemented in Card
                        .ToList()))
                .ToList());
    }
}
