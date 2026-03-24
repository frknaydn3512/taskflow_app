using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Features.Cards.Commands.MoveCard;

public class MoveCardCommandHandler : IRequestHandler<MoveCardCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBoardHubService _boardHubService;

    public MoveCardCommandHandler(
        IApplicationDbContext context,
        IUnitOfWork unitOfWork,
        IBoardHubService boardHubService)
    {
        _context = context;
        _unitOfWork = unitOfWork;
        _boardHubService = boardHubService;
    }

    public async Task Handle(MoveCardCommand request, CancellationToken cancellationToken)
    {
        var card = await _context.Cards
            .Include(c => c.BoardList)
            .FirstOrDefaultAsync(c => c.Id == request.CardId, cancellationToken)
            ?? throw new Exception("Kart bulunamadı.");

        card.Move(request.NewStatus);
        
        if (request.NewListId.HasValue)
        {
            card.MoveToList(request.NewListId.Value);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _boardHubService.CardMoved(
            card.BoardId.ToString(),
            card.Id,
            request.NewStatus.ToString());
    }
}