using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StoreFlow.API.Models
{
    public class Sale
    {
        // Primary key - Id of sale
        public int Id { get; set; }

        // Date and time of sale
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        // Payment method - Cash, Debit Card, Credit Card, Gift Card
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

        // Checkout type - Staff checkout, Self-checkout
        public CheckoutType CheckoutType { get; set; } = CheckoutType.Staff;


        // Foreign key to Employee - Identifies who completed the sale
        // Nullable because Self-checkout does not require a cashier
        public int? CashierId { get; set; }

        // Navigation property - Employee who completed the sale
        public Employee? Cashier { get; set; }


        // Subtotal - Original price of all products before discounts and taxes
        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        // Total amount saved from discounts on all products
        [Column(TypeName = "decimal(10,2)")]
        public decimal DiscountTotal { get; set; }

        // Total tax amount calculated after discounts
        [Column(TypeName = "decimal(10,2)")]
        public decimal TaxTotal { get; set; }

        // Final amount paid - Subtotal minus discounts plus taxes
        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }


        // Cash received from customer
        [Column(TypeName = "decimal(10,2)")]
        public decimal? CashReceived { get; set; }

        // Change returned to customer
        [Column(TypeName = "decimal(10,2)")]
        public decimal? ChangeDue { get; set; }


        // Navigation property
        // 1 sale can contain many sale items (products purchased)
        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
