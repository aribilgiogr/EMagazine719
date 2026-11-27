namespace BLL.DTOs
{
    public class EditPostDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? CoverImageUrl { get; set; }
        public int CategoryId { get; set; }
        public string? Tags { get; set; }
    }
}
