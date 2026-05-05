using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Product.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [HttpGet("get-categories")]
        public Task<IActionResult> GetCategories()
        {
            return Task.FromResult<IActionResult>(Ok("Category data return successful"));
        }
    }
}
