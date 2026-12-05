
using Application.DTOs.Cart;
using Application.Interfasces;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EC_Web.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController (ICartService cartService)
        {
            _cartService = cartService;
        }
        [HttpGet("{userId}")]
        public async Task <ActionResult<CartDto>> GetCart (int userId)
        {
            var cart = await _cartService.GetCartDtoAsync(userId);
            if (cart is null) return NotFound();
            return Ok(cart);
        }

        [HttpPost("{userId}/items")]
        public async Task<ActionResult<CartItemDto>> Create (int userId , CreateCartItemDto dto)
        {
            try
            {
                var items = await _cartService.CreateAsync(userId, dto);
                return Ok(items);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{userId}/items/{cartItemId}")]

        public async Task<IActionResult> Update (int userId, UpdateCartItemDto dto, int cartItemId)
        {
            try
            {
                var cart = await _cartService.UpdateAsync(userId, dto, cartItemId);
                if (!cart) return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{userId}/items/{cartItemId}")]
        public async Task<IActionResult> Delete (int userId , int cartItemId)
        {
            var cart = await _cartService.DeleteAsync(userId, cartItemId);
            if (!cart) return NotFound();
            return NoContent();

        }

    }
}
