using FluentValidation;
using backend.Helpers.Validator;
using backend.Interfaces.Repository;
using backend.Interfaces.Service;
using backend.Models;
using backend.Models.Entities;
using backend.Repositories;
using backend.Services;
using StackExchange.Redis;

namespace backend.Helpers.Extensions
{
    public static class ServiceAppExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthRepository<User>, AuthRepository>();
            services.AddScoped<IAuthService<UserResponse>, AuthService>();
            services.AddHttpClient<IUserIpService, UserIpService>();
            services.AddScoped<ICloudinaryService, CloudinaryService>();
            services.AddScoped<IPaymentGatewayService, PaymentGatewayService>();
            services.AddTransient<IEmailSender, EmailSender>();

            services.AddScoped<IBranchRepository, BranchRepository>();
            services.AddScoped<IProgramRepository, ProgramRepository>();
            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();

            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<IProgramService, ProgramService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddSingleton<IIdempotencyService, RedisIdempotencyService>();
            services.AddSingleton<ICacheService, RedisCacheService>();

            services.AddHttpClient(); // Ensure HttpClient is registered if not already

            return services;
        }

        public static IServiceCollection AddValidatorServices(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<UserDTOValidator>();

            return services;
        }
    }
}