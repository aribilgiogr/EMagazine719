using DAL.Entities;

namespace BLL.DTOs
{
    public class ReactionDto
    {
        public ReactionType Type { get; set; }
        public int Count { get; set; } = 0;
    }
}
