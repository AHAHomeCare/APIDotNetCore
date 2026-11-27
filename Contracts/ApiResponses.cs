using Microsoft.AspNetCore.WebUtilities;

namespace ESAPAPI.Contracts;

public sealed record ApiErrorDetail(
    string Code,
    string Message,
    IReadOnlyDictionary<string, string[]>? Fields = null)
{
    public static ApiErrorDetail FromStatus(int status) => status switch
    {
        307 or 308 => new("https_required", "Use the HTTPS URL to complete the request."),
        400 => new("bad_request", "The request is invalid."),
        401 => new("unauthorized", "Valid authentication is required."),
        403 => new("forbidden", "Access is forbidden."),
        404 => new("not_found", "The requested resource was not found."),
        405 => new("method_not_allowed", "The HTTP method is not allowed."),
        406 => new("not_acceptable", "The requested response format is not supported."),
        409 => new("conflict", "The request conflicts with existing data."),
        413 => new("payload_too_large", "The request body is too large."),
        415 => new("unsupported_media_type", "The request body must use a supported content type."),
        429 => new("rate_limit_exceeded", "Too many requests."),
        >= 500 => new("server_error", "An unexpected server error occurred."),
        _ => new($"http_{status}", ReasonPhrases.GetReasonPhrase(status))
    };
}

public sealed record ApiResult(
    int Status,
    string Message,
    string? Code = null,
    IReadOnlyDictionary<string, string[]>? Fields = null);

public sealed record ApiResponse(ApiResult Result, object? Data)
{
    public static ApiResponse Succeeded(int status, object? data, string message = "Request completed successfully.")
        => new(new ApiResult(status, message), data);

    public static ApiResponse Failed(int status, ApiErrorDetail error)
        => new(new ApiResult(status, error.Message, error.Code, error.Fields), null);
}
