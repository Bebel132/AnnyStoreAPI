using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AnnyStore.Models
{
    public class CartItem
    {

        public int Id { get; set; }

        [Required]
        [ForeignKey("Cart")]
        public required int CartId { get; set; }
        public Cart? Cart { get; set; }

        [Required]
        [ForeignKey("Product")]
        public required int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public required int Quantity { get; set; }
        
        public float ItemPrice { get; set; }
    }
}
