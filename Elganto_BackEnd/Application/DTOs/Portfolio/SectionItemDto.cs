namespace Elganto_BackEnd.Application.DTOs.Portfolio;

/// <summary>
/// DTO for creating section item.
/// </summary>
public class CreateSectionItemRequest
{
    public string ContentJson { get; set; } = "{}";
    public int Position { get; set; }
}

/// <summary>
/// DTO for updating section item.
/// </summary>
public class UpdateSectionItemRequest
{
    public string ContentJson { get; set; } = "{}";
    public int Position { get; set; }
}
