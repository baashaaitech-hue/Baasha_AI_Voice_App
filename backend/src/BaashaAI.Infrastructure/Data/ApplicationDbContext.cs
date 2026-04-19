using BaashaAI.Application.Common.Interfaces;
using BaashaAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BaashaAI.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<PricingPlan> PricingPlans => Set<PricingPlan>();
    public DbSet<ContactUpload> ContactUploads => Set<ContactUpload>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<CallScript> CallScripts => Set<CallScript>();
    public DbSet<KnowledgeDocument> KnowledgeDocuments => Set<KnowledgeDocument>();
    public DbSet<Call> Calls => Set<Call>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await base.SaveChangesAsync(cancellationToken);
    }
}
