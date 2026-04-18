using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Elganto_BackEnd.Infrastructure.Data;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Application.DTOs.Portfolio;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Portfolio controller handling portfolio CRUD operations.
/// Requires JWT authentication for all endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PortfoliosController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<PortfoliosController> _logger;

    public PortfoliosController(ApplicationDbContext dbContext, ILogger<PortfoliosController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get user's portfolio by user ID.
    /// </summary>
    /// <param name="userId">The user's unique identifier (Guid)</param>
    /// <returns>The user's portfolio details</returns>
    /// <response code="200">Portfolio found and returned</response>
    /// <response code="404">Portfolio not found for this user</response>
    /// <response code="401">Unauthorized - JWT token required</response>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(typeof(PortfolioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PortfolioDto>> GetUserPortfolio(Guid userId)
    {
        try
        {
            var portfolio = await _dbContext.Portfolios
                .Where(p => p.UserId == userId)
                .FirstOrDefaultAsync();

            if (portfolio == null)
                return NotFound("Portfolio not found for this user.");

            return Ok(MapToDto(portfolio));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching portfolio: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get portfolio by ID.
    /// </summary>
    /// <param name="id">The portfolio's unique identifier</param>
    /// <returns>Portfolio details</returns>
    /// <response code="200">Portfolio found</response>
    /// <response code="404">Portfolio not found</response>
    /// <response code="401">Unauthorized - JWT token required</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PortfolioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PortfolioDto>> GetPortfolio(int id)
    {
        try
        {
            var portfolio = await _dbContext.Portfolios.FindAsync(id);
            if (portfolio == null)
                return NotFound("Portfolio not found.");

            return Ok(MapToDto(portfolio));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching portfolio: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create a new portfolio for user.
    /// A user can only have one portfolio.
    /// </summary>
    /// <param name="request">Portfolio creation request with user ID</param>
    /// <returns>Created portfolio details</returns>
    /// <response code="201">Portfolio created successfully</response>
    /// <response code="400">User already has a portfolio</response>
    /// <response code="401">Unauthorized - JWT token required</response>
    [HttpPost]
    [ProducesResponseType(typeof(PortfolioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PortfolioDto>> CreatePortfolio([FromBody] CreatePortfolioRequest request)
    {
        try
        {
            // Check if user already has a portfolio
            var existingPortfolio = await _dbContext.Portfolios
                .FirstOrDefaultAsync(p => p.UserId == request.UserId);

            if (existingPortfolio != null)
                return BadRequest("User already has a portfolio.");

            var portfolio = new Portfolio
            {
                UserId = request.UserId,
                IsPublished = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create default profile
            var profile = new Profile
            {
                Portfolio = portfolio,
                FullName = "",
                Title = "",
                Bio = "",
                ProfileImageUrl = "",
                Location = "",
                Email = "",
                Phone = ""
            };

            // Create default theme
            var theme = new Theme
            {
                Portfolio = portfolio,
                PrimaryColor = "#007BFF",
                BackgroundColor = "#FFFFFF",
                TextColor = "#333333",
                FontFamily = "Arial",
                Layout = "minimal",
                BackgroundType = "solid",
                BackgroundValue = "#FFFFFF"
            };

            _dbContext.Portfolios.Add(portfolio);
            _dbContext.Profiles.Add(profile);
            _dbContext.Themes.Add(theme);

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Portfolio created for user {request.UserId}");
            return CreatedAtAction(nameof(GetPortfolio), new { id = portfolio.Id }, MapToDto(portfolio));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating portfolio: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update portfolio publish status.
    /// </summary>
    /// <param name="id">Portfolio ID</param>
    /// <param name="request">Publish status request</param>
    /// <returns>Success message</returns>
    /// <response code="200">Portfolio updated</response>
    /// <response code="404">Portfolio not found</response>
    /// <response code="401">Unauthorized - JWT token required</response>
    [HttpPut("{id}/publish")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdatePublishStatus(int id, [FromBody] UpdatePortfolioPublishRequest request)
    {
        try
        {
            var portfolio = await _dbContext.Portfolios.FindAsync(id);
            if (portfolio == null)
                return NotFound("Portfolio not found.");

            portfolio.IsPublished = request.IsPublished;
            portfolio.UpdatedAt = DateTime.UtcNow;

            _dbContext.Portfolios.Update(portfolio);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Portfolio {id} publish status updated to {request.IsPublished}");
            return Ok("Portfolio updated successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating portfolio: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Delete portfolio and all related data.
    /// This will cascade delete all sections, items, media, profile, and theme.
    /// </summary>
    /// <param name="id">Portfolio ID to delete</param>
    /// <returns>Success message</returns>
    /// <response code="200">Portfolio deleted</response>
    /// <response code="404">Portfolio not found</response>
    /// <response code="401">Unauthorized - JWT token required</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeletePortfolio(int id)
    {
        try
        {
            var portfolio = await _dbContext.Portfolios
                .Include(p => p.Profile)
                .Include(p => p.Theme)
                .Include(p => p.Sections)
                .Include(p => p.MediaFiles)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (portfolio == null)
                return NotFound("Portfolio not found.");

            _dbContext.Portfolios.Remove(portfolio);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Portfolio {id} deleted");
            return Ok("Portfolio deleted successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting portfolio: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    private PortfolioDto MapToDto(Portfolio portfolio) => new()
    {
        Id = portfolio.Id,
        UserId = portfolio.UserId,
        IsPublished = portfolio.IsPublished,
        CreatedAt = portfolio.CreatedAt,
        UpdatedAt = portfolio.UpdatedAt
    };
}
