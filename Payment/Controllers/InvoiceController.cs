using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Payment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        [HttpGet("get-invoices")]
        public Task<IActionResult> GetInvoices()
        {
            return Task.FromResult<IActionResult>(Ok("Invoice data return successful"));
        }
    }
}
