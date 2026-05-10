namespace Elganto_BackEnd.Application.DTOs.Portfolio;

/// <summary>
/// DTO for creating/updating section.
/// </summary>
public class CreateSectionRequest
{
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Position { get; set; }
    public bool IsVisible { get; set; } = true;
}

/// <summary>
/// DTO for updating section.
/// </summary>
public class UpdateSectionRequest
{
    public string Title { get; set; } = string.Empty;
    public int Position { get; set; }
    public bool IsVisible { get; set; }
}

/// <summary>
/// DTO for section response.
/// </summary>
public class SectionDto
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Position { get; set; }
    public bool IsVisible { get; set; }
    public List<SectionItemDto> Items { get; set; } = new();
}

/// <summary>
/// DTO for section item response.
/// </summary>
public class SectionItemDto
{
    public int Id { get; set; }
    public int SectionId { get; set; }
    public string ContentJson { get; set; } = "{}";
    public int Position { get; set; }
}
