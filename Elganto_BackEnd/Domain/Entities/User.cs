using Microsoft.AspNetCore.Identity;

namespace Elganto_BackEnd.Domain.Entities;

/// <summary>
/// User entity extending ASP.NET Core Identity with additional portfolio and personal information.
/// </summary>
public class User : IdentityUser<Guid>
{
    /// <summary>
    /// User's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// User's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// User's biography or description.
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// Profile picture URL.
    /// </summary>
    public string? ProfilePictureUrl { get; set; }

    /// <summary>
    /// User's portfolio username/slug for public URL.
    /// Example: portfolioapp.com/{PortfolioSlug}
    /// </summary>
    public string? PortfolioSlug { get; set; }

    /// <summary>
    /// Whether the user's portfolio is published and publicly visible.
    /// </summary>
    public bool IsPortfolioPublished { get; set; } = false;

    /// <summary>
    /// User's phone number (optional).
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// User's physical address (optional).
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// User's city (optional).
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// User's country (optional).
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// User account creation date.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last update date of user account.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Account deletion date (soft delete).
    /// NULL if account is active.
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Whether the account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Full name computed property.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();
}
