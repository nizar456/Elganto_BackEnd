namespace Elganto_BackEnd.Application.DTOs.Portfolio;

/// <summary>
/// DTO for creating/updating theme.
/// </summary>
public class CreateThemeRequest
{
    public string PrimaryColor { get; set; } = "#007BFF";
    public string BackgroundColor { get; set; } = "#FFFFFF";
    public string TextColor { get; set; } = "#333333";
    public string FontFamily { get; set; } = "Arial";
    public string Layout { get; set; } = "minimal";
    public string BackgroundType { get; set; } = "solid";
    public string BackgroundValue { get; set; } = "#FFFFFF";
}

/// <summary>
/// DTO for theme response.
/// </summary>
public class ThemeDto
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public string PrimaryColor { get; set; } = string.Empty;
    public string BackgroundColor { get; set; } = string.Empty;
    public string TextColor { get; set; } = string.Empty;
    public string FontFamily { get; set; } = string.Empty;
    public string Layout { get; set; } = string.Empty;
    public string BackgroundType { get; set; } = string.Empty;
    public string BackgroundValue { get; set; } = string.Empty;
}
