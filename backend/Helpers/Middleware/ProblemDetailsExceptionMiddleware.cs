using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using backend_asp_template.Helpers.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace backend_asp_template.Helpers.Middleware
{
    public class ProblemDetailsExceptionMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly RequestDelegate _next;
        private readonly ILogger<ProblemDetailsExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public ProblemDetailsExceptionMiddleware(
            RequestDelegate next,
            ILogger<ProblemDetailsExceptionMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        public async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var problem = MapExceptionToProblemDetails(exception, context.Request.Path);

            if (problem.Status >= 500)
            {
                _logger.LogError(exception, "Unhandled exception while processing {Path}", context.Request.Path);
            }
            else
            {
                _logger.LogWarning(exception, "Handled domain/validation error ({Status}) on {Path}: {Detail}",
                    problem.Status, context.Request.Path, problem.Detail);
            }

            if (context.Response.HasStarted)
            {
                return;
            }

            context.Response.Clear();
            context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
        }

        public ProblemDetails MapExceptionToProblemDetails(Exception exception, string? instancePath = null)
        {
            ProblemDetails problem = exception switch
            {
                AppException appEx => CreateAppProblemDetails(appEx, instancePath),
                ArgumentException argEx => new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    Title = "Bad Request",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = argEx.Message,
                    Instance = instancePath
                },
                FormatException fmtEx => new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    Title = "Bad Request",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = fmtEx.Message,
                    Instance = instancePath
                },
                KeyNotFoundException notFoundEx => new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                    Title = "Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = notFoundEx.Message,
                    Instance = instancePath
                },
                DbUpdateException dbEx => MapDbUpdateException(dbEx, instancePath),
                _ => new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                    Title = "Internal Server Error",
                    Status = StatusCodes.Status500InternalServerError,
                    Detail = _environment.IsDevelopment()
                        ? exception.Message
                        : "An unexpected error occurred while processing your request.",
                    Instance = instancePath
                }
            };

            return problem;
        }

        private static ProblemDetails CreateAppProblemDetails(AppException appEx, string? instancePath)
        {
            var problem = new ProblemDetails
            {
                Type = appEx.Type,
                Title = appEx.Title,
                Status = appEx.StatusCode,
                Detail = appEx.Message,
                Instance = instancePath
            };

            if (appEx.Errors is { Count: > 0 })
            {
                problem.Extensions["errors"] = appEx.Errors;
            }

            return problem;
        }

        private ProblemDetails MapDbUpdateException(DbUpdateException dbEx, string? instancePath)
        {
            if (dbEx.InnerException is PostgresException pgEx)
            {
                return pgEx.SqlState switch
                {
                    PostgresErrorCodes.UniqueViolation => new ProblemDetails
                    {
                        Type = "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                        Title = "Conflict",
                        Status = StatusCodes.Status409Conflict,
                        Detail = "A record with the same unique key already exists.",
                        Instance = instancePath
                    },
                    PostgresErrorCodes.CheckViolation => new ProblemDetails
                    {
                        Type = "https://tools.ietf.org/html/rfc4918#section-11.2",
                        Title = "Unprocessable Entity",
                        Status = StatusCodes.Status422UnprocessableEntity,
                        Detail = "The operation violates a business data constraint.",
                        Instance = instancePath
                    },
                    PostgresErrorCodes.ForeignKeyViolation => new ProblemDetails
                    {
                        Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                        Title = "Bad Request",
                        Status = StatusCodes.Status400BadRequest,
                        Detail = "The referenced record does not exist or cannot be removed because it is in use.",
                        Instance = instancePath
                    },
                    _ => new ProblemDetails
                    {
                        Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                        Title = "Database Error",
                        Status = StatusCodes.Status500InternalServerError,
                        Detail = _environment.IsDevelopment()
                            ? pgEx.MessageText
                            : "A database error occurred while processing your request.",
                        Instance = instancePath
                    }
                };
            }

            return new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                Title = "Database Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = _environment.IsDevelopment()
                    ? dbEx.Message
                    : "A database error occurred while processing your request.",
                Instance = instancePath
            };
        }
    }
}
