using DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shared
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateToken(JwtPayloadDto payload)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, payload.Username),
                new Claim(ClaimTypes.Role, payload.RoleName)
            };

            //1️ Read JWT secret from environment variable
            var jwtKey = Environment.GetEnvironmentVariable("EMS_JWT_KEY");

            if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
            {
                throw new Exception(
                    "JWT key is missing or too short. Minimum 32 characters required.");
            }

            var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

            var creds = new SigningCredentials(keyBytes.Length >= 16
                            ? new SymmetricSecurityKey(keyBytes)
                            : throw new Exception("JWT key too short (min 16 bytes)"), SecurityAlgorithms.HmacSha256);

            // 2️ Read other settings from configuration
            var issuer = _configuration["Jwt:Issuer"] ?? "EMS.API";
            var audience = _configuration["Jwt:Audience"] ?? "EMS.Client";
            var expiryHoursStr = _configuration["Jwt:ExpiryHours"] ?? "2";

            if (!double.TryParse(expiryHoursStr, out double expiryHours))
            {
                expiryHours = 2; // default 2 hours
            }

            // 3️ Create JWT token
            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(expiryHours),
                signingCredentials: creds
            );

            // 4️ Return serialized JWT string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
