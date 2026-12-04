using System.ComponentModel.DataAnnotations;
using ESAPAPI.Data;
using ESAPAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESAPAPI.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[Route("api/v1/[controller]/[action]")]
public sealed class NewsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var news = await context.News.AsNoTracking()
            .OrderByDescending(item => item.UpdatedAt ?? item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .Select(item => new NewsResponse(item.Id, item.Name, item.Description, item.Content, item.CreatedAt, item.UpdatedAt))
            .ToListAsync(cancellationToken);
        return Ok(news);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateNewsRequest request, CancellationToken cancellationToken)
    {
        var news = new News
        {
            CreatedAt = DateTimeOffset.UtcNow,
            Name = request.Name.Trim(),
            Description = request.Description,
            Content = request.Content
        };

        context.News.Add(news);
        await context.SaveChangesAsync(cancellationToken);
        return StatusCode(StatusCodes.Status201Created,
            new NewsResponse(news.Id, news.Name, news.Description, news.Content, news.CreatedAt, news.UpdatedAt));
    }

    public sealed class CreateNewsRequest
    {
        [Required, MaxLength(100)]
        public string Name { get; init; } = "";

        [MaxLength(500)]
        public string? Description { get; init; }

        [MaxLength(5000)]
        public string? Content { get; init; }
    }

    public sealed record NewsResponse(int Id, string Name, string? Description, string? Content, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt);
}
