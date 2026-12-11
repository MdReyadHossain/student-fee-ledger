using backend_asp_template.Models;

namespace backend_asp_template.Interfaces.Service
{
    public interface IUserIpService
    {
        string GetUserIpAddress(Microsoft.AspNetCore.Http.HttpContext httpContext);
        Task<IpResponse> GetIpAsync(string ip);
    }
}
