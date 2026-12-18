using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public ActionResult Get()
        {
            return Ok(new { status = "Healthy" });
        }
    }
}
