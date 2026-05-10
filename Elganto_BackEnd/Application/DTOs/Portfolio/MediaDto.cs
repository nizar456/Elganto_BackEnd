namespace Elganto_BackEnd.Application.DTOs.Portfolio;

/// <summary>
/// DTO for media file response.
/// </summary>
public class MediaDto
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO for uploading media file.
/// </summary>
public class UploadMediaRequest
{
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}
