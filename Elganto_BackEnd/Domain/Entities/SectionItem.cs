namespace Elganto_BackEnd.Domain.Entities;

/// <summary>
/// SectionItem entity representing content within a section.
/// </summary>
public class SectionItem
{
    /// <summary>
    /// Item unique identifier (Primary Key).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Section ID (Foreign Key).
    /// </summary>
    public int SectionId { get; set; }

    /// <summary>
    /// Navigation property to Section.
    /// </summary>
    public virtual Section? Section { get; set; }

    /// <summary>
    /// Content stored as JSON (flexible structure for different item types).
    /// Example: {"title": "Project Name", "description": "...", "link": "..."}
    /// </summary>
    public string ContentJson { get; set; } = "{}";

    /// <summary>
    /// Display order/position within the section.
    /// </summary>
    public int Position { get; set; }
}
