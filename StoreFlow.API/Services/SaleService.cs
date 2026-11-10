
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public class SaleService : ISaleService
    {
        private readonly AppDbContext _context;
        private readonly IPromotionService _promotionService;

        // Constructor - Get AppDbContext using Dependency Injection
        public SaleService(AppDbContext context, IPromotionService promotionService)
        {
            _context = context;
            _promotionService = promotionService;
        }

        // Get all sales from database
        public async Task<List<Sale>> GetAllAsync()
        {
            return await _context.Sales
                .Include(s => s.Cashier)
                .ToListAsync();
        }

        // Get sale by Id, including purchased products and cashier
        public async Task<Sale?> GetByIdAsync(int id)
        {
            return await _context.Sales
                .Include(s => s.Cashier)
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // Create a new sale and update product stock
        public async Task<Sale> CreateAsync(CheckoutRequest sale)
        {
            // Check if the sale contains any products
            if (sale.SaleItems == null || !sale.SaleItems.Any())
            {
                throw new InvalidOperationException("Sale must contain at least one product.");
            }

            // Check if payment and checkout types are valid
            if (!Enum.IsDefined(sale.PaymentMethod) || !Enum.IsDefined(sale.CheckoutType))
            {
                throw new InvalidOperationException("Invalid payment or checkout type.");
            }

            // Check cashier information
            if (sale.CheckoutType == CheckoutType.Staff)
            {
                if (sale.CashierId == null)
                {
                    throw new InvalidOperationException("Select a cashier.");
                }

                bool cashierExists = await _context.Employees
                    .AnyAsync(e => e.Id == sale.CashierId && e.IsActive);

                if (!cashierExists)
                {
                    throw new InvalidOperationException("Cashier does not exist or is inactive.");
                }
            }
            else
            {
                sale.CashierId = null;
            }

            // Prevent adding the same product twice in one sale
            if (sale.SaleItems.Select(si => si.ProductId).Distinct().Count() != sale.SaleItems.Count)
            {
                throw new InvalidOperationException("Duplicate products in the sale.");
            }




            // Find promotion code if one was entered
            Promotion? promotion = null;

            if (!string.IsNullOrWhiteSpace(sale.PromotionCode))
            {
                promotion = await _promotionService.GetByCodeAsync(sale.PromotionCode);

                if (promotion == null)
                {
                    throw new InvalidOperationException("Invalid or inactive promotion code.");
                }
            }

        






            // Create a database transaction to save everything together
            await using var transaction = await _context.Database
                .BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            decimal subtotal = 0;
            decimal discountTotal = 0;
            bool promotionProductFound = false;

            // Remember the tax rate of each purchased product
            Dictionary<int, decimal> taxRates = new Dictionary<int, decimal>();







            // Check promotion details
            if (promotion != null)
            {
                if (!Enum.IsDefined(promotion.DiscountType) ||
                    promotion.Value <= 0)
                {
                    throw new InvalidOperationException("Invalid promotion.");
                }

                if (promotion.DiscountType == DiscountType.Percentage ||
                    promotion.DiscountType == DiscountType.ProductPercentage)
                {
                    if (promotion.Value > 100)
                    {
                        throw new InvalidOperationException("Discount cannot exceed 100%.");
                    }
                }

                if (promotion.DiscountType == DiscountType.ProductPercentage &&
                    promotion.ProductId == null)
                {
                    throw new InvalidOperationException("Promotion has no product assigned.");
                }
            }







            // Create a new sale so the client cannot set prices or totals
            var newSale = new Sale
            {
                SaleDate = DateTime.UtcNow,
                PaymentMethod = sale.PaymentMethod,
                CheckoutType = sale.CheckoutType,
                CashierId = sale.CashierId
            };

            // Go through each product in the sale
            foreach (var item in sale.SaleItems)
            {
                // Quantity must be at least 1
                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException("Invalid product quantity.");
                }

                // Find product in database
                var product = await _context.Products.FindAsync(item.ProductId);

                if (product == null)
                {
                    throw new InvalidOperationException("Product does not exist.");
                }

                // Check if there is enough stock
                if (product.StockQuantity < item.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Not enough stock for {product.Name}.");
                }

                // Calculate price using the database price
                decimal lineTotal = product.Price * item.Quantity;
                decimal itemDiscount = 0;

                // Remember this product's tax rate
                taxRates[product.Id] = product.TaxRate;

                subtotal += lineTotal;

                // Apply product-specific percentage discount
                if (promotion != null &&
                    promotion.DiscountType == DiscountType.ProductPercentage &&
                    promotion.ProductId == product.Id)
                {
                    itemDiscount = Math.Round(
                        lineTotal * promotion.Value / 100,
                        2,
                        MidpointRounding.AwayFromZero);

                    discountTotal += itemDiscount;
                    promotionProductFound = true;
                }

                // Save the purchased product information
                newSale.SaleItems.Add(new SaleItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    DiscountAmount = itemDiscount,
                    LineTotal = lineTotal - itemDiscount
                });

                // Reduce inventory after the sale
                product.StockQuantity -= item.Quantity;
            }







            // Apply sale-wide discounts
            if (promotion != null)
            {
                if (promotion.DiscountType == DiscountType.Percentage)
                {
                    discountTotal = Math.Round(
                        subtotal * promotion.Value / 100,
                        2,
                        MidpointRounding.AwayFromZero);
                }
                else if (promotion.DiscountType == DiscountType.FixedAmount)
                {
                    discountTotal = Math.Min(promotion.Value, subtotal);
                }
                else if (promotion.DiscountType == DiscountType.ProductPercentage &&
                         !promotionProductFound)
                {
                    throw new InvalidOperationException(
                        "This promotion does not apply to the selected products.");
                }
            }


            // Calculate tax after discounts
            decimal taxTotal = 0;

            foreach (var saleItem in newSale.SaleItems)
            {
                decimal taxableAmount = saleItem.LineTotal;

                // Share sale-wide discounts between purchased products
                if (promotion != null &&
                    (promotion.DiscountType == DiscountType.Percentage ||
                     promotion.DiscountType == DiscountType.FixedAmount) &&
                    subtotal > 0)
                {
                    decimal itemDiscount = saleItem.LineTotal / subtotal * discountTotal;
                    taxableAmount -= itemDiscount;
                }

                // Calculate tax using the product's tax rate
                decimal taxRate = taxRates[saleItem.ProductId];

                decimal itemTax = Math.Round(
                    taxableAmount * taxRate / 100,
                    2,
                    MidpointRounding.AwayFromZero);

                taxTotal += itemTax;
            }

            // Final total includes discounts and tax
            decimal finalTotal = subtotal - discountTotal + taxTotal;























            // Check payment method using the final total
            if (sale.PaymentMethod == PaymentMethod.Cash)
            {
                // Cash is only available for Staff checkout
                if (sale.CheckoutType == CheckoutType.SelfCheckout)
                {
                    throw new InvalidOperationException("Cash is not available for Self-Checkout.");
                }

                // Make sure customer gave enough cash
                if (sale.CashReceived == null || sale.CashReceived < finalTotal)
                {
                    throw new InvalidOperationException("Not enough cash received.");
                }
            }
            else if (sale.PaymentMethod == PaymentMethod.DebitCard ||
                     sale.PaymentMethod == PaymentMethod.CreditCard)
            {
                // Simulated card payment - Test codes only
                if (sale.TestCardCode != "TEST1234")
                {
                    throw new InvalidOperationException("Invalid test card code.");
                }
            }
            else if (sale.PaymentMethod == PaymentMethod.GiftCard)
            {
                // Gift card payments will be implemented later
                throw new InvalidOperationException("Gift card payments are not available yet.");
            }

            // Calculate sale totals
            newSale.Subtotal = subtotal;
            newSale.DiscountTotal = discountTotal;
            newSale.TaxTotal = taxTotal;
            newSale.Total = finalTotal;


            // Calculate cash received and change
            if (sale.PaymentMethod == PaymentMethod.Cash)
            {
                newSale.CashReceived = sale.CashReceived;
                newSale.ChangeDue = sale.CashReceived.Value - newSale.Total;
            }

            // Save sale, sale items, and updated inventory
            _context.Sales.Add(newSale);
            await _context.SaveChangesAsync();

            // Complete the database transaction
            await transaction.CommitAsync();

            return newSale;
        }
    }
}
