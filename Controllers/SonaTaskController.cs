using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ESAPAPI.Data;
using ESAPAPI.Models;

namespace ESAPAPI.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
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
            var data = await _context.SonaTasks.AsNoTracking().ToListAsync();
            return Ok(new { status = 200, data });
        }

        [HttpGet]
        public async Task<IActionResult> GetTaskByStatus(
            [FromQuery] bool? isDone, [FromQuery, Range(0, 1)] int? status)
        {
            if (!TryResolveStatus(isDone, status, out var completed))
            {
                return InvalidTaskStatus();
            }

            var data = await _context.SonaTasks.AsNoTracking()
                .Where(task => task.IsDone == completed)
                .ToListAsync();

            return Ok(new { status = 200, data });
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateStatusTask(int id, [FromBody] UpdateTaskStatusRequest request)
        {
            if (!TryResolveStatus(request.IsDone, request.Status, out var completed))
            {
                return InvalidTaskStatus();
            }

            var task = await _context.SonaTasks.FindAsync(id);
            if (task is null)
            {
                return TaskNotFound();
            }

            task.IsDone = completed;
            _context.Entry(task).Property(item => item.IsDone).IsModified = true;
            return await SaveTaskUpdate(task);
        }

        [Authorize]
        [RequireHttps]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateTaskRequest request)
        {
            var task = await _context.SonaTasks.FindAsync(id);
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
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _context.SonaTasks
                .Where(task => task.Id == id)
                .ExecuteDeleteAsync();

            if (deleted == 0)
            {
                return TaskNotFound();
            }

            return NoContent();
        }

        private async Task<IActionResult> SaveTaskUpdate(SonaTask task)
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return TaskNotFound();
            }

            return Ok(new { status = 200, data = task });
        }

        private NotFoundObjectResult TaskNotFound() =>
            NotFound(new { status = 404, message = "Task not found" });

        private BadRequestObjectResult InvalidTaskStatus() =>
            BadRequest(new { status = 400, message = "Use status 0 or 1, or provide the matching isDone value." });

        private static bool TryResolveStatus(bool? isDone, int? status, out bool completed)
        {
            completed = status.HasValue ? status == 1 : isDone.GetValueOrDefault();
            return (isDone.HasValue || status.HasValue) &&
                (!isDone.HasValue || isDone.Value == completed);
        }

        [HttpPost]
        [HttpPost("~/SonaTask/Create")]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
        {
            var task = new SonaTask
            {
                Name = request.Name.Trim(),
                Description = request.Description
            };

            _context.SonaTasks.Add(task);
            await _context.SaveChangesAsync();

            return Ok(new { status = 200, message = "Insert Success", data = task });
        }

        public sealed class CreateTaskRequest
        {
            [Required, MaxLength(100)]
            public string Name { get; init; } = "";

            [MaxLength(500)]
            public string? Description { get; init; }
        }

        public sealed class UpdateTaskStatusRequest
        {
            public bool? IsDone { get; init; }

            [Range(0, 1)]
            public int? Status { get; init; }
        }
    }
}
