using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Elganto_BackEnd.Domain.Entities;

namespace Elganto_BackEnd.Infrastructure.Data;

/// <summary>
/// Application database context with Entity Framework Core and ASP.NET Core Identity.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Users table - extends Identity users with portfolio information.
    /// </summary>
    public DbSet<User> AppUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure User entity
        builder.Entity<User>(entity =>
        {
            entity.Property(u => u.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.Bio)
                .HasMaxLength(500);

            entity.Property(u => u.ProfilePictureUrl)
                .HasMaxLength(500);

            entity.Property(u => u.PortfolioSlug)
                .HasMaxLength(100)
                .IsUnicode(true);

            // Unique constraint on PortfolioSlug (allows null)
            entity.HasIndex(u => u.PortfolioSlug)
                .IsUnique()
                .HasFilter("[PortfolioSlug] IS NOT NULL");

            entity.Property(u => u.Address)
                .HasMaxLength(500);

            entity.Property(u => u.City)
                .HasMaxLength(100);

            entity.Property(u => u.Country)
                .HasMaxLength(100);

            entity.Property(u => u.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .ValueGeneratedOnAdd();

            entity.Property(u => u.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .ValueGeneratedOnAddOrUpdate();

            entity.HasIndex(u => u.IsActive);
            entity.HasIndex(u => u.CreatedAt);
        });
    }
}
