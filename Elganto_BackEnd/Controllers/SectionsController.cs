using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Elganto_BackEnd.Infrastructure.Data;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Application.DTOs.Portfolio;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Sections controller handling portfolio sections management.
/// </summary>
[ApiController]
[Route("api/portfolios/{portfolioId}/sections")]
public class SectionsController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<SectionsController> _logger;

    public SectionsController(ApplicationDbContext dbContext, ILogger<SectionsController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all sections for a portfolio.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<SectionDto>>> GetSections(int portfolioId)
    {
        try
        {
            var sections = await _dbContext.Sections
                .Where(s => s.PortfolioId == portfolioId)
                .OrderBy(s => s.Position)
                .Include(s => s.Items.OrderBy(i => i.Position))
                .ToListAsync();

            return Ok(sections.Select(MapToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching sections: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get single section by ID.
    /// </summary>
    [HttpGet("{sectionId}")]
    public async Task<ActionResult<SectionDto>> GetSection(int portfolioId, int sectionId)
    {
        try
        {
            var section = await _dbContext.Sections
                .Where(s => s.Id == sectionId && s.PortfolioId == portfolioId)
                .Include(s => s.Items)
                .FirstOrDefaultAsync();

            if (section == null)
                return NotFound("Section not found.");

            return Ok(MapToDto(section));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching section: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create new section.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<SectionDto>> CreateSection(int portfolioId, [FromBody] CreateSectionRequest request)
    {
        try
        {
            // Check if portfolio exists
            var portfolio = await _dbContext.Portfolios.FindAsync(portfolioId);
            if (portfolio == null)
                return NotFound("Portfolio not found.");

            var section = new Section
            {
                PortfolioId = portfolioId,
                Type = request.Type,
                Title = request.Title,
                Position = request.Position,
                IsVisible = request.IsVisible
            };

            _dbContext.Sections.Add(section);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Section created for portfolio {portfolioId}");
            return CreatedAtAction(nameof(GetSection), new { portfolioId, sectionId = section.Id }, MapToDto(section));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating section: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update section.
    /// </summary>
    [HttpPut("{sectionId}")]
    public async Task<ActionResult<SectionDto>> UpdateSection(int portfolioId, int sectionId, [FromBody] UpdateSectionRequest request)
    {
        try
        {
            var section = await _dbContext.Sections
                .Where(s => s.Id == sectionId && s.PortfolioId == portfolioId)
                .Include(s => s.Items)
                .FirstOrDefaultAsync();

            if (section == null)
                return NotFound("Section not found.");

            section.Title = request.Title;
            section.Position = request.Position;
            section.IsVisible = request.IsVisible;

            _dbContext.Sections.Update(section);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Section {sectionId} updated");
            return Ok(MapToDto(section));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating section: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Delete section.
    /// </summary>
    [HttpDelete("{sectionId}")]
    public async Task<IActionResult> DeleteSection(int portfolioId, int sectionId)
    {
        try
        {
            var section = await _dbContext.Sections
                .Where(s => s.Id == sectionId && s.PortfolioId == portfolioId)
                .FirstOrDefaultAsync();

            if (section == null)
                return NotFound("Section not found.");

            _dbContext.Sections.Remove(section);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Section {sectionId} deleted");
            return Ok("Section deleted successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting section: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    private SectionDto MapToDto(Section section) => new()
    {
        Id = section.Id,
        PortfolioId = section.PortfolioId,
        Type = section.Type,
        Title = section.Title,
        Position = section.Position,
        IsVisible = section.IsVisible,
        Items = section.Items.Select(i => new SectionItemDto
        {
            Id = i.Id,
            SectionId = i.SectionId,
            ContentJson = i.ContentJson,
            Position = i.Position
        }).ToList()
    };
}
