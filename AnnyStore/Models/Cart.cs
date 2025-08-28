using System.ComponentModel.DataAnnotations;

namespace AnnyStore.Models
{
    public class Cart
    {
        public int Id { get; set; }

        [Required]
        public required string UserId { get; set; }

        [Required]
        public float CartPrice { get; set; }
    }
}
