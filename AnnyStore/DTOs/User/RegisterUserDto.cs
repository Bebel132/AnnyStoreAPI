using System.ComponentModel.DataAnnotations;

namespace AnnyStore.DTOs.User
{
    public class RegisterUserDto
    {
        [Required, EmailAddress]
        public required string Email { get; set; }
        public required string UserName { get; set; }
        [Required]
        public required string Password { get; set; }
    }
}
