using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController:ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("API Gateway is running");
    }
}
