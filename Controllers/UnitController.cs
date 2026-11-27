using Microsoft.AspNetCore.Mvc;

namespace ESAPAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class UnitController(IConfiguration configuration) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInfo()
        {
            var name = configuration["Unit:Name"];
            if (string.IsNullOrWhiteSpace(name))
            {
                return NotFound(new { status = 404, message = "Unit information is unavailable" });
            }

            return Ok(new { status = 200, data = new { name } });
        }
    }
}
