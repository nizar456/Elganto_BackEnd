namespace Elganto_BackEnd.Domain.Entities;

/// <summary>
/// Section entity representing a section in a portfolio.
/// </summary>
public class Section
{
    /// <summary>
    /// Section unique identifier (Primary Key).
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
    /// Section type (e.g., 'about', 'projects', 'skills', 'experience', 'education', 'contact').
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Section title or heading.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Display order/position in the portfolio.
    /// </summary>
    public int Position { get; set; }

    /// <summary>
    /// Whether the section is visible on the portfolio.
    /// </summary>
    public bool IsVisible { get; set; } = true;

    // Navigation properties
    /// <summary>
    /// Section items (1-to-many relationship).
    /// </summary>
    public virtual ICollection<SectionItem> Items { get; set; } = new List<SectionItem>();
}
