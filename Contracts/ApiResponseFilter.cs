using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ESAPAPI.Contracts;

public sealed class ApiResponseFilter : IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        var status = context.HttpContext.Response.StatusCode;
        object? value;

        switch (context.Result)
        {
            case ObjectResult result:
                status = result.StatusCode ?? status;
                value = result.Value;
                break;
            case JsonResult result:
                status = result.StatusCode ?? status;
                value = result.Value;
                break;
            default:
                return;
        }

        if (status is 204 or 304 || status < 200 || status is >= 300 and < 400)
        {
            return;
        }

        context.Result = new JsonResult(status < 300
            ? value as ApiResponse ?? ApiResponse.Succeeded(status, value)
            : ApiResponse.Failed(status, GetError(status, value)))
        {
            StatusCode = status
        };
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }

    private static ApiErrorDetail GetError(int status, object? value)
    {
        if (status >= 500)
        {
            return ApiErrorDetail.FromStatus(status);
        }

        if (value is ValidationProblemDetails validation)
        {
            var fields = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (var (key, messages) in validation.Errors)
            {
                var path = string.IsNullOrEmpty(key) ? "$" : key;
                var field = path.StartsWith('$') ? path : JsonNamingPolicy.CamelCase.ConvertName(path);
                fields[field] = path.StartsWith('$') ? ["Invalid request body or field value."] : messages;
            }

            return new("validation_failed", "One or more fields are invalid.", fields);
        }

        return value as ApiErrorDetail ?? ApiErrorDetail.FromStatus(status);
    }
}
