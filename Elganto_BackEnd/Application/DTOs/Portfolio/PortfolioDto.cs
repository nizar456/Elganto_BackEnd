namespace Elganto_BackEnd.Application.DTOs.Portfolio;

/// <summary>
/// DTO for creating a new portfolio.
/// </summary>
public class CreatePortfolioRequest
{
    /// <summary>
    /// User ID who owns this portfolio.
    /// </summary>
    public Guid UserId { get; set; }
}

/// <summary>
/// DTO for portfolio response.
/// </summary>
public class PortfolioDto
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// DTO for updating portfolio publish status.
/// </summary>
public class UpdatePortfolioPublishRequest
{
    public bool IsPublished { get; set; }
}
