using Microsoft.AspNetCore.Mvc;

namespace retry.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
       private readonly IService _service;
       private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger,IService service)
        {
            _logger = logger;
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
