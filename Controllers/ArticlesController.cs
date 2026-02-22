using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Articles.Data;
using Articles.DTOs;
using Articles.Models;
using Articles.Services;

namespace Articles.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ICloudinaryService _cloudinaryService;
    private readonly ILogger<ArticlesController> _logger;

    public ArticlesController(
        ApplicationDbContext context,
        ICloudinaryService cloudinaryService,
        ILogger<ArticlesController> logger)
    {
        _context = context;
        _cloudinaryService = cloudinaryService;
        _logger = logger;
    }

    /// <summary>
    /// Get all articles
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ArticleResponseDto>>> GetArticles()
    {
        try
        {
            var articles = await _context.Articles
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new ArticleResponseDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Content = a.Content,
                    ImageUrl = a.ImageUrl,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return Ok(articles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving articles");
            return StatusCode(500, "An error occurred while retrieving articles");
        }
    }

    /// <summary>
    /// Get article by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ArticleResponseDto>> GetArticle(int id)
    {
        try
        {
            var article = await _context.Articles.FindAsync(id);

            if (article == null)
            {
                return NotFound($"Article with ID {id} not found");
            }

            var response = new ArticleResponseDto
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                ImageUrl = article.ImageUrl,
                CreatedAt = article.CreatedAt
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving article with ID {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the article");
        }
    }

    /// <summary>
    /// Create a new article with image upload
    /// </summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ArticleResponseDto>> CreateArticle([FromForm] CreateArticleRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Upload image to Cloudinary
            var uploadResult = await _cloudinaryService.UploadImageAsync(request.Image);

            if (!uploadResult.Success)
            {
                return BadRequest(uploadResult.ErrorMessage);
            }

            // Create article entity
            var article = new Article
            {
                Title = request.Title,
                Content = request.Content,
                ImageUrl = uploadResult.ImageUrl!,
                ImagePublicId = uploadResult.PublicId!,
                CreatedAt = DateTime.UtcNow
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            var response = new ArticleResponseDto
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                ImageUrl = article.ImageUrl,
                CreatedAt = article.CreatedAt
            };

            return CreatedAtAction(nameof(GetArticle), new { id = article.Id }, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating article");
            return StatusCode(500, "An error occurred while creating the article");
        }
    }

    /// <summary>
    /// Update an existing article (supports partial updates)
    /// </summary>
    [HttpPut("{id}")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ArticleResponseDto>> UpdateArticle(int id, [FromForm] UpdateArticleRequestDto request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Find existing article
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
            {
                return NotFound($"Article with ID {id} not found");
            }

            // Store old image PublicId for potential deletion
            var oldImagePublicId = article.ImagePublicId;

            // Update basic properties - Keep old values if new values are null or empty
            article.Title = !string.IsNullOrWhiteSpace(request.Title) ? request.Title : article.Title;
            article.Content = !string.IsNullOrWhiteSpace(request.Content) ? request.Content : article.Content;

            // Handle image update if new image is provided
            if (request.Image != null && request.Image.Length > 0)
            {
                // Upload new image to Cloudinary (validation happens in service)
                var uploadResult = await _cloudinaryService.UploadImageAsync(request.Image);

                if (!uploadResult.Success)
                {
                    return BadRequest(uploadResult.ErrorMessage);
                }

                // Update image properties
                article.ImageUrl = uploadResult.ImageUrl!;
                article.ImagePublicId = uploadResult.PublicId!;

                // Delete old image from Cloudinary
                if (!string.IsNullOrEmpty(oldImagePublicId))
                {
                    var deleted = await _cloudinaryService.DeleteImageAsync(oldImagePublicId);
                    if (!deleted)
                    {
                        _logger.LogWarning("Failed to delete old image from Cloudinary. PublicId: {PublicId}", oldImagePublicId);
                    }
                }
            }
            // If no new image is provided, keep the existing ImageUrl and ImagePublicId

            // Save changes to database
            _context.Articles.Update(article);
            await _context.SaveChangesAsync();

            var response = new ArticleResponseDto
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                ImageUrl = article.ImageUrl,
                CreatedAt = article.CreatedAt
            };

            return Ok(response);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex, "Concurrency error updating article with ID {Id}", id);
            return StatusCode(409, "The article was modified by another user. Please refresh and try again.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating article with ID {Id}", id);
            return StatusCode(500, "An error occurred while updating the article");
        }
    }

    /// <summary>
    /// Delete an article by ID
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteArticle(int id)
    {
        try
        {
            // Find existing article
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
            {
                return NotFound($"Article with ID {id} not found");
            }

            // Delete image from Cloudinary
            if (!string.IsNullOrEmpty(article.ImagePublicId))
            {
                var deleted = await _cloudinaryService.DeleteImageAsync(article.ImagePublicId);
                if (!deleted)
                {
                    _logger.LogWarning("Failed to delete image from Cloudinary. PublicId: {PublicId}", article.ImagePublicId);
                }
            }

            // Delete article from database
            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting article with ID {Id}", id);
            return StatusCode(500, "An error occurred while deleting the article");
        }
    }
}
