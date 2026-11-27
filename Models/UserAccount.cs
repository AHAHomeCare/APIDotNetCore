using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ESAPAPI.Models;

[Index(nameof(NormalizedEmail), IsUnique = true)]
public sealed class UserAccount
{
    public int Id { get; set; }

    [MaxLength(254)]
    public string Email { get; set; } = "";

    [MaxLength(254)]
    public string NormalizedEmail { get; set; } = "";

    [MaxLength(512)]
    public string PasswordHash { get; set; } = "";

    [ConcurrencyCheck]
    public Guid PasswordVersion { get; set; } = Guid.NewGuid();
}
