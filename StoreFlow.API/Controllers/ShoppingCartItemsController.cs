using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/shoppingcartitems")]
    public class ShoppingCartItemsController : ControllerBase
    {
        private readonly IShoppingCartItemService _service;

        public ShoppingCartItemsController(IShoppingCartItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ShoppingCartItemDto>>> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{shoppingCartItemId}")]
        public async Task<ActionResult<ShoppingCartItemDto>> GetById(int shoppingCartItemId)
            => Ok(await _service.GetByIdAsync(shoppingCartItemId));

        [HttpPost]
        public async Task<ActionResult<ShoppingCartItemDto>> Create([FromBody] CreateShoppingCartItemDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { shoppingCartItemId = created.ShoppingCartItemId }, created);
        }

        [HttpPut("{shoppingCartItemId}")]
        public async Task<ActionResult<ShoppingCartItemDto>> Update(int shoppingCartItemId, [FromBody] UpdateShoppingCartItemDto dto)
            => Ok(await _service.UpdateAsync(shoppingCartItemId, dto));

        [HttpDelete("{shoppingCartItemId}")]
        public async Task<IActionResult> Delete(int shoppingCartItemId)
        {
            await _service.DeleteAsync(shoppingCartItemId);
            return NoContent();
        }
    }
}
