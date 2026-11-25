using System.ComponentModel.DataAnnotations;

namespace BLL.DTOs
{
    public class LoginDto
    {
        [Required, EmailAddress, Display(Name = "Email Address", Prompt = "john.doe@example.com")]
        public required string Email { get; set; }

        [Required, EmailAddress, Display(Name = "Confirm Email Address", Prompt = "john.doe@example.com"), Compare("Email")]
        public required string ConfirmEmail { get; set; }
    }
}
