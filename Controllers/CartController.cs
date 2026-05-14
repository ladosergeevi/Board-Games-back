using Board_Games.Common;
using Board_Games.DTO_s.CartDto;
using Board_Games.Services.Cart_Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Board_Games.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET api/cart
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                var userId = GetUserId();
                var cart = await _cartService.GetCartAsync(userId);
                return Ok(ApiResponseExtensions.Success(cart));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        // POST api/cart/items
        [HttpPost("items")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddItem([FromBody] CartItemAddDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var userId = GetUserId();
                var cart = await _cartService.AddItemAsync(userId, dto);
                return Ok(ApiResponseExtensions.Success(cart, "Item added to cart"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseExtensions.Fail(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        // PUT api/cart/items/{cartItemId}
        [HttpPut("items/{cartItemId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateItem(int cartItemId, [FromBody] CartItemUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var userId = GetUserId();
                var cart = await _cartService.UpdateItemAsync(userId, cartItemId, dto);
                return Ok(ApiResponseExtensions.Success(cart, "Item updated"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseExtensions.Fail(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        // DELETE api/cart/items/{cartItemId}
        [HttpDelete("items/{cartItemId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            try
            {
                var userId = GetUserId();
                var cart = await _cartService.RemoveItemAsync(userId, cartItemId);
                return Ok(ApiResponseExtensions.Success(cart, "Item removed from cart"));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponseExtensions.Fail(ex.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        // DELETE api/cart
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                var userId = GetUserId();
                await _cartService.ClearCartAsync(userId);
                return Ok(ApiResponseExtensions.Success(null, "Cart cleared"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred", new List<string> { ex.Message }));
            }
        }

        // ---------- helper ----------
        private int GetUserId()
        {
            var claim = User.FindFirstValue("userId")
                ?? throw new UnauthorizedAccessException("User not authenticated");
            return int.Parse(claim);
        }
    }
}
