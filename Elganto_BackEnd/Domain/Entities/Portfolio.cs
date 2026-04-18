namespace Elganto_BackEnd.Domain.Entities;

/// <summary>
/// Portfolio entity representing a user's portfolio page.
/// </summary>
public class Portfolio
{
    /// <summary>
    /// Portfolio unique identifier (Primary Key).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// User ID (Foreign Key) - Each user has one portfolio.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Navigation property to User.
    /// </summary>
    public virtual User? User { get; set; }

    /// <summary>
    /// Whether the portfolio is published and publicly visible.
    /// </summary>
    public bool IsPublished { get; set; } = false;

    /// <summary>
    /// Portfolio creation date.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Portfolio last update date.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    /// <summary>
    /// Portfolio profile information (1-to-1 relationship).
    /// </summary>
    public virtual Profile? Profile { get; set; }

    /// <summary>
    /// Portfolio theme configuration (1-to-1 relationship).
    /// </summary>
    public virtual Theme? Theme { get; set; }

    /// <summary>
    /// Portfolio sections (1-to-many relationship).
    /// </summary>
    public virtual ICollection<Section> Sections { get; set; } = new List<Section>();

    /// <summary>
    /// Portfolio media files (1-to-many relationship).
    /// </summary>
    public virtual ICollection<Media> MediaFiles { get; set; } = new List<Media>();
}
