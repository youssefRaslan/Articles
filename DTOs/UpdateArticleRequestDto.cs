using System.ComponentModel.DataAnnotations;

namespace Articles.DTOs;

public class UpdateArticleRequestDto
{
    [StringLength(500, ErrorMessage = "Title cannot exceed 500 characters")]
    public string? Title { get; set; }

    public string? Content { get; set; }

    public IFormFile? Image { get; set; }
}
