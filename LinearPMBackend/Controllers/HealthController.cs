using Microsoft.AspNetCore.Mvc;

namespace LinearPMBackend.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { status = "ok", message = "Backend API is running" });
        }
    }
}



