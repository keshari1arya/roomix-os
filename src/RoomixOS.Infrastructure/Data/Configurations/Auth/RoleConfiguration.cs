using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;
using RoomixOS.Domain.Auth.Extensions;

namespace RoomixOS.Infrastructure.Data.Configurations.Auth;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles", "auth");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(r => r.Name).IsUnique();

        // Department relationship (nullable for hotel-level roles)
        builder.Property(r => r.DepartmentId)
            .IsRequired(false);

        // Hierarchy level
        builder.Property(r => r.HierarchyLevel)
            .IsRequired()
            .HasDefaultValue(0);

        // Priority level
        builder.Property(r => r.Priority)
            .IsRequired()
            .HasDefaultValue(0);

        // Relationships
        builder.HasOne(r => r.Department)
            .WithMany(d => d.Roles)
            .HasForeignKey(r => r.DepartmentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(r => r.UserRoles)
            .WithOne(ur => ur.Role)
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.RolePermissions)
            .WithOne(rp => rp.Role)
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}