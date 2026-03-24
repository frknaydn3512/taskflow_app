using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

public class BoardList : BaseEntity, ITenantEntity
{
    public string Title { get; private set; }
    public int Position { get; private set; }
    public string TenantId { get; set; }
    public Guid BoardId { get; private set; }
    public Board Board { get; private set; }
    public ICollection<Card> Cards { get; private set; } = new List<Card>();

    private BoardList() { }

    public static BoardList Create(string title, int position, Guid boardId, string tenantId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return new BoardList 
        { 
            Title = title, 
            Position = position, 
            BoardId = boardId, 
            TenantId = tenantId 
        };
    }

    public void UpdateTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title;
        SetUpdatedAt();
    }

    public void UpdatePosition(int position)
    {
        Position = position;
        SetUpdatedAt();
    }
}
