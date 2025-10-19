using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace testRetry.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestRetryController : ControllerBase
    {
        private static int _attempt = 0;
        [HttpGet(Name = "test")]
        public async Task<IActionResult> Test()
            {

            _attempt++;

            Console.WriteLine($"TestRetry1 endpoint called - attempt {_attempt}");

            // Fail the first 2 attempts, succeed on the 3rd
            if (_attempt > 1)
            {
                return StatusCode(500, $"Simulated failure on attempt {_attempt}");
            }

            return Ok($"✅ Success on attempt {_attempt}");
        }
    }
}
