using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class Card : BaseEntity, ITenantEntity
{
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public CardStatus Status { get; private set; } = CardStatus.Todo;
    public string TenantId { get; set; }
    public Guid BoardListId { get; private set; }
    public BoardList BoardList { get; private set; }

    private Card() { }

    public static Card Create(string title, Guid boardListId, string tenantId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return new Card { Title = title, BoardListId = boardListId, TenantId = tenantId };
    }
    
    // Helper to get BoardId via the BoardList
    public Guid BoardId => BoardList?.BoardId ?? Guid.Empty;

    public void Move(CardStatus newStatus)
    {
        Status = newStatus;
        SetUpdatedAt();
    }

    public void MoveToList(Guid newListId)
    {
        BoardListId = newListId;
        SetUpdatedAt();
    }
}