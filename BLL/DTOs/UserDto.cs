using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class UserDto
    {
        public string? Name { get; set; }
        public string UserName { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }
        public int PostCount { get; set; } = 0;
    }
}
