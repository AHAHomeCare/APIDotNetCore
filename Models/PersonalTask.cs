using System.ComponentModel.DataAnnotations;

namespace ESAPAPI.Models;

public sealed class PersonalTask
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(254)]
    public string? CreatedBy { get; set; }

    public bool IsDone { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
