namespace BLL.DTOs
{
    public class NewPostDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? CoverImageUrl { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }
        public string? Tags { get; set; }
    }
}
