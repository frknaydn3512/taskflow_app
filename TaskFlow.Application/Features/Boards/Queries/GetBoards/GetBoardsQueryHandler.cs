using MediatR;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Features.Boards.Queries.GetBoards;

public class GetBoardsQueryHandler : IRequestHandler<GetBoardsQuery, List<BoardDto>>
{
    private readonly IBoardRepository _boardRepository;

    public GetBoardsQueryHandler(IBoardRepository boardRepository)
    {
        _boardRepository = boardRepository;
    }

    public async Task<List<BoardDto>> Handle(GetBoardsQuery request, CancellationToken cancellationToken)
    {
        var boards = await _boardRepository.GetAllAsync(cancellationToken);

        return boards.Select(b => new BoardDto(b.Id, b.Title, b.WorkspaceId, b.CreatedAt)).ToList();
    }
}