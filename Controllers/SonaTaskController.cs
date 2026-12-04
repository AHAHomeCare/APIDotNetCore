using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ESAPAPI.Contracts;
using ESAPAPI.Data;
using ESAPAPI.Models;

namespace ESAPAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    [Route("api/v1/[controller]/[action]")]
    public class SonaTaskController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SonaTaskController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.SonaTasks.AsNoTracking()
                .OrderByDescending(task => task.UpdatedAt ?? task.CreatedAt)
                .ThenByDescending(task => task.Id)
                .Select(task => new TaskResponse(task.Id, task.Name, task.Description, task.IsDone ? 1 : 0, task.CreatedAt, task.UpdatedAt))
                .ToListAsync();
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskByStatus(
            [FromQuery, Required, Range(0, 1)] int? status)
        {
            var completed = status == 1;

            var data = await _context.SonaTasks.AsNoTracking()
                .Where(task => task.IsDone == completed)
                .OrderByDescending(task => task.UpdatedAt ?? task.CreatedAt)
                .ThenByDescending(task => task.Id)
                .Select(task => new TaskResponse(task.Id, task.Name, task.Description, task.IsDone ? 1 : 0, task.CreatedAt, task.UpdatedAt))
                .ToListAsync();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatusTask([FromBody] UpdateTaskStatusRequest request)
        {
            var task = await _context.SonaTasks.FindAsync(request.Id);
            if (task is null)
            {
                return TaskNotFound();
            }

            task.IsDone = request.Status == 1;
            _context.Entry(task).Property(item => item.IsDone).IsModified = true;
            return await SaveTaskUpdate(task);
        }

        [Authorize]
        [RequireHttps]
        [HttpPost]
        public async Task<IActionResult> Update([FromBody] UpdateTaskRequest request)
        {
            var task = await _context.SonaTasks.FindAsync(request.Id);
            if (task is null)
            {
                return TaskNotFound();
            }

            task.Name = request.Name.Trim();
            task.Description = request.Description;
            _context.Entry(task).Property(item => item.Name).IsModified = true;
            _context.Entry(task).Property(item => item.Description).IsModified = true;
            return await SaveTaskUpdate(task);
        }

        [Authorize]
        [RequireHttps]
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] TaskIdRequest request)
        {
            var deleted = await _context.SonaTasks
                .Where(task => task.Id == request.Id)
                .ExecuteDeleteAsync();

            if (deleted == 0)
            {
                return TaskNotFound();
            }

            return Ok(ApiResponse.Succeeded(StatusCodes.Status200OK, null, "Task deleted."));
        }

        private async Task<IActionResult> SaveTaskUpdate(SonaTask task)
        {
            task.UpdatedAt = DateTimeOffset.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return TaskNotFound();
            }

            return Ok(TaskResponse.From(task));
        }

        private NotFoundObjectResult TaskNotFound() =>
            NotFound(new ApiErrorDetail("task_not_found", "Task not found"));

        [HttpPost]
        [HttpPost("~/SonaTask/Create")]
        [HttpPost("~/api/v1/SonaTask/Create")]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
        {
            var task = new SonaTask
            {
                CreatedAt = DateTimeOffset.UtcNow,
                Name = request.Name.Trim(),
                Description = request.Description
            };

            _context.SonaTasks.Add(task);
            await _context.SaveChangesAsync();

            return Ok(TaskResponse.From(task));
        }

        public class CreateTaskRequest
        {
            [Required, MaxLength(100)]
            public string Name { get; init; } = "";

            [MaxLength(500)]
            public string? Description { get; init; }
        }

        public sealed class UpdateTaskRequest : CreateTaskRequest
        {
            [Range(1, int.MaxValue)]
            public int Id { get; init; }
        }

        public class TaskIdRequest
        {
            [Range(1, int.MaxValue)]
            public int Id { get; init; }
        }

        public sealed class UpdateTaskStatusRequest : TaskIdRequest
        {
            [Required, Range(0, 1)]
            [JsonNumberHandling(JsonNumberHandling.Strict)]
            public int? Status { get; init; }
        }

        public sealed record TaskResponse(int Id, string Name, string? Description, int Status, DateTimeOffset? CreatedAt, DateTimeOffset? UpdatedAt)
        {
            public static TaskResponse From(SonaTask task) =>
                new(task.Id, task.Name, task.Description, task.IsDone ? 1 : 0, task.CreatedAt, task.UpdatedAt);
        }
    }
}
