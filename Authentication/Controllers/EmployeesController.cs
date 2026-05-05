using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        [HttpGet("employee-profile")]
        public Task<IActionResult> EmployeeProfile()
        {
            return Task.FromResult<IActionResult>(Ok("Employee Profile Data Return Suceessful."));
        }
    }
}
