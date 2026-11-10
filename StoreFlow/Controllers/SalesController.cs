using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StoreFlow.Models;
using System.Net.Http.Json;

namespace StoreFlow.Controllers
{
    public class SalesController : Controller
    {
        private readonly HttpClient _httpClient;

        // Constructor - Get HttpClient using Dependency Injection
        public SalesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5125/");
        }

        // GET: SALES
        public async Task<IActionResult> Index()
        {
            var sales = await _httpClient
                .GetFromJsonAsync<List<Sale>>("api/Sales");

            return View(sales);
        }

        // GET: SALES/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var response = await _httpClient.GetAsync($"api/Sales/{id}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            response.EnsureSuccessStatusCode();

            var sale = await response.Content.ReadFromJsonAsync<Sale>();

            if (sale == null)
            {
                return NotFound();
            }

            return View(sale);
        }

        // GET: SALES/Create
        /*
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            return View(new CheckoutRequest());
        }
        */
        /*
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();

            var checkout = new CheckoutRequest
            {
                CheckoutType = CheckoutType.SelfCheckout
            };

            // Add one empty item for the checkout form
            checkout.SaleItems.Add(new CheckoutItemRequest
            {
                Quantity = 1
            });

            return View(checkout);
        }
        */

        // POST: SALES/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CheckoutRequest checkout)
        {
            if (ModelState.IsValid)
            {
                var response = await _httpClient
                    .PostAsJsonAsync("api/Sales", checkout);

                if (response.IsSuccessStatusCode)
                {
                    var sale = await response.Content.ReadFromJsonAsync<Sale>();

                    if (sale != null)
                    {
                        return RedirectToAction(nameof(Details), new { id = sale.Id });
                    }

                    return RedirectToAction(nameof(Index));
                }

                if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", error);
                }
                else
                {
                    ModelState.AddModelError("", "Unable to complete sale.");
                }
            }

            await LoadDropdowns();

            // Return to the correct checkout page when there is an error
            if (checkout.CheckoutType == CheckoutType.Staff)
            {
                return View("StaffCheckout", checkout);
            }

            return View("SelfCheckout", checkout);
        }










        // GET: Sales/StaffCheckout
        public async Task<IActionResult> StaffCheckout()
        {
            await LoadDropdowns();

            var checkout = new CheckoutRequest
            {
                CheckoutType = CheckoutType.Staff
            };

            checkout.SaleItems.Add(new CheckoutItemRequest
            {
                Quantity = 1
            });

            return View(checkout);
        }

        // GET: Sales/SelfCheckout
        public async Task<IActionResult> SelfCheckout()
        {
            await LoadDropdowns();

            var checkout = new CheckoutRequest
            {
                CheckoutType = CheckoutType.SelfCheckout,
                PaymentMethod = PaymentMethod.DebitCard
            };

            checkout.SaleItems.Add(new CheckoutItemRequest
            {
                Quantity = 1
            });

            return View(checkout);
        }
















        // GET: Sales/CheckPromotion?code=SAVE10
        [HttpGet]
        public async Task<IActionResult> CheckPromotion(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest("Enter a promotion code.");
            }

            var response = await _httpClient.GetAsync(
                $"api/Promotions/{Uri.EscapeDataString(code.Trim())}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound("Invalid or inactive promotion code.");
            }

            var promotion = await response.Content.ReadFromJsonAsync<object>();

            return Json(promotion);
        }
















        // Load products and employees for checkout dropdowns
        private async Task LoadDropdowns()
        {
            // Get products from API
            var products = await _httpClient
                .GetFromJsonAsync<List<Product>>("api/Products");

            ViewData["ProductId"] = new SelectList(products ?? new List<Product>(),"Id","Name");

            // Product prices for the customer display
            ViewBag.ProductPrices = (products ?? new List<Product>())
                .ToDictionary(p => p.Id, p => p.Price);


            // Product tax rates for the customer display
            ViewBag.ProductTaxRates = (products ?? new List<Product>())
                .ToDictionary(p => p.Id, p => p.TaxRate);


            // Products for searching by name, SKU, or barcode
            ViewBag.ProductSearch = products ?? new List<Product>();

            // Get active employees from API
            var employees = await _httpClient
                .GetFromJsonAsync<List<Employee>>("api/Employees");

            ViewData["CashierId"] = new SelectList((employees ?? new List<Employee>())
                    .Where(e => e.IsActive)
                    .Select(e => new
                    {
                        e.Id, Name = e.FirstName + " " + e.LastName}), "Id", "Name");
        }

    }
}
