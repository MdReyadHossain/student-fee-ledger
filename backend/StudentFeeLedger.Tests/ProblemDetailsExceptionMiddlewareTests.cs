using System.Text.Json;
using backend_asp_template.Helpers.Exceptions;
using backend_asp_template.Helpers.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace StudentFeeLedger.Tests;

public class ProblemDetailsExceptionMiddlewareTests
{
    private sealed class FakeHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Production;
        public string ApplicationName { get; set; } = "StudentFeeLedger";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    [Theory]
    [InlineData(400, "Bad Request")]
    [InlineData(404, "Not Found")]
    [InlineData(409, "Conflict")]
    [InlineData(422, "Unprocessable Entity")]
    public async Task Invoke_WritesRfc7807ProblemDetailsForAppExceptions(int expectedStatus, string expectedTitle)
    {
        Exception ex = expectedStatus switch
        {
            400 => new BadRequestException("Invalid input"),
            404 => new NotFoundException("Record missing"),
            409 => new ConflictException("Already reversed"),
            422 => new UnprocessableEntityException("Payment exceeds remaining due"),
            _ => throw new ArgumentOutOfRangeException(nameof(expectedStatus))
        };

        var middleware = new ProblemDetailsExceptionMiddleware(
            _ => throw ex,
            NullLogger<ProblemDetailsExceptionMiddleware>.Instance,
            new FakeHostEnvironment());

        var context = new DefaultHttpContext();
        context.Request.Path = "/students/1/payments";
        context.Response.Body = new MemoryStream();

        await middleware.Invoke(context);

        Assert.Equal(expectedStatus, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(
            context.Response.Body,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.NotNull(problem);
        Assert.Equal(expectedStatus, problem!.Status);
        Assert.Equal(expectedTitle, problem.Title);
        Assert.Equal(ex.Message, problem.Detail);
        Assert.Equal("/students/1/payments", problem.Instance);
        Assert.False(string.IsNullOrWhiteSpace(problem.Type));
    }

    [Fact]
    public void MapExceptionToProblemDetails_MapsPostgresUniqueViolationTo409Conflict()
    {
        var middleware = new ProblemDetailsExceptionMiddleware(
            _ => Task.CompletedTask,
            NullLogger<ProblemDetailsExceptionMiddleware>.Instance,
            new FakeHostEnvironment());

        var pgEx = new PostgresException("duplicate key", "ERROR", "ERROR", PostgresErrorCodes.UniqueViolation);
        var dbEx = new DbUpdateException("unique violation", pgEx);

        var problem = middleware.MapExceptionToProblemDetails(dbEx, "/branches");

        Assert.Equal(StatusCodes.Status409Conflict, problem.Status);
        Assert.Equal("Conflict", problem.Title);
        Assert.Equal("/branches", problem.Instance);
    }

    [Fact]
    public async Task Invoke_HidesInternalMessageInProductionForUnhandledExceptions()
    {
        var middleware = new ProblemDetailsExceptionMiddleware(
            _ => throw new InvalidOperationException("Sensitive stack detail"),
            NullLogger<ProblemDetailsExceptionMiddleware>.Instance,
            new FakeHostEnvironment { EnvironmentName = Environments.Production });

        var context = new DefaultHttpContext();
        context.Request.Path = "/test";
        context.Response.Body = new MemoryStream();

        await middleware.Invoke(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var problem = await JsonSerializer.DeserializeAsync<ProblemDetails>(
            context.Response.Body,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.NotNull(problem);
        Assert.DoesNotContain("Sensitive stack detail", problem!.Detail);
    }
}
