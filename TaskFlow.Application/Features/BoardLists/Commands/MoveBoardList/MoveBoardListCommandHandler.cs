using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Features.BoardLists.Commands.MoveBoardList;

public class MoveBoardListCommandHandler : IRequestHandler<MoveBoardListCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public MoveBoardListCommandHandler(IApplicationDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(MoveBoardListCommand request, CancellationToken cancellationToken)
    {
        var list = await _context.BoardLists
            .FirstOrDefaultAsync(l => l.Id == request.ListId, cancellationToken)
            ?? throw new Exception("Liste bulunamadı.");

        list.UpdatePosition(request.NewPosition);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
