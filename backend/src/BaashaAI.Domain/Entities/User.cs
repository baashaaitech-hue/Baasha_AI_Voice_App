using BaashaAI.Domain.Common;
using BaashaAI.Domain.Enums;

namespace BaashaAI.Domain.Entities;

public class User : BaseEntity
{
    public Guid? TenantId { get; private set; }   // null = SuperAdmin
    public Tenant? Tenant { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public string PermissionsJson { get; private set; } = "[]";
    public bool IsActive { get; private set; } = true;
    public DateTime? LastLoginAt { get; private set; }

    private User() { }

    public static User Create(
        string email,
        string passwordHash,
        string firstName,
        string lastName,
        UserRole role,
        Guid? tenantId = null,
        List<string>? permissions = null)
    {
        return new User
        {
            Email = email.ToLowerInvariant().Trim(),
            PasswordHash = passwordHash,
            FirstName = firstName,
            LastName = lastName,
            Role = role,
            TenantId = tenantId,
            PermissionsJson = System.Text.Json.JsonSerializer.Serialize(
                permissions ?? GetDefaultPermissions(role)),
            IsActive = true
        };
    }

    public void RecordLogin() { LastLoginAt = DateTime.UtcNow; MarkUpdated(); }
    public void SetActive(bool isActive) { IsActive = isActive; MarkUpdated(); }
    public void UpdatePassword(string newHash) { PasswordHash = newHash; MarkUpdated(); }

    public List<string> GetPermissions() =>
        System.Text.Json.JsonSerializer.Deserialize<List<string>>(PermissionsJson) ?? [];

    public string FullName => $"{FirstName} {LastName}".Trim();

    public static List<string> GetDefaultPermissions(UserRole role) => role switch
    {
        UserRole.SuperAdmin =>
        [
            "tenants:read", "tenants:write", "tenants:delete",
            "users:read", "users:write", "users:delete",
            "plans:read", "plans:write",
            "calls:read", "calls:write",
            "leads:read", "leads:write", "leads:export",
            "analytics:read",
            "kb:read", "kb:write",
            "scripts:read", "scripts:write"
        ],
        UserRole.ClientAdmin =>
        [
            "users:read", "users:write",
            "calls:read", "calls:write",
            "leads:read", "leads:write", "leads:export",
            "analytics:read",
            "kb:read", "kb:write",
            "scripts:read", "scripts:write",
            "excel:upload"
        ],
        UserRole.User =>
        [
            "calls:read",
            "leads:read", "leads:export",
            "analytics:read",
            "excel:upload"
        ],
        _ => []
    };
}
