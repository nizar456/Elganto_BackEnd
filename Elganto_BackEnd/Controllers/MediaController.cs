using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Elganto_BackEnd.Infrastructure.Data;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Application.DTOs.Portfolio;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Media controller handling portfolio media files.
/// </summary>
[ApiController]
[Route("api/portfolios/{portfolioId}/media")]
public class MediaController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<MediaController> _logger;

    public MediaController(ApplicationDbContext dbContext, ILogger<MediaController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all media files for a portfolio.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<MediaDto>>> GetMediaFiles(int portfolioId)
    {
        try
        {
            var mediaFiles = await _dbContext.MediaFiles
                .Where(m => m.PortfolioId == portfolioId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();

            return Ok(mediaFiles.Select(MapToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching media files: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Get single media file.
    /// </summary>
    [HttpGet("{mediaId}")]
    public async Task<ActionResult<MediaDto>> GetMediaFile(int portfolioId, int mediaId)
    {
        try
        {
            var media = await _dbContext.MediaFiles
                .Where(m => m.Id == mediaId && m.PortfolioId == portfolioId)
                .FirstOrDefaultAsync();

            if (media == null)
                return NotFound("Media file not found.");

            return Ok(MapToDto(media));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching media file: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Upload/Add media file (reference).
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MediaDto>> UploadMedia(int portfolioId, [FromBody] UploadMediaRequest request)
    {
        try
        {
            // Check if portfolio exists
            var portfolio = await _dbContext.Portfolios.FindAsync(portfolioId);
            if (portfolio == null)
                return NotFound("Portfolio not found.");

            var media = new Media
            {
                PortfolioId = portfolioId,
                Url = request.Url,
                Type = request.Type,
                FileName = request.FileName,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.MediaFiles.Add(media);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Media file added to portfolio {portfolioId}");
            return CreatedAtAction(nameof(GetMediaFile), new { portfolioId, mediaId = media.Id }, MapToDto(media));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error uploading media: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Delete media file.
    /// </summary>
    [HttpDelete("{mediaId}")]
    public async Task<IActionResult> DeleteMedia(int portfolioId, int mediaId)
    {
        try
        {
            var media = await _dbContext.MediaFiles
                .Where(m => m.Id == mediaId && m.PortfolioId == portfolioId)
                .FirstOrDefaultAsync();

            if (media == null)
                return NotFound("Media file not found.");

            _dbContext.MediaFiles.Remove(media);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Media file {mediaId} deleted");
            return Ok("Media file deleted successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting media file: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    private MediaDto MapToDto(Media media) => new()
    {
        Id = media.Id,
        PortfolioId = media.PortfolioId,
        Url = media.Url,
        Type = media.Type,
        FileName = media.FileName,
        CreatedAt = media.CreatedAt
    };
}
