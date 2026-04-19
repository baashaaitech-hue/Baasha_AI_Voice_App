namespace BaashaAI.Domain.Common;

public abstract class BaseTenantEntity : BaseEntity
{
    public Guid TenantId { get; protected set; }

    protected BaseTenantEntity() { }

    protected BaseTenantEntity(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
