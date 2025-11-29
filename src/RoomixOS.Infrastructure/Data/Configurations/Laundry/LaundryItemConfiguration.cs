using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Laundry.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Laundry;

public class LaundryItemConfiguration : IEntityTypeConfiguration<LaundryItem>
{
    public void Configure(EntityTypeBuilder<LaundryItem> builder)
    {
        builder.ToTable("LaundryItems", "laundry");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.LaundryRequestId)
            .IsRequired();

        builder.Property(x => x.ItemName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.ItemType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Quantity)
            .IsRequired()
            .HasDefaultValue(1);

        builder.Property(x => x.RequiresSpecialCare)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.DeclaredValue)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(x => x.PhotoUrl)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(Domain.Laundry.Enums.LaundryItemStatus.Pending)
            .HasSentinel((Domain.Laundry.Enums.LaundryItemStatus)(-1));

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy);

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Relationships
        builder.HasOne(x => x.LaundryRequest)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.LaundryRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(x => x.LaundryRequestId)
            .HasDatabaseName("IX_LaundryItems_LaundryRequestId");

        builder.HasIndex(x => x.Status)
            .HasDatabaseName("IX_LaundryItems_Status");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

