namespace StoreFlow.Models
{
    public class SaleItem
    {
        // Primary key - Id of the sale item
        public int Id { get; set; }

        // Foreign key to Sale - Store SaleId to create relationship between SaleItem and Sale
        public int SaleId { get; set; }

        // Foreign key to Product - Store ProductId to identify which product was sold
        public int ProductId { get; set; }

        // Product name saved at the time of sale
        public string ProductName { get; set; } = string.Empty;

        // Quantity of the product purchased
        public int Quantity { get; set; }

        // Price of 1 product at the time of sale
        public decimal UnitPrice { get; set; }

        // Total discount amount for this sale item - How much the customer saved on this product
        public decimal DiscountAmount { get; set; }

        // Final price for this sale item after discounts, before taxes
        // LineTotal = (UnitPrice * Quantity) - DiscountAmount
        public decimal LineTotal { get; set; }
    }
}
