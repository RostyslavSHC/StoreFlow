using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Services;

namespace StoreFlow.API.Controllers
{
    /* SHOPPING CART ACTIONS Controller
     * Check Out Process (Online & Walk-In)
     *  - Walk-In orders are set to the 'Walk In User' and order status is set to 'Delivered' immediately
     *  - Can print receipt of the order details page
     * Coupon and Discount code application logic
     *  - By default best discounts/deals are applied 
     *  - Will be overridden by user entered coupons
     *  - Can only apply one kind of discount (no doubling up)
     */
    [Authorize]
    [ApiController]
    [Route("api/shoppingcarts")]
    public class PosShoppingCartActionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PosCustomerContextHelper _customerHelper;

        public PosShoppingCartActionsController(AppDbContext context, PosCustomerContextHelper customerHelper)
        {
            _context = context;
            _customerHelper = customerHelper;
        }

        [HttpPost("apply-coupon")]
        public async Task<IActionResult> ApplyCoupon([FromQuery] string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return BadRequest("Coupon code is required.");
            var normalized = code.Trim().ToUpperInvariant();

            var coupon = await _context.Coupons.FirstOrDefaultAsync(c =>
                c.IsActive && c.Code.ToUpper() == normalized && c.ExpiresAt >= DateTime.UtcNow);
            if (coupon == null) return BadRequest("Invalid or expired coupon code.");

            var cust = await _customerHelper.ResolveExistingCustomerAsync();
            if (cust == null) return BadRequest("Customer profile not found.");

            var cart = await _context.ShoppingCarts
                .Include(c => c.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == cust.CustomerId);
            if (cart == null || !cart.Items.Any()) return BadRequest("Your cart is empty.");

            int matched = 0;
            foreach (var item in cart.Items)
            {
                bool eligible = (coupon.ProductId == null && coupon.CategoryId == null)
                    || (coupon.ProductId.HasValue && item.ProductId == coupon.ProductId.Value)
                    || (coupon.CategoryId.HasValue && item.Product?.CategoryId == coupon.CategoryId.Value);

                if (!eligible) continue;
                matched++;
                var lineGross = item.Quantity * item.UnitPrice;
                item.CouponCode = coupon.Code;
                item.DiscountAmount = coupon.DiscountType.Equals("Percent", StringComparison.OrdinalIgnoreCase)
                    ? Math.Round(lineGross * (coupon.DiscountValue / 100m), 2)
                    : Math.Min(lineGross, coupon.DiscountValue);
            }

            if (matched == 0) return BadRequest("Coupon does not apply to any items in your cart.");
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout()
        {
            var cust = await _customerHelper.ResolveExistingCustomerAsync();
            if (cust == null) return BadRequest("Customer profile not found.");

            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.CustomerId == cust.CustomerId);
            if (cart == null || !cart.Items.Any()) return BadRequest("Your cart is empty.");

            decimal subTotal = cart.Items.Sum(i => (i.Quantity * i.UnitPrice) - i.DiscountAmount);
            decimal tax      = Math.Round(subTotal * 0.13m, 2);

            var order = new OrderEntity
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(1000, 9999)}",
                CustomerId  = cust.CustomerId,
                OrderDate   = DateTime.UtcNow,
                SubTotal    = subTotal,
                TaxAmount   = tax,
                TotalAmount = subTotal + tax,
                Status      = "Pending"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart.Items)
            {
                _context.OrderItems.Add(new OrderItemEntity
                {
                    OrderId        = order.OrderId,
                    ProductId      = item.ProductId,
                    Quantity       = item.Quantity,
                    UnitPrice      = item.UnitPrice,
                    CouponCode     = item.CouponCode,
                    DiscountAmount = item.DiscountAmount
                });
            }

            cust.LoyaltyPoints += (int)Math.Floor(subTotal);
            _context.ShoppingCartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();

            return Ok(new { order.OrderId, order.OrderNumber });
        }

                [Authorize(Roles = "Admin")]
        [HttpPost("walkin-checkout")]
        public async Task<IActionResult> WalkInCheckout()
        {
            var adminCust = await _customerHelper.ResolveExistingCustomerAsync();
            if (adminCust == null) return BadRequest("Cashier profile not found.");

            var cart = await _context.ShoppingCarts
                .Include(c => c.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == adminCust.CustomerId);
            if (cart == null || !cart.Items.Any()) return BadRequest("Your register cart is empty.");

            foreach (var item in cart.Items)
            {
                var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                if (inv != null && (inv.OnHand - inv.OnHold) < item.Quantity)
                    return BadRequest($"Insufficient stock at counter for '{item.Product?.Name}' (Available: {inv.OnHand - inv.OnHold}).");
            }

            var walkInCust = await _context.Customers.FirstOrDefaultAsync(c => c.Email == "walkin@pos.local");
            if (walkInCust == null)
            {
                walkInCust = new CustomerEntity
                {
                    FirstName     = "Walk-In",
                    LastName      = "Guest",
                    Email         = "walkin@pos.local",
                    Phone         = "905-555-0199",
                    Address       = "In-Store Counter",
                    LoyaltyPoints = 0
                };
                _context.Customers.Add(walkInCust);
                await _context.SaveChangesAsync();
            }

            decimal subTotal = cart.Items.Sum(i => (i.Quantity * i.UnitPrice) - i.DiscountAmount);
            decimal tax      = Math.Round(subTotal * 0.13m, 2);

            var order = new OrderEntity
            {
                OrderNumber = $"POS-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(1000, 9999)}",
                CustomerId  = walkInCust.CustomerId,
                OrderDate   = DateTime.UtcNow,
                SubTotal    = subTotal,
                TaxAmount   = tax,
                TotalAmount = subTotal + tax,
                Status      = "Delivered"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cart.Items)
            {
                _context.OrderItems.Add(new OrderItemEntity
                {
                    OrderId        = order.OrderId,
                    ProductId      = item.ProductId,
                    Quantity       = item.Quantity,
                    UnitPrice      = item.UnitPrice,
                    CouponCode     = item.CouponCode,
                    DiscountAmount = item.DiscountAmount
                });

                var inv = await _context.Inventory.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                if (inv != null)
                {
                    inv.OnHand      = Math.Max(0, inv.OnHand - item.Quantity);
                    inv.LastUpdated = DateTime.UtcNow;
                }
            }

            _context.ShoppingCartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();

            return Ok(new { order.OrderId, order.OrderNumber });
        }

    }
}

