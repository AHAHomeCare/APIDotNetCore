using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace ESAPAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Route("api/v1/[controller]/[action]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public IActionResult today() =>
            Ok(new { message = "Welcome", version = "1.0" });

        [HttpGet]
        public IActionResult tomorrow() =>
            Ok(new { message = "Welcome tomorrow", version = "1.0" });

        [HttpPost]
        public IActionResult nextday() =>
            Ok(new { message = "Welcome nextday", version = "1.0" });

        [HttpPost]
        public IActionResult newscategory([FromBody] NewsCategoryRequest request) =>
            Ok(new { message = $"Welcome nextday{request.Key.Trim()}", version = "1.0" });

        public sealed class NewsCategoryRequest
        {
            [Required]
            public string Key { get; init; } = "";
        }
    }
}
