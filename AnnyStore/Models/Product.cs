using System.ComponentModel.DataAnnotations;

namespace AnnyStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        [Required] 
        public required string Categoria { get; set; }
        
        [Required]
        public required float Price { get; set; }

        public byte[]? File { get; set; } = null;
    }
}
