using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoomixOS.Domain.Auth.Entities;

namespace RoomixOS.Infrastructure.Data.Configurations.Auth;

/// <summary>
/// Entity Framework configuration for Auth User entity
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", "auth");
        
        // Primary key
        builder.HasKey(u => u.Id);
        
        // Properties
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(254);
            
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(u => u.PasswordSalt)
            .IsRequired()
            .HasMaxLength(255);
            
        builder.Property(u => u.Gender)
            .IsRequired(false)
            .HasConversion<int>();
            
        builder.Property(u => u.EmailVerificationToken)
            .HasMaxLength(255);
            
        builder.Property(u => u.PasswordResetToken)
            .HasMaxLength(255);
            
        // Indexes
        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("IX_Users_Email");
            
        // TenantId index - nullable since users can exist without tenants
        builder.HasIndex(u => u.TenantId)
            .HasDatabaseName("IX_Users_TenantId");
            
        // Configure TenantId as nullable
        builder.Property(u => u.TenantId)
            .IsRequired(false);
        
        // Cross-module scalar key indexes
        builder.HasIndex(u => u.HotelId).HasDatabaseName("IX_Users_HotelId");
        
        // Intra-module relationships (within Auth module)
        builder.HasMany(u => u.UserRoles)
            .WithOne(ur => ur.User)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // NOTE: Session.User navigation property removed for modular isolation
        // Sessions are still linked via scalar UserId property for manual joins
            
        builder.HasMany(u => u.RefreshTokens)
            .WithOne(rt => rt.User)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
