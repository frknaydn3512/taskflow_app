using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Features.BoardLists.Queries.GetBoardLists;

public class GetBoardListsQueryHandler : IRequestHandler<GetBoardListsQuery, List<BoardListDto>>
{
    private readonly IApplicationDbContext _context;

    public GetBoardListsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<BoardListDto>> Handle(GetBoardListsQuery request, CancellationToken cancellationToken)
    {
        return await _context.BoardLists
            .Where(l => l.BoardId == request.BoardId)
            .OrderBy(l => l.Position)
            .Select(l => new BoardListDto(l.Id, l.Title, l.Position))
            .ToListAsync(cancellationToken);
    }
}
