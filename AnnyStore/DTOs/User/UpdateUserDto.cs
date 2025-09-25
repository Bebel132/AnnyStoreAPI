using System.ComponentModel.DataAnnotations;

namespace AnnyStore.DTOs.User
{
    public class UpdateUserDto
    {
        [Required, EmailAddress]
        public required string Email { get; set; }
        public required string NickName { get; set; }
        [Required]
        public required string Password { get; set; }
    }
}
