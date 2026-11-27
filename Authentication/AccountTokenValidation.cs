using System.Globalization;
using System.Security.Claims;
using ESAPAPI.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.EntityFrameworkCore;

namespace ESAPAPI.Authentication;

public sealed class AccountTokenValidation(AppDbContext context) : IClaimsTransformation
{
    public const string PasswordVersionClaim = "password_version";

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.AuthenticationType != BearerTokenDefaults.AuthenticationScheme)
        {
            return principal;
        }

        if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), CultureInfo.InvariantCulture, out var id) ||
            !Guid.TryParse(principal.FindFirstValue(PasswordVersionClaim), out var version))
        {
            return new ClaimsPrincipal(new ClaimsIdentity());
        }

        var isCurrent = await context.UserAccounts.AnyAsync(account =>
            account.Id == id && account.PasswordVersion == version);

        return isCurrent ? principal : new ClaimsPrincipal(new ClaimsIdentity());
    }
}
