namespace BLL.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int PostCount { get; set; } = 0;
        public bool Active { get; set; }
    }
}
