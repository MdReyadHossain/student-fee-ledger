using backend_asp_template.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace backend_asp_template.Models
{
    public class LoginResponse<T>
    {
        public required T User { get; set; }
        public string Token { get; set; } = string.Empty;
    }

    public class UserResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [JsonIgnore]
        public string Password { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class IpResponse
    {
        public string Ip { get; set; } = string.Empty;

        public string Geoloction { get; set; } = string.Empty;
    }

    public class LoginActivityResponse
    {
        public int Id { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string GeoLocation { get; set; } = string.Empty;
    }
}
