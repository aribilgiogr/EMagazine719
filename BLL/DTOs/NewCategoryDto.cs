using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class NewCategoryDto
    {
        [Display(Prompt = "AI, Sport, Economy etc.")]
        [Required]
        [MinLength(3)]
        [MaxLength(50)]
        public required string Name { get; set; }

        [Display(Prompt = "Lorem ipsum dolor sit amet.")]
        [MinLength(10), MaxLength(255)]
        public string? Description { get; set; }
    }
}
