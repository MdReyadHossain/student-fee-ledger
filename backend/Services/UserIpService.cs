using backend_asp_template.Helpers.Utils;
using backend_asp_template.Interfaces.Service;
using backend_asp_template.Models;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace backend_asp_template.Services
{
    public class IpApiResponse
    {
        public string Status { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string RegionName { get; set; } = string.Empty;
        public string StateProv { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Zip { get; set; } = string.Empty;
        public double Lat { get; set; }
        public double Lon { get; set; }
        public string Timezone { get; set; } = string.Empty;
        public string Isp { get; set; } = string.Empty;
        public string Org { get; set; } = string.Empty;
        public string As { get; set; } = string.Empty;
        public string Query { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
    }

    public class UserIpService : IUserIpService
    {
        private readonly HttpClient _httpClient;

        public UserIpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public string GetUserIpAddress(Microsoft.AspNetCore.Http.HttpContext httpContext)
        {
            var forwardedHeader = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwardedHeader))
            {
                var ips = forwardedHeader.Split(',');
                return ips[0].Trim();
            }

            return httpContext.Connection.RemoteIpAddress?.ToString()!;
        }

        public async Task<IpResponse> GetIpAsync(string userIp)
        {
            var isLocal = false;
            var apiUrl = $"https://api.db-ip.com/v2/free/{userIp}";

            if (string.IsNullOrEmpty(userIp) || userIp == "::1" || userIp == "127.0.0.1")
            {
                apiUrl = "http://ip-api.com/json";
                isLocal = true;
            }

            try
            {
                var response = await _httpClient.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var ipApiResponse = JsonSerializer.Deserialize<IpApiResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (ipApiResponse?.Status == "success" || !string.IsNullOrEmpty(ipApiResponse?.IpAddress))
                {
                    if (isLocal)
                    {
                        ipApiResponse.StateProv = ipApiResponse.RegionName;
                        ipApiResponse.CountryName = ipApiResponse.Country;
                    }
                    else
                    {
                        ipApiResponse.Query = userIp;
                    }
                    var ip = ipApiResponse.Query;
                    var location = $"{ipApiResponse.StateProv}, {ipApiResponse.CountryName}";
                    return new IpResponse
                    {
                        Ip = ip,
                        Geoloction = location
                    };
                }
                else
                {
                    return new IpResponse();
                }
            }
            catch
            {
                return new IpResponse();
            }
        }
    }
}
