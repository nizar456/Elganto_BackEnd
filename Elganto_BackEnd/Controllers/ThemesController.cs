using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Elganto_BackEnd.Infrastructure.Data;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Application.DTOs.Portfolio;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Theme controller handling portfolio theme customization.
/// </summary>
[ApiController]
[Route("api/portfolios/{portfolioId}/theme")]
public class ThemesController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<ThemesController> _logger;

    public ThemesController(ApplicationDbContext dbContext, ILogger<ThemesController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get theme by portfolio ID.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ThemeDto>> GetTheme(int portfolioId)
    {
        try
        {
            var theme = await _dbContext.Themes
                .FirstOrDefaultAsync(t => t.PortfolioId == portfolioId);

            if (theme == null)
                return NotFound("Theme not found.");

            return Ok(MapToDto(theme));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching theme: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update theme configuration.
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<ThemeDto>> UpdateTheme(int portfolioId, [FromBody] CreateThemeRequest request)
    {
        try
        {
            // Check if portfolio exists
            var portfolio = await _dbContext.Portfolios.FindAsync(portfolioId);
            if (portfolio == null)
                return NotFound("Portfolio not found.");

            var theme = await _dbContext.Themes
                .FirstOrDefaultAsync(t => t.PortfolioId == portfolioId);

            if (theme == null)
            {
                // Create new theme
                theme = new Theme
                {
                    PortfolioId = portfolioId,
                    PrimaryColor = request.PrimaryColor,
                    BackgroundColor = request.BackgroundColor,
                    TextColor = request.TextColor,
                    FontFamily = request.FontFamily,
                    Layout = request.Layout,
                    BackgroundType = request.BackgroundType,
                    BackgroundValue = request.BackgroundValue
                };
                _dbContext.Themes.Add(theme);
            }
            else
            {
                // Update existing theme
                theme.PrimaryColor = request.PrimaryColor;
                theme.BackgroundColor = request.BackgroundColor;
                theme.TextColor = request.TextColor;
                theme.FontFamily = request.FontFamily;
                theme.Layout = request.Layout;
                theme.BackgroundType = request.BackgroundType;
                theme.BackgroundValue = request.BackgroundValue;
                _dbContext.Themes.Update(theme);
            }

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Theme for portfolio {portfolioId} updated");
            return Ok(MapToDto(theme));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating theme: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    private ThemeDto MapToDto(Theme theme) => new()
    {
        Id = theme.Id,
        PortfolioId = theme.PortfolioId,
        PrimaryColor = theme.PrimaryColor,
        BackgroundColor = theme.BackgroundColor,
        TextColor = theme.TextColor,
        FontFamily = theme.FontFamily,
        Layout = theme.Layout,
        BackgroundType = theme.BackgroundType,
        BackgroundValue = theme.BackgroundValue
    };
}
