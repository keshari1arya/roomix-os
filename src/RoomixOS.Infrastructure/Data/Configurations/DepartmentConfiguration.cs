using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");

        // Primary key
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id)
            .ValueGeneratedOnAdd();

        // Department name
        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Unique index on name
        builder.HasIndex(d => d.Name)
            .IsUnique()
            .HasDatabaseName("IX_Departments_Name");

        // Display name
        builder.Property(d => d.DisplayName)
            .IsRequired()
            .HasMaxLength(150);

        // Description
        builder.Property(d => d.Description)
            .HasMaxLength(500);

        // Category
        builder.Property(d => d.Category)
            .IsRequired()
            .HasMaxLength(50);

        // Icon and color
        builder.Property(d => d.Icon)
            .HasMaxLength(50);

        builder.Property(d => d.Color)
            .HasMaxLength(7); // For hex color codes like #FF5733

        // Status flags
        builder.Property(d => d.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(d => d.IsOperationalDepartment)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(d => d.RequiresSpecialPermissions)
            .IsRequired()
            .HasDefaultValue(false);

        // Display order
        builder.Property(d => d.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);

        // Relationships
        builder.HasMany(d => d.Roles)
            .WithOne(r => r.Department)
            .HasForeignKey(r => r.DepartmentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

    }
}