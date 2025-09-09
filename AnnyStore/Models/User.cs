using Microsoft.AspNetCore.Identity;

namespace AnnyStore.Models
{
    public class User : IdentityUser
    {
        public string NickName { get; set; } = null!;
        public byte[]? ProfilePicture { get; set; } = null!;
        public Cart Cart { get; set; } = null!;
    }
}
