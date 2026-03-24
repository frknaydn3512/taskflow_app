using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

public class User : BaseEntity, ITenantEntity
{
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; private set; }
    public string TenantId { get; set; }

    private User() { }

    public static User Create(string email, string passwordHash, string tenantId, string role = "Member")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        return new User
        {
            Email = email,
            PasswordHash = passwordHash,
            TenantId = tenantId,
            Role = role
        };
    }
}