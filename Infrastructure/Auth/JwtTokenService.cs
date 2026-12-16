using Application.DTOs.User;
using Microsoft.IdentityModel.Tokens;
using Application.Interfasces;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Infrastructure.Auth
{
    public class JwtTokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtTokenService(IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
        }
        public string GenerateToken(UserDto userDto)
        {
            if (string.IsNullOrWhiteSpace(_jwtSettings.Key))
                throw new InvalidOperationException("JWT key is missing.");

            if (string.IsNullOrWhiteSpace(_jwtSettings.Issuer) ||
                string.IsNullOrWhiteSpace(_jwtSettings.Audience) ||
                _jwtSettings.ExpirationMinutes <= 0)
                throw new InvalidOperationException("JWT settings are invalid.");

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub , userDto.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name , userDto.Name),
                new Claim(ClaimTypes.Role , userDto.Role.ToString())
            };
            var keyBytes = Convert.FromBase64String(_jwtSettings.Key);
            if (keyBytes.Length < 32)
                throw new InvalidOperationException("JWT key must contain at least 32 bytes.");

            var key = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
                (
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                claims: claims,
                signingCredentials: credentials

                );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }


    }
}
