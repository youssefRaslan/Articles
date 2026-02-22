namespace Articles.DTOs;

public class ArticleResponseDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public required string ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
