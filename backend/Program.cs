using FluentValidation.AspNetCore;
using backend_asp_template.Helpers.Configuration;
using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Extensions;
using backend_asp_template.Helpers.Middleware;
using backend_asp_template.Models;
using backend_asp_template.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

if (File.Exists(".env"))
{
    DotNetEnv.Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

var postgresConnectionString = ConfigurationHelper.ResolvePostgresConnectionString(builder.Configuration);
var redisConnectionString = ConfigurationHelper.ResolveRedisConnectionString(builder.Configuration);

builder.Configuration["ConnectionStrings:DefaultConnection"] = postgresConnectionString;
builder.Configuration["ConnectionStrings:" + CoreConstant.DB_CONNECTION_STRING] = postgresConnectionString;
builder.Configuration["ConnectionStrings:Redis"] = redisConnectionString;

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(postgresConnectionString));

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var options = ConfigurationOptions.Parse(redisConnectionString);
    options.AbortOnConnectFail = false;
    options.ConnectTimeout = 2000;
    options.SyncTimeout = 2000;
    options.AsyncTimeout = 2000;
    return ConnectionMultiplexer.Connect(options);
});

builder.Services.AddApplicationServices();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddSingleton<CloudinaryService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorServices();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddJwtSwaggerGen();

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddAuthorization();

var app = builder.Build();

if (builder.Environment.IsProduction() && builder.Configuration.GetValue<int?>("PORT") is not null)
{
    builder.WebHost.UseUrls($"http://*:{builder.Configuration.GetValue<int>("PORT")}");
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ProblemDetailsExceptionMiddleware>();

app.UseCors("AllowAll");

app.UseMiddleware<JwtUnauthorizedMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "StudentFeeLedger",
    timestampUtc = DateTime.UtcNow
}));

app.MapControllers();

app.Run();

public partial class Program { }
