using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StoreFlow.API.Models
{
    public class SaleItem
    {
        // Primary key - Id of the sale item
        public int Id { get; set; }

        // Foreign key to Sale - Store SaleId to create relationship between SaleItem and Sale
        public int SaleId { get; set; }

        // Navigation property
        // Each sale item belongs to 1 sale, and each sale can contain many sale items
        [JsonIgnore] // JsonIgnore prevents JSON loop between Sale and SaleItems when returning API data
        public Sale? Sale { get; set; }

        // Foreign key to Product - Store ProductId to identify which product was sold
        public int ProductId { get; set; }

        // Navigation property
        // Each sale item references 1 product, and each product can appear in many sale items
        public Product? Product { get; set; }

        // Product name at time of sale - Keeps old receipts correct if product is renamed
        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;



        // Quantity of the product purchased - Must be at least 1
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        // Price of 1 product at the time of sale - Saved so future price changes do not affect old sales
        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        // Total discount amount for this sale item - How much the customer saved on this product
        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountAmount { get; set; }

        // Final price for this sale item after discounts, before taxes
        // LineTotal = (UnitPrice * Quantity) - DiscountAmount
        [Column(TypeName = "decimal(10,2)")]
        public decimal LineTotal { get; set; }
    }
}
