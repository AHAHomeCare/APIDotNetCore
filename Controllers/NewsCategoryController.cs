using System.ComponentModel.DataAnnotations;
using ESAPAPI.Data;
using ESAPAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESAPAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Route("api/v1/[controller]/[action]")]
    public class NewsCategoryController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var categories = await context.NewsCategories.AsNoTracking()
                .OrderByDescending(category => category.UpdatedAt ?? category.CreatedAt)
                .ThenByDescending(category => category.Id)
                .Select(category => new NewsCategoryResponse(category.Id, category.Name, category.Description, category.CreatedAt, category.UpdatedAt))
                .ToListAsync(cancellationToken);

            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateNewsCategoryRequest request, CancellationToken cancellationToken)
        {
            var category = new NewsCategory
            {
                CreatedAt = DateTimeOffset.UtcNow,
                Name = request.Name.Trim(),
                Description = request.Description
            };

            context.NewsCategories.Add(category);
            await context.SaveChangesAsync(cancellationToken);

            return StatusCode(StatusCodes.Status201Created,
                new NewsCategoryResponse(category.Id, category.Name, category.Description, category.CreatedAt, category.UpdatedAt));
        }

        public sealed class CreateNewsCategoryRequest
        {
            [Required, MaxLength(100)]
            public string Name { get; init; } = "";

            [MaxLength(500)]
            public string? Description { get; init; }
        }

        public sealed record NewsCategoryResponse(int Id, string Name, string? Description, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt);
    }
}
