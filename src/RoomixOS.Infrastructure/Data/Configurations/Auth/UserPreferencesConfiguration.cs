using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Auth.Constants;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Auth;

/// <summary>
/// Entity Framework configuration for UserPreferences entity
/// Following RoomixOS standards with proper tenant isolation and indexing
/// </summary>
public class UserPreferencesConfiguration : IEntityTypeConfiguration<UserPreference>
{
       public void Configure(EntityTypeBuilder<UserPreference> builder)
       {
              // Table configuration
              builder.ToTable("UserPreferences", "auth");

              // Primary key
              builder.HasKey(x => x.Id);

              // Indexes for performance
              builder.HasIndex(x => new { x.UserId, x.TenantId })
                     .IsUnique()
                     .HasDatabaseName("IX_UserPreferences_UserId_TenantId");

              builder.HasIndex(x => x.TenantId)
                     .HasDatabaseName("IX_UserPreferences_TenantId");


              builder.Property(x => x.UserId)
                     .IsRequired();

              builder.Property(x => x.TenantId)
                     .IsRequired();

              builder.Property(x => x.DefaultHotelId)
                     .IsRequired(false); // Optional hotel reference

              builder.Property(x => x.Language)
                     .IsRequired()
                     .HasMaxLength(10)
                     .HasDefaultValue(UserPreferencesLanguagesConst.Default)
                     .HasComment("ISO 2-letter language code");

              builder.Property(x => x.Theme)
                     .IsRequired()
                     .HasMaxLength(20)
                     .HasDefaultValue(UserPreferencesThemesConst.Default)
                     .HasComment("UI theme preference");

              // Relationships - ONLY within same module context
              builder.HasOne(x => x.User)
                     .WithOne() // One-to-one relationship
                     .HasForeignKey<UserPreference>(x => x.UserId)
                     .OnDelete(DeleteBehavior.Cascade)
                     .HasConstraintName("FK_UserPreferences_User_UserId");

              // Audit fields from base entity
              builder.Property(x => x.CreatedBy)
                     .HasMaxLength(256);

              builder.Property(x => x.UpdatedBy)
                     .HasMaxLength(256);
       }
}