using backend.Models;

namespace backend.Interfaces.Service
{
    public interface IUserIpService
    {
        string GetUserIpAddress(Microsoft.AspNetCore.Http.HttpContext httpContext);
        Task<IpResponse> GetIpAsync(string ip);
    }
}
