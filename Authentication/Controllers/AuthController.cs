using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("signin")]
        public Task<IActionResult> Login()
        {
            return Task.FromResult<IActionResult>(Ok("Login successful"));
        }
    }
}
