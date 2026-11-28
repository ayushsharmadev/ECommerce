using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/wishlist")]
    public class WishlistController
    : ControllerBase
    {
        private readonly IWishlistService
            _wishlistService;

        public WishlistController(
            IWishlistService wishlistService)
        {
            _wishlistService =
                wishlistService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId =
                long.Parse(
                    User.FindFirstValue(
                        ClaimTypes
                            .NameIdentifier)!);

            return Ok(
                await _wishlistService
                    .GetAsync(userId));
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult>
            Add(long productId)
        {
            var userId =
                long.Parse(
                    User.FindFirstValue(
                        ClaimTypes
                            .NameIdentifier)!);

            await _wishlistService
                .AddAsync(
                    userId,
                    productId);

            return Ok();
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult>
            Remove(long productId)
        {
            var userId =
                long.Parse(
                    User.FindFirstValue(
                        ClaimTypes
                            .NameIdentifier)!);

            await _wishlistService
                .RemoveAsync(
                    userId,
                    productId);

            return NoContent();
        }
    }
}
