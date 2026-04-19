using BaashaAI.Domain.Entities;
using BaashaAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BaashaAI.Infrastructure.Data.Configurations;

public class ContactUploadConfiguration : IEntityTypeConfiguration<ContactUpload>
{
    public void Configure(EntityTypeBuilder<ContactUpload> builder)
    {
        builder.ToTable("ContactUploads");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.FileName).HasMaxLength(500).IsRequired();
        builder.Property(u => u.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne<Domain.Entities.Tenant>()
            .WithMany()
            .HasForeignKey(u => u.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Leads)
            .WithOne(l => l.Upload)
            .HasForeignKey(l => l.ContactUploadId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(u => u.TenantId);
        builder.HasIndex(u => new { u.TenantId, u.Status });
    }
}
