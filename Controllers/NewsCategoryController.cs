using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ESAPAPI.Data;
using ESAPAPI.Models;

namespace ESAPAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class NewsCategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NewsCategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: NewsCategory/GetAll
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.NewsCategories
                .AsNoTracking()
                .ToListAsync();

            return Ok(new
            {
                status = 200,
                data = data
            });
        }

        // POST: NewsCategory/Create
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] NewsCategory model)
        {
            _context.NewsCategories.Add(model);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                status = 200,
                message = "Insert Success",
                data = model
            });
        }
    }
}