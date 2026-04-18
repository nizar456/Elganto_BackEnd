namespace Elganto_BackEnd.Domain.Entities;

/// <summary>
/// Profile entity containing personal information for a portfolio.
/// </summary>
public class Profile
{
    /// <summary>
    /// Profile unique identifier (Primary Key).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Portfolio ID (Foreign Key) - Each portfolio has one profile.
    /// </summary>
    public int PortfolioId { get; set; }

    /// <summary>
    /// Navigation property to Portfolio.
    /// </summary>
    public virtual Portfolio? Portfolio { get; set; }

    /// <summary>
    /// Full name to display on portfolio.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Professional title/job position.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Biography or professional summary.
    /// </summary>
    public string Bio { get; set; } = string.Empty;

    /// <summary>
    /// URL to profile picture.
    /// </summary>
    public string ProfileImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Location information (city, country).
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Contact email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Contact phone number.
    /// </summary>
    public string Phone { get; set; } = string.Empty;
}
