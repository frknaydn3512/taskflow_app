using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

public class Board : BaseEntity, ITenantEntity
{
    public string Title { get; private set; }
    public string TenantId { get; set; }
    public Guid WorkspaceId { get; private set; }
    public Workspace Workspace { get; private set; }
    public ICollection<BoardList> BoardLists { get; private set; } = new List<BoardList>();

    private Board() { }

    public static Board Create(string title, Guid workspaceId, string tenantId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        return new Board { Title = title, WorkspaceId = workspaceId, TenantId = tenantId };
    }
}