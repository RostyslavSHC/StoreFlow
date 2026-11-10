using Microsoft.AspNetCore.Mvc;
using StoreFlow.API.Models;
using StoreFlow.API.Services;

namespace StoreFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        // Constructor - Get ISaleService using Dependency Injection
        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        // GET: api/Sales
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sale>>> GetSales()
        {
            return await _saleService.GetAllAsync();
        }

        // GET: api/Sales/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Sale>> GetSale(int id)
        {
            var sale = await _saleService.GetByIdAsync(id);

            if (sale == null)
            {
                return NotFound();
            }

            return sale;
        }

        // POST: api/Sales
        [HttpPost]
        public async Task<ActionResult<Sale>> PostSale(CheckoutRequest sale)
        {
            try
            {
                var created = await _saleService.CreateAsync(sale);

                return CreatedAtAction(nameof(GetSale), new { id = created.Id }, created);
            }

            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}
