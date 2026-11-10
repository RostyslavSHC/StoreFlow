using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreFlow.API.Models
{
    public class Promotion
    {
        public int Id { get; set; }

        // Code entered during checkout
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        // Type of discount
        public DiscountType DiscountType { get; set; }

        // Percentage or fixed amount
        [Range(typeof(decimal), "0.01", "99999999.99")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Value { get; set; }

        // Product Id for product-specific discounts
        public int? ProductId { get; set; }

        // Is this promotion can be used?
        public bool IsActive { get; set; } = true;
    }
}
