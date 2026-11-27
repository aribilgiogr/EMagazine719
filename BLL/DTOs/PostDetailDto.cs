namespace BLL.DTOs
{
    public class PostDetailDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? CoverImageUrl { get; set; }
        public int ViewCount { get; set; } = 0;
        public int CommentCount { get; set; } = 0;
        public DateTime? PublishedAt { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = null!;
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = null!;
        public IEnumerable<string> Tags { get; set; } = [];
        public IEnumerable<ReactionDto> Reactions { get; set; } = [];
    }
}
