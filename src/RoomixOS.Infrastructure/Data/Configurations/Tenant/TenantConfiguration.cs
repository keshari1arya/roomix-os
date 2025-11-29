using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Tenant.Entities;
using RoomixOS.Domain.Hotels.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Tenant;

public class TenantConfiguration : IEntityTypeConfiguration<Domain.Tenant.Entities.Tenant>
{
    public void Configure(EntityTypeBuilder<Domain.Tenant.Entities.Tenant> builder)
    {
        builder.ToTable("Tenants", "tenant");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .HasMaxLength(200);

        builder.Property(t => t.Domain)
            .HasMaxLength(100);

        builder.HasIndex(t => t.Domain)
            .IsUnique()
            .HasDatabaseName("IX_Tenants_Domain");

        builder.Property(t => t.LegalName)
            .HasMaxLength(200);

        builder.Property(t => t.BusinessNumber)
            .HasMaxLength(100);

        builder.Property(t => t.ContactEmail)
            .HasMaxLength(150);
    }
}
