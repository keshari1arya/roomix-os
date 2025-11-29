using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Housekeeping.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Housekeeping;

public class CleaningTaskConfiguration : IEntityTypeConfiguration<CleaningTask>
{
    public void Configure(EntityTypeBuilder<CleaningTask> builder)
    {
        builder.ToTable("CleaningTasks", "housekeeping");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HousekeepingRequestId)
            .IsRequired();

        builder.Property(x => x.RoomId)
            .IsRequired();

        builder.Property(x => x.CleaningType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.SpecialRequests)
            .HasMaxLength(1000);

        builder.Property(x => x.QualityCheck)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.QualityCheckedBy);

        builder.Property(x => x.QualityCheckedAt);

        builder.Property(x => x.IssuesFound);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy);

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.UpdatedBy);

        builder.Property(x => x.DeletedAt);

        builder.Property(x => x.DeletedBy);

        // Indexes
        builder.HasIndex(x => x.HousekeepingRequestId)
            .HasDatabaseName("IX_CleaningTasks_HousekeepingRequestId");

        builder.HasIndex(x => x.RoomId)
            .HasDatabaseName("IX_CleaningTasks_RoomId");

        // Soft delete query filter
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

