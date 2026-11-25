using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class RegisterDto
    {
        [Required, MinLength(5), MaxLength(12)]
        public required string UserName { get; set; }

        [Required, EmailAddress, Display(Name = "Email Address", Prompt = "john.doe@example.com")]
        public required string Email { get; set; }

        [Display(Name = "Fullname", Prompt = "John Doe"), MinLength(5), MaxLength(25)]
        public string? Name { get; set; }

        [Display(Name = "Your Avatar", Prompt = "jpg, png or webp")]
        [DataType(DataType.Upload)]
        public IFormFile? AvatarUrl { get; set; }

        [MaxLength(150)]
        public string? Bio { get; set; }
    }
}
