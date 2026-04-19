using BaashaAI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaashaAI.Infrastructure.Data.Configurations;

public class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.ToTable("Leads");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Name).HasMaxLength(200).IsRequired();
        builder.Property(l => l.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(l => l.Language).HasMaxLength(10).IsRequired();
        builder.Property(l => l.TranscriptSnippet).HasMaxLength(500);
        builder.Property(l => l.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(l => new { l.TenantId, l.PhoneNumber });
        builder.HasIndex(l => new { l.TenantId, l.Status });
        builder.HasIndex(l => l.TenantId);
    }
}
