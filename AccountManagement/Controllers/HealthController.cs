using Microsoft.AspNetCore.Mvc;

namespace AccountManagement.Controllers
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
