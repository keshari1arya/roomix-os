using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.GuestExperience.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.GuestExperience;

/// <summary>
/// Entity configuration for Guest entity
/// </summary>
public class GuestConfiguration : IEntityTypeConfiguration<Guest>
{
    public void Configure(EntityTypeBuilder<Guest> builder)
    {
        // Table configuration
        builder.ToTable("Guests", "guestexperience");

        // Primary key
        builder.HasKey(x => x.Id);

        // Properties
        builder.Property(x => x.TenantId)
            .IsRequired();

        builder.Property(x => x.HotelId)
            .IsRequired();

        builder.Property(x => x.RoomNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.FirstName)
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .HasMaxLength(100);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(50);

        builder.Property(x => x.Email)
            .HasMaxLength(255);

        builder.Property(x => x.PreferredLanguage)
            .IsRequired()
            .HasMaxLength(10)
            .HasDefaultValue("en");

        builder.Property(x => x.CheckInDate)
            .IsRequired()
            .HasConversion(
                v => v.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v, DateTimeKind.Utc) : v.ToUniversalTime(),
                v => v
            );

        builder.Property(x => x.CheckOutDate)
            .IsRequired()
            .HasConversion(
                v => v.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(v, DateTimeKind.Utc) : v.ToUniversalTime(),
                v => v
            );

        builder.Property(x => x.IsCheckedIn)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.IsTemporaryPin)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.SpecialPreferences)
            .HasMaxLength(1000);

        builder.Property(x => x.TotalServiceRequests)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.AverageSatisfactionRating)
            .HasPrecision(3, 2); // 0.00 to 5.00

        // Soft delete configuration
        builder.Property(x => x.DeletedAt)
            .IsRequired(false);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.UpdatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.RoomNumber })
            .HasDatabaseName("IX_Guests_Tenant_Hotel_Room");

        builder.HasIndex(x => new { x.TenantId, x.HotelId, x.IsCheckedIn })
            .HasDatabaseName("IX_Guests_Tenant_Hotel_CheckedIn");

        builder.HasIndex(x => x.Email)
            .HasDatabaseName("IX_Guests_Email");

        builder.HasIndex(x => x.PhoneNumber)
            .HasDatabaseName("IX_Guests_Phone");

        builder.HasIndex(x => x.DeletedAt)
            .HasDatabaseName("IX_Guests_DeletedAt");

        // Relationships
        builder.HasMany(x => x.Sessions)
            .WithOne(x => x.Guest)
            .HasForeignKey(x => x.GuestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.ServiceRequests)
            .WithOne(x => x.Guest)
            .HasForeignKey(x => x.GuestId)
            .OnDelete(DeleteBehavior.Cascade);

        // Global query filter for soft delete and tenant isolation
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
