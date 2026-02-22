using System.ComponentModel.DataAnnotations;

namespace Articles.DTOs;

public class CreateArticleRequestDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(500, ErrorMessage = "Title cannot exceed 500 characters")]
    public required string Title { get; set; }

    [Required(ErrorMessage = "Content is required")]
    public required string Content { get; set; }

    [Required(ErrorMessage = "Image is required")]
    public required IFormFile Image { get; set; }
}
