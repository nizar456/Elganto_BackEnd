using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Elganto_BackEnd.Infrastructure.Data;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Application.DTOs.Portfolio;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Section items controller handling section content items.
/// </summary>
[ApiController]
[Route("api/portfolios/{portfolioId}/sections/{sectionId}/items")]
public class SectionItemsController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<SectionItemsController> _logger;

    public SectionItemsController(ApplicationDbContext dbContext, ILogger<SectionItemsController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all items in a section.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<SectionItemDto>>> GetItems(int portfolioId, int sectionId)
    {
        try
        {
            var items = await _dbContext.SectionItems
                .Where(i => i.Section!.PortfolioId == portfolioId && i.SectionId == sectionId)
                .OrderBy(i => i.Position)
                .ToListAsync();

            return Ok(items.Select(MapToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching section items: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get single section item.
    /// </summary>
    [HttpGet("{itemId}")]
    public async Task<ActionResult<SectionItemDto>> GetItem(int portfolioId, int sectionId, int itemId)
    {
        try
        {
            var item = await _dbContext.SectionItems
                .Where(i => i.Id == itemId && i.SectionId == sectionId && i.Section!.PortfolioId == portfolioId)
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound("Item not found.");

            return Ok(MapToDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching section item: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create new section item.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<SectionItemDto>> CreateItem(int portfolioId, int sectionId, [FromBody] CreateSectionItemRequest request)
    {
        try
        {
            // Check if section exists and belongs to portfolio
            var section = await _dbContext.Sections
                .Where(s => s.Id == sectionId && s.PortfolioId == portfolioId)
                .FirstOrDefaultAsync();

            if (section == null)
                return NotFound("Section not found.");

            var item = new SectionItem
            {
                SectionId = sectionId,
                ContentJson = request.ContentJson,
                Position = request.Position
            };

            _dbContext.SectionItems.Add(item);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Section item created for section {sectionId}");
            return CreatedAtAction(nameof(GetItem), new { portfolioId, sectionId, itemId = item.Id }, MapToDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating section item: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Update section item.
    /// </summary>
    [HttpPut("{itemId}")]
    public async Task<ActionResult<SectionItemDto>> UpdateItem(int portfolioId, int sectionId, int itemId, [FromBody] UpdateSectionItemRequest request)
    {
        try
        {
            var item = await _dbContext.SectionItems
                .Where(i => i.Id == itemId && i.SectionId == sectionId && i.Section!.PortfolioId == portfolioId)
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound("Item not found.");

            item.ContentJson = request.ContentJson;
            item.Position = request.Position;

            _dbContext.SectionItems.Update(item);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Section item {itemId} updated");
            return Ok(MapToDto(item));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating section item: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Delete section item.
    /// </summary>
    [HttpDelete("{itemId}")]
    public async Task<IActionResult> DeleteItem(int portfolioId, int sectionId, int itemId)
    {
        try
        {
            var item = await _dbContext.SectionItems
                .Where(i => i.Id == itemId && i.SectionId == sectionId && i.Section!.PortfolioId == portfolioId)
                .FirstOrDefaultAsync();

            if (item == null)
                return NotFound("Item not found.");

            _dbContext.SectionItems.Remove(item);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Section item {itemId} deleted");
            return Ok("Item deleted successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting section item: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    private SectionItemDto MapToDto(SectionItem item) => new()
    {
        Id = item.Id,
        SectionId = item.SectionId,
        ContentJson = item.ContentJson,
        Position = item.Position
    };
}
