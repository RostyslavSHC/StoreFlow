namespace StoreFlow.Models
{
    public class Sale
    {
        // Primary key - Id of sale
        public int Id { get; set; } // Primary key - Id of sale

        // Date and time of sale
        public DateTime SaleDate { get; set; }

        // Payment method - Cash, Debit Card, Credit Card, Gift Card
        public PaymentMethod PaymentMethod { get; set; }

        // Checkout type - Staff checkout, Self-checkout
        public CheckoutType CheckoutType { get; set; }

        // Foreign key to Employee - Identifies who completed the sale
        // Nullable because Self-checkout does not require a cashier
        public int? CashierId { get; set; }

        // Navigation property - Employee who completed the sale
        public Employee? Cashier { get; set; }

        // Subtotal - Original price of all products before discounts and taxes
        public decimal Subtotal { get; set; }

        // Total amount saved from discounts on all products
        public decimal DiscountTotal { get; set; }

        // Total tax amount calculated after discounts
        public decimal TaxTotal { get; set; }

        // Final amount paid - Subtotal minus discounts plus taxes
        public decimal Total { get; set; }

        // How much cash the customer gives
        public decimal? CashReceived { get; set; }

        // Given cash - final price
        public decimal? ChangeDue { get; set; }



        // Navigation property
        // 1 sale can contain many sale items (products purchased)
        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
