using FluentValidation.AspNetCore;
using backend_asp_template.Helpers.Constants;
using backend_asp_template.Helpers.Extensions;
using backend_asp_template.Helpers.Middleware;
using backend_asp_template.Models;
using backend_asp_template.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddControllers();

DotNetEnv.Env.Load();
string host;
string database;
string username;
string password;

if (builder.Environment.IsProduction())
{
    host = builder.Configuration[CoreConstant.ENV_DB_HOST]!;
    database = builder.Configuration[CoreConstant.ENV_DB_NAME]!;
    username = builder.Configuration[CoreConstant.ENV_DB_USER]!;
    password = builder.Configuration[CoreConstant.ENV_DB_PASS]!;
}
else
{
    host = Environment.GetEnvironmentVariable(CoreConstant.ENV_DB_HOST)!;
    database = Environment.GetEnvironmentVariable(CoreConstant.ENV_DB_NAME)!;
    username = Environment.GetEnvironmentVariable(CoreConstant.ENV_DB_USER)!;
    password = Environment.GetEnvironmentVariable(CoreConstant.ENV_DB_PASS)!;
}

builder.Configuration["ConnectionStrings:" + CoreConstant.DB_CONNECTION_STRING] =
    $"Host={host}; Database={database}; Username={username}; Password={password};";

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
    options.UseNpgsql(builder.Configuration.GetConnectionString(CoreConstant.DB_CONNECTION_STRING)));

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

builder.Services.AddHostedService<DataCleanupService>();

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
app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseMiddleware<JwtUnauthorizedMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
