using MediatR;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.Boards.Commands.CreateBoard;

public class CreateBoardCommandHandler : IRequestHandler<CreateBoardCommand, Guid>
{
    private readonly IBoardRepository _boardRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBoardCommandHandler(IBoardRepository boardRepository, IUnitOfWork unitOfWork)
    {
        _boardRepository = boardRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateBoardCommand request, CancellationToken cancellationToken)
    {
        // Artık TenantId bilgisini manuel geçmemize gerek yok. 
        // Create metodunda (Domain) hala bir değer istiyorsak boş geçebiliriz ya da Create metodunu güncelleyebiliriz.
        // Ama şimdilik mevcut Create metoduna string.Empty geçelim, DB context SaveChanges sırasında bunu dolduracak.
        var board = Board.Create(request.Title, request.WorkspaceId, string.Empty);

        await _boardRepository.AddAsync(board, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return board.Id;
    }
}