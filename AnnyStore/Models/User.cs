using Microsoft.AspNetCore.Identity;

namespace AnnyStore.Models
{
    public class User : IdentityUser
    {
        public Cart Cart { get; set; } = null!;
    }
}
