using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using ESAPAPI.Authentication;
using ESAPAPI.Data;
using ESAPAPI.Models;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ESAPAPI.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[RequireHttps]
[EnableRateLimiting("account")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AccountController(
    AppDbContext context,
    IPasswordHasher<UserAccount> passwordHasher) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Register(CredentialsRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var normalizedEmail = email.ToUpperInvariant();
        if (normalizedEmail.Length > 254)
        {
            return BadRequest(new { status = 400, message = "Invalid email address" });
        }

        var account = new UserAccount { Email = email, NormalizedEmail = normalizedEmail };
        account.PasswordHash = passwordHasher.HashPassword(account, request.Password);
        context.UserAccounts.Add(account);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { status = 409, message = "Email already registered" });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            status = 201,
            data = new { account.Id, account.Email }
        });
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(CredentialsRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var account = await context.UserAccounts.AsNoTracking()
            .SingleOrDefaultAsync(item => item.NormalizedEmail == normalizedEmail, cancellationToken);

        if (account is null)
        {
            passwordHasher.HashPassword(new UserAccount(), request.Password);
            return Unauthorized(new { status = 401, message = "Invalid email or password" });
        }

        if (passwordHasher.VerifyHashedPassword(account, account.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { status = 401, message = "Invalid email or password" });
        }

        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, account.Id.ToString(CultureInfo.InvariantCulture)),
            new(AccountTokenValidation.PasswordVersionClaim, account.PasswordVersion.ToString("D"))
        ];
        var identity = new ClaimsIdentity(claims, BearerTokenDefaults.AuthenticationScheme);
        return SignIn(new ClaimsPrincipal(identity), BearerTokenDefaults.AuthenticationScheme);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), CultureInfo.InvariantCulture, out var id) ||
            !Guid.TryParse(User.FindFirstValue(AccountTokenValidation.PasswordVersionClaim), out var passwordVersion))
        {
            return Unauthorized();
        }

        var account = await context.UserAccounts.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (account is null || account.PasswordVersion != passwordVersion)
        {
            return Unauthorized();
        }

        if (passwordHasher.VerifyHashedPassword(account, account.PasswordHash, request.CurrentPassword)
            == PasswordVerificationResult.Failed)
        {
            return BadRequest(new { status = 400, message = "Invalid current password" });
        }

        if (request.CurrentPassword == request.NewPassword)
        {
            return BadRequest(new { status = 400, message = "New password must differ from the current password" });
        }

        account.PasswordHash = passwordHasher.HashPassword(account, request.NewPassword);
        account.PasswordVersion = Guid.NewGuid();
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Unauthorized();
        }

        return NoContent();
    }

    public sealed class CredentialsRequest
    {
        [Required, EmailAddress, MaxLength(254)]
        public string Email { get; init; } = "";

        [Required, StringLength(128, MinimumLength = 8)]
        public string Password { get; init; } = "";
    }

    public sealed class ChangePasswordRequest
    {
        [Required, MaxLength(128)]
        public string CurrentPassword { get; init; } = "";

        [Required, StringLength(128, MinimumLength = 8)]
        public string NewPassword { get; init; } = "";
    }
}
