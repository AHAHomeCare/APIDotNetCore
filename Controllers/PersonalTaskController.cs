using System.ComponentModel.DataAnnotations;
using ESAPAPI.Contracts;
using ESAPAPI.Data;
using ESAPAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESAPAPI.Controllers;

[ApiController]
[Route("api/v1/PersonalTask/[action]")]
[Route("api/v1/Personal/[action]")]
public sealed class PersonalTaskController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await ReadTasks(context.PersonalTasks, cancellationToken));

    [HttpGet]
    [HttpGet("~/api/v1/PersonalTask/GetByStatus")]
    public async Task<IActionResult> GetTaskByStatus(
        [FromQuery, Required, Range(0, 1)] int? status,
        CancellationToken cancellationToken) =>
        Ok(await ReadTasks(context.PersonalTasks.Where(task => task.IsDone == (status == 1)), cancellationToken));

    [HttpPost]
    [HttpPost("~/api/v1/PersonalTask/Create")]
    [HttpPost("~/api/v1/Personal/Create")]
    public async Task<IActionResult> CreateTask(TaskDetailsRequest request, CancellationToken cancellationToken)
    {
        var task = new PersonalTask
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            CreatedBy = request.CreatedBy?.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };
        context.PersonalTasks.Add(task);
        await context.SaveChangesAsync(cancellationToken);
        return Ok(TaskResponse.From(task));
    }

    [HttpPost]
    [HttpPost("~/api/v1/PersonalTask/UpdateStatus")]
    public async Task<IActionResult> UpdateStatusTask(SonaTaskController.UpdateTaskStatusRequest request, CancellationToken cancellationToken)
    {
        var task = await context.PersonalTasks.FindAsync([request.Id], cancellationToken);
        if (task is null)
        {
            return TaskNotFound();
        }

        task.IsDone = request.Status == 1;
        context.Entry(task).Property(item => item.IsDone).IsModified = true;
        return await SaveUpdate(task, cancellationToken);
    }

    [Authorize, RequireHttps]
    [HttpPost]
    [HttpPost("~/api/v1/PersonalTask/Update")]
    public async Task<IActionResult> UpdateTask(DetailsWithIdRequest request, CancellationToken cancellationToken)
    {
        var task = await context.PersonalTasks.FindAsync([request.Id], cancellationToken);
        if (task is null)
        {
            return TaskNotFound();
        }

        task.Name = request.Name.Trim();
        task.Description = request.Description;
        context.Entry(task).Property(item => item.Name).IsModified = true;
        context.Entry(task).Property(item => item.Description).IsModified = true;
        return await SaveUpdate(task, cancellationToken);
    }

    private static Task<List<TaskResponse>> ReadTasks(IQueryable<PersonalTask> tasks, CancellationToken cancellationToken) =>
        tasks.AsNoTracking()
            .OrderByDescending(task => task.UpdatedAt ?? task.CreatedAt)
            .ThenByDescending(task => task.Id)
            .Select(task => new TaskResponse(task.Id, task.Name, task.Description, task.CreatedBy,
                task.IsDone ? 1 : 0, task.CreatedAt, task.UpdatedAt))
            .ToListAsync(cancellationToken);

    private async Task<IActionResult> SaveUpdate(PersonalTask task, CancellationToken cancellationToken)
    {
        task.UpdatedAt = DateTimeOffset.UtcNow;
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return TaskNotFound();
        }

        return Ok(TaskResponse.From(task));
    }

    private NotFoundObjectResult TaskNotFound() =>
        NotFound(new ApiErrorDetail("task_not_found", "Task not found"));

    public class TaskDetailsRequest
    {
        [Required, MaxLength(100)]
        public string Name { get; init; } = "";

        [MaxLength(500)]
        public string? Description { get; init; }

        [MaxLength(254)]
        public string? CreatedBy { get; init; }
    }

    public sealed class DetailsWithIdRequest : TaskDetailsRequest
    {
        [Range(1, int.MaxValue)]
        public int Id { get; init; }
    }

    public sealed record TaskResponse(int Id, string Name, string? Description, string? CreatedBy,
        int Status, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt)
    {
        public static TaskResponse From(PersonalTask task) =>
            new(task.Id, task.Name, task.Description, task.CreatedBy,
                task.IsDone ? 1 : 0, task.CreatedAt, task.UpdatedAt);
    }
}
