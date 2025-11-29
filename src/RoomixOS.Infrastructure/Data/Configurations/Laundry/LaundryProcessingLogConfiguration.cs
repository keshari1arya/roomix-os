using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Laundry.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Laundry;

public class LaundryProcessingLogConfiguration : IEntityTypeConfiguration<LaundryProcessingLog>
{
    public void Configure(EntityTypeBuilder<LaundryProcessingLog> builder)
    {
        builder.ToTable("LaundryProcessingLogs", "laundry");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.LaundryRequestId)
            .IsRequired();

        builder.Property(x => x.Stage)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.ProcessedBy);

        builder.Property(x => x.ProcessedAt)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy);

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Relationships
        builder.HasOne(x => x.LaundryRequest)
            .WithMany(x => x.ProcessingLogs)
            .HasForeignKey(x => x.LaundryRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(x => x.LaundryRequestId)
            .HasDatabaseName("IX_LaundryProcessingLogs_LaundryRequestId");

        builder.HasIndex(x => x.Stage)
            .HasDatabaseName("IX_LaundryProcessingLogs_Stage");

        builder.HasIndex(x => x.ProcessedAt)
            .HasDatabaseName("IX_LaundryProcessingLogs_ProcessedAt");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

