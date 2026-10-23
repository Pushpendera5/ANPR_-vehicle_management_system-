using System.Net;
using System.Text.Json;
using VMFRAM.Application.Common;

namespace VMFRAM.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred during request execution.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var response = ex switch
        {
            KeyNotFoundException knf => (HttpStatusCode.NotFound, ApiResponse<string>.Fail(knf.Message)),
            InvalidOperationException ioe => (HttpStatusCode.BadRequest, ApiResponse<string>.Fail(ioe.Message)),
            UnauthorizedAccessException uae => (HttpStatusCode.Unauthorized, ApiResponse<string>.Fail(uae.Message)),
            _ => (HttpStatusCode.InternalServerError, ApiResponse<string>.Fail("An unexpected server error occurred. Please contact the security administrator.", new List<string> { ex.Message }))
        };

        context.Response.StatusCode = (int)response.Item1;
        var json = JsonSerializer.Serialize(response.Item2);
        return context.Response.WriteAsync(json);
    }
}
