using FluentValidation;
using backend_asp_template.Helpers.Validator;
using backend_asp_template.Interfaces.Repository;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using backend_asp_template.Models.Entities;
using backend_asp_template.Repositories;
using backend_asp_template.Services;
using StackExchange.Redis;

namespace backend_asp_template.Helpers.Extensions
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

            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<IProgramService, ProgramService>();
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