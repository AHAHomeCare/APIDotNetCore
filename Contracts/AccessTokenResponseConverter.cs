using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.BearerToken;

namespace ESAPAPI.Contracts;

public sealed class AccessTokenResponseConverter : JsonConverter<AccessTokenResponse>
{
    public override AccessTokenResponse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => throw new NotSupportedException();

    public override void Write(Utf8JsonWriter writer, AccessTokenResponse value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, ApiResponse.Succeeded(StatusCodes.Status200OK, new
        {
            value.TokenType,
            value.AccessToken,
            value.ExpiresIn,
            value.RefreshToken
        }, "Login successful."), options);
}
