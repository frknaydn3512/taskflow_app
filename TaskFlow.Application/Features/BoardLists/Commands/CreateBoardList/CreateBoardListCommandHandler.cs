using MediatR;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.BoardLists.Commands.CreateBoardList;

public class CreateBoardListCommandHandler : IRequestHandler<CreateBoardListCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBoardListCommandHandler(IApplicationDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateBoardListCommand request, CancellationToken cancellationToken)
    {
        // TenantId otomatik olarak SaveChanges sırasında eklenecek.
        var boardList = BoardList.Create(
            request.Title, 
            request.Position, 
            request.BoardId, 
            string.Empty);

        await _context.BoardLists.AddAsync(boardList, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return boardList.Id;
    }
}
