using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Order.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        [HttpPost("add-to-cart")]
        public Task<IActionResult> AddToCart()
        {
            return Task.FromResult<IActionResult>(Ok("Item added to cart successfully"));
        }
    }
}
