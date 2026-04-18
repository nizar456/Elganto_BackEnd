using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Elganto_BackEnd.Infrastructure.Data;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Application.DTOs.Portfolio;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Profile controller handling portfolio profile operations.
/// </summary>
[ApiController]
[Route("api/portfolios/{portfolioId}/profile")]
public class ProfilesController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<ProfilesController> _logger;

    public ProfilesController(ApplicationDbContext dbContext, ILogger<ProfilesController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    /// <summary>
    /// Get profile by portfolio ID.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> GetProfile(int portfolioId)
    {
        try
        {
            var profile = await _dbContext.Profiles
                .FirstOrDefaultAsync(p => p.PortfolioId == portfolioId);

            if (profile == null)
                return NotFound("Profile not found.");

            return Ok(MapToDto(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching profile: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Create or update profile.
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<ProfileDto>> UpdateProfile(int portfolioId, [FromBody] CreateProfileRequest request)
    {
        try
        {
            // Check if portfolio exists
            var portfolio = await _dbContext.Portfolios.FindAsync(portfolioId);
            if (portfolio == null)
                return NotFound("Portfolio not found.");

            var profile = await _dbContext.Profiles
                .FirstOrDefaultAsync(p => p.PortfolioId == portfolioId);

            if (profile == null)
            {
                // Create new profile
                profile = new Profile
                {
                    PortfolioId = portfolioId,
                    FullName = request.FullName,
                    Title = request.Title,
                    Bio = request.Bio,
                    ProfileImageUrl = request.ProfileImageUrl,
                    Location = request.Location,
                    Email = request.Email,
                    Phone = request.Phone
                };
                _dbContext.Profiles.Add(profile);
            }
            else
            {
                // Update existing profile
                profile.FullName = request.FullName;
                profile.Title = request.Title;
                profile.Bio = request.Bio;
                profile.ProfileImageUrl = request.ProfileImageUrl;
                profile.Location = request.Location;
                profile.Email = request.Email;
                profile.Phone = request.Phone;
                _dbContext.Profiles.Update(profile);
            }

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation($"Profile for portfolio {portfolioId} updated");
            return Ok(MapToDto(profile));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating profile: {ex.Message}");
            return StatusCode(500, "Internal server error");
        }
    }

    private ProfileDto MapToDto(Profile profile) => new()
    {
        Id = profile.Id,
        PortfolioId = profile.PortfolioId,
        FullName = profile.FullName,
        Title = profile.Title,
        Bio = profile.Bio,
        ProfileImageUrl = profile.ProfileImageUrl,
        Location = profile.Location,
        Email = profile.Email,
        Phone = profile.Phone
    };
}
