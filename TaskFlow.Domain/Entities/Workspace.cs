using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

public class Workspace : BaseEntity, ITenantEntity
{
    public string Name { get; private set; }
    public string TenantId { get; set; }
    public ICollection<Board> Boards { get; private set; } = new List<Board>();

    private Workspace() { }

    public static Workspace Create(string name, string tenantId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new Workspace { Name = name, TenantId = tenantId };
    }
}