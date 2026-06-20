using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Data.SqlClient;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

            if (context.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                await HandleNotFoundAsync(context);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = new ApiErrorResponse
        {
            Success = false,
            TraceId = context.TraceIdentifier
        };

        HttpStatusCode statusCode;

        switch (exception)
        {
            case AppException appEx:
                statusCode = (HttpStatusCode)appEx.StatusCode;
                response.Message = appEx.Message;
                response.Errors = appEx.Errors;
                break;

            case DbUpdateConcurrencyException:
                statusCode = HttpStatusCode.Conflict;
                response.Message = "Concurrency conflict occurred";
                response.Errors = new[] { "The record was modified by another user." };
                break;

            case DbUpdateException dbEx:
                statusCode = HttpStatusCode.InternalServerError;
                response.Message = "Database update failed";
                if (dbEx.InnerException is SqlException sqlEx)
                {
                    HandleSqlException(sqlEx, response, out statusCode);
                }
                break;

            case SqlException sqlExec:
                HandleSqlException(sqlExec, response, out statusCode);
                break;

            case TimeoutException:
            case TaskCanceledException:
                statusCode = HttpStatusCode.RequestTimeout;
                response.Message = "Request timeout";
                break;

            case ArgumentNullException:
            case ArgumentException:
            case FormatException:
                statusCode = HttpStatusCode.BadRequest;
                response.Message = "Invalid request parameters";
                response.Errors = new[] { exception.Message };
                break;

            case JsonException:
                statusCode = HttpStatusCode.BadRequest;
                response.Message = "Invalid JSON format";
                break;

            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                response.Message = "Resource not found";
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                response.Message = "Unauthorized access";
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                response.Message = "An unexpected error occurred";
                break;
        }

        response.Details = _env.IsDevelopment()
            ? exception.ToString()
            : null;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        await context.Response.WriteAsync(json);
    }

    private void HandleSqlException(SqlException sqlEx, ApiErrorResponse response, out HttpStatusCode statusCode)
    {
        statusCode = HttpStatusCode.InternalServerError;
        response.Message = "Database operation failed";

        switch (sqlEx.Number)
        {
            case 2627:
            case 2601:
                statusCode = HttpStatusCode.Conflict;
                response.Message = "Duplicate record exists";
                break;

            case 547:
                statusCode = HttpStatusCode.Conflict;
                response.Message = "Constraint violation";
                break;

            case -2:
                statusCode = HttpStatusCode.RequestTimeout;
                response.Message = "Database timeout";
                break;

            case 1205:
                statusCode = HttpStatusCode.Conflict;
                response.Message = "Database deadlock occurred. Try again.";
                break;
        }

        response.Errors = _env.IsDevelopment()
            ? new[] { $"SQL Code: {sqlEx.Number}", sqlEx.Message }
            : null;
    }

    private async Task HandleNotFoundAsync(HttpContext context)
    {
        var response = new ApiErrorResponse
        {
            Success = false,
            Message = "Endpoint not found",
            TraceId = context.TraceIdentifier
        };

        context.Response.ContentType = "application/json";

        var json = JsonSerializer.Serialize(response,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        await context.Response.WriteAsync(json);
    }
}

public class ApiErrorResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string? Details { get; set; }
    public string? TraceId { get; set; }
    public IEnumerable<string>? Errors { get; set; }
}

public class AppException : Exception
{
    public int StatusCode { get; }
    public IEnumerable<string>? Errors { get; }

    public AppException(string message, int statusCode = 400, IEnumerable<string>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = errors;
    }
}
