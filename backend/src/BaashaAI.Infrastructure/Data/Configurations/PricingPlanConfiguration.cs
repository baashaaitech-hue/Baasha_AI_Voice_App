using BaashaAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaashaAI.Infrastructure.Data.Configurations;

public class PricingPlanConfiguration : IEntityTypeConfiguration<PricingPlan>
{
    public void Configure(EntityTypeBuilder<PricingPlan> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.PricePerMonth).HasPrecision(10, 2);
        builder.Property(p => p.FeaturesJson).HasMaxLength(2000);
        builder.HasIndex(p => p.Name).IsUnique();
    }
}
