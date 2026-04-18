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

    /// <summary>
    /// Portfolios table - user portfolios.
    /// </summary>
    public DbSet<Portfolio> Portfolios { get; set; }

    /// <summary>
    /// Profiles table - portfolio personal information.
    /// </summary>
    public DbSet<Profile> Profiles { get; set; }

    /// <summary>
    /// Themes table - portfolio theme customization.
    /// </summary>
    public DbSet<Theme> Themes { get; set; }

    /// <summary>
    /// Sections table - portfolio sections.
    /// </summary>
    public DbSet<Section> Sections { get; set; }

    /// <summary>
    /// SectionItems table - section content items.
    /// </summary>
    public DbSet<SectionItem> SectionItems { get; set; }

    /// <summary>
    /// Media table - portfolio media files.
    /// </summary>
    public DbSet<Media> MediaFiles { get; set; }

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

        // Configure Portfolio entity
        builder.Entity<Portfolio>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .ValueGeneratedOnAdd();

            entity.Property(p => p.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .ValueGeneratedOnAddOrUpdate();

            // Foreign key relationship with User
            entity.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-one relationships
            entity.HasOne(p => p.Profile)
                .WithOne(prof => prof.Portfolio)
                .HasForeignKey<Profile>(prof => prof.PortfolioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.Theme)
                .WithOne(t => t.Portfolio)
                .HasForeignKey<Theme>(t => t.PortfolioId)
                .OnDelete(DeleteBehavior.Cascade);

            // One-to-many relationships
            entity.HasMany(p => p.Sections)
                .WithOne(s => s.Portfolio)
                .HasForeignKey(s => s.PortfolioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(p => p.MediaFiles)
                .WithOne(m => m.Portfolio)
                .HasForeignKey(m => m.PortfolioId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(p => p.UserId).IsUnique();
        });

        // Configure Profile entity
        builder.Entity<Profile>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.FullName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(p => p.Title)
                .HasMaxLength(200);

            entity.Property(p => p.Bio)
                .HasMaxLength(2000);

            entity.Property(p => p.Location)
                .HasMaxLength(200);

            entity.Property(p => p.Email)
                .HasMaxLength(256);

            entity.Property(p => p.Phone)
                .HasMaxLength(20);
        });

        // Configure Theme entity
        builder.Entity<Theme>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.PrimaryColor)
                .HasMaxLength(7)
                .HasDefaultValue("#007BFF");

            entity.Property(t => t.BackgroundColor)
                .HasMaxLength(7)
                .HasDefaultValue("#FFFFFF");

            entity.Property(t => t.TextColor)
                .HasMaxLength(7)
                .HasDefaultValue("#333333");

            entity.Property(t => t.FontFamily)
                .HasMaxLength(100)
                .HasDefaultValue("Arial");

            entity.Property(t => t.Layout)
                .HasMaxLength(50)
                .HasDefaultValue("minimal");

            entity.Property(t => t.BackgroundType)
                .HasMaxLength(50)
                .HasDefaultValue("solid");

            entity.Property(t => t.BackgroundValue)
                .HasMaxLength(500);
        });

        // Configure Section entity
        builder.Entity<Section>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Type)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(s => s.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasMany(s => s.Items)
                .WithOne(si => si.Section)
                .HasForeignKey(si => si.SectionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(s => new { s.PortfolioId, s.Position });
        });

        // Configure SectionItem entity
        builder.Entity<SectionItem>(entity =>
        {
            entity.HasKey(si => si.Id);

            entity.Property(si => si.ContentJson)
                .IsRequired()
                .HasColumnType("nvarchar(max)");
        });

        // Configure Media entity
        builder.Entity<Media>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Url)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(m => m.Type)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(m => m.FileName)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(m => m.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .ValueGeneratedOnAdd();
        });
    }
}
