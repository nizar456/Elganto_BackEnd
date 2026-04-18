namespace Elganto_BackEnd.Domain.Entities;

/// <summary>
/// Theme entity for portfolio customization.
/// </summary>
public class Theme
{
    /// <summary>
    /// Theme unique identifier (Primary Key).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Portfolio ID (Foreign Key) - Each portfolio has one theme.
    /// </summary>
    public int PortfolioId { get; set; }

    /// <summary>
    /// Navigation property to Portfolio.
    /// </summary>
    public virtual Portfolio? Portfolio { get; set; }

    /// <summary>
    /// Primary color for the portfolio (hex format, e.g., #FF5733).
    /// </summary>
    public string PrimaryColor { get; set; } = "#007BFF";

    /// <summary>
    /// Background color (hex format, e.g., #FFFFFF).
    /// </summary>
    public string BackgroundColor { get; set; } = "#FFFFFF";

    /// <summary>
    /// Text color (hex format, e.g., #333333).
    /// </summary>
    public string TextColor { get; set; } = "#333333";

    /// <summary>
    /// Font family for the portfolio (e.g., 'Arial', 'Georgia', 'Open Sans').
    /// </summary>
    public string FontFamily { get; set; } = "Arial";

    /// <summary>
    /// Layout style (e.g., 'minimal', 'grid', 'timeline', 'card').
    /// </summary>
    public string Layout { get; set; } = "minimal";

    /// <summary>
    /// Background type (e.g., 'solid', 'gradient', 'image').
    /// </summary>
    public string BackgroundType { get; set; } = "solid";

    /// <summary>
    /// Background value (color code or image URL depending on BackgroundType).
    /// </summary>
    public string BackgroundValue { get; set; } = "#FFFFFF";
}
