using ESAPAPI.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ESAPAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Route("api/v1/[controller]/[action]")]
    public class UnitController(IConfiguration configuration) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInfo()
        {
            var name = configuration["Unit:Name"];
            if (string.IsNullOrWhiteSpace(name))
            {
                return NotFound(new ApiErrorDetail("unit_information_unavailable", "Unit information is unavailable"));
            }

            return Ok(new { name });
        }
    }
}
