using System.ComponentModel.DataAnnotations;

namespace StoreFlow.API.Models
{

    // Checkout information sent from MVC to API when customer makes a purchase
    // API uses this information to process sale, validate payment, and save transaction
    public class CheckoutRequest
    {
        public PaymentMethod PaymentMethod { get; set; } // Payment method selected at checkout
        public CheckoutType CheckoutType { get; set; } // Staff checkout or Self-checkout
        public int? CashierId { get; set; } // Employee Id - Optional for Self-checkout

        // Amount of cash received from customer
        [Range(typeof(decimal), "0", "99999999.99")]
        public decimal? CashReceived { get; set; }

        public string? TestCardCode { get; set; } // Test card code for simulated card payments


        // Promotion code we apply. Not mandatory
        [StringLength(50)]
        public string? PromotionCode { get; set; }

        public List<CheckoutItemRequest> SaleItems { get; set; } = new List<CheckoutItemRequest>(); // Products and quantities included in the sale
    }

    // 1 product and it's quantity
    public class CheckoutItemRequest
    {
        public int ProductId { get; set; } // Id of the product being purchased

        // Quantity purchased - Must be at least 1
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
