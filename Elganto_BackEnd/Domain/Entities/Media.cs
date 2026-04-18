namespace Elganto_BackEnd.Domain.Entities;

/// <summary>
/// Media entity for portfolio images and files.
/// </summary>
public class Media
{
    /// <summary>
    /// Media unique identifier (Primary Key).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Portfolio ID (Foreign Key).
    /// </summary>
    public int PortfolioId { get; set; }

    /// <summary>
    /// Navigation property to Portfolio.
    /// </summary>
    public virtual Portfolio? Portfolio { get; set; }

    /// <summary>
    /// URL to the media file.
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Media type (e.g., 'image/jpeg', 'image/png', 'image/gif', 'video/mp4').
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Media file name.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Media upload date.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
