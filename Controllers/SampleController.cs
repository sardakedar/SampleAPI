using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SampleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SampleController : ControllerBase
    {
        [HttpGet("v0",Name = "GetHello")]      
        public IActionResult GetHello()
        {
            // Enforces plain text without any JSON wrappers
           // Response.Headers.Append("Access-Control-Allow-Origin", "*");
            return Content("hello World", "text/plain");
        }

        [HttpGet("v1",Name = "Hello")]
        public IActionResult GetHello1()
        {
           // Response.Headers.Append("Access-Control-Allow-Origin", "*");
            // Enforces plain text without any JSON wrappers
            return Content("hello World1", "text/plain");
        }
    }
}
