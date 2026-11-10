using Microsoft.AspNetCore.Mvc;
using StoreFlow.API.Services;

namespace StoreFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromotionsController : ControllerBase
    {


        private readonly IPromotionService _promotionService;

        public PromotionsController(IPromotionService promotionService)
        {
            _promotionService = promotionService;
        }

        // GET: api/Promotions/SAVE10
        [HttpGet("{code}")]
        public async Task<IActionResult> GetByCode(string code)
        {
            var promotion = await _promotionService.GetByCodeAsync(code);

            if (promotion == null)
            {
                return NotFound("Invalid or inactive promotion code.");
            }

            return Ok(new
            {
                promotion.Code,
                promotion.DiscountType,
                promotion.Value,
                promotion.ProductId
            });

        }
    }
}
