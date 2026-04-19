using BaashaAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<User> Users { get; }
    DbSet<PricingPlan> PricingPlans { get; }
    DbSet<ContactUpload> ContactUploads { get; }
    DbSet<Lead> Leads { get; }
    DbSet<CallScript> CallScripts { get; }
    DbSet<KnowledgeDocument> KnowledgeDocuments { get; }
    DbSet<Call> Calls { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
