using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace fallbackwithretry.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExternalServiceController : ControllerBase
    {
        private readonly IExternalService _service;
        private readonly ILogger<ExternalServiceController> _logger;

        public ExternalServiceController(IExternalService service)
        {
            _service = service;
        }

        [Route("message")]
        [HttpGet]
        public async Task<IActionResult> GetMessage()
        {
            try
            {
                var res = await _service.GetMessageAsync();

                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
