using Eshop.Domain.Dtos;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Eshop.Api
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;

        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Claim> GenerateClaims(UserInfoDto userInfoDto)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, userInfoDto.Email!),  // User.Identity.Name
                new Claim(JwtRegisteredClaimNames.Jti, userInfoDto.Id.ToString())  // JWT ID
            };
            userInfoDto.Roles!.ForEach(role => claims.Add(new Claim(ClaimTypes.Role, role.ToString()!)));
            return claims;
        }

        /// <summary>HS256 needs a key of at least 256 bits (32 bytes) since .NET 8.</summary>
        public static SymmetricSecurityKey GetSigningKey(IConfiguration configuration)
        {
            var key = configuration["Jwt:Key"];
            if (string.IsNullOrEmpty(key) || Encoding.UTF8.GetByteCount(key) < 32)
            {
                throw new InvalidOperationException("Jwt:Key must be set and at least 32 characters long.");
            }
            return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        }

        public string GenerateTokenByClaims(List<Claim> claims)
        {
            var key = GetSigningKey(_configuration);
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"], // issuer
                _configuration["Jwt:Issuer"], // audience
                claims,
                expires: DateTime.UtcNow.AddDays(15),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>Returns the user info of a valid token (signature, issuer and expiry checked), or null.</summary>
        public UserInfoDto? GetUserInfoFromToken(string jwtEncodedString)
        {
            JwtSecurityToken token;
            try
            {
                new JwtSecurityTokenHandler { MapInboundClaims = false }.ValidateToken(jwtEncodedString, new TokenValidationParameters
                {
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidAudience = _configuration["Jwt:Issuer"],
                    IssuerSigningKey = GetSigningKey(_configuration),
                }, out var validated);
                token = (JwtSecurityToken)validated;
            }
            catch (Exception ex) when (ex is SecurityTokenException or ArgumentException)
            {
                return null;
            }
            return new UserInfoDto
            {
                Id = int.Parse(token.Id),
                Email = token.Claims.FirstOrDefault(it => it.Type == JwtRegisteredClaimNames.Sub)!.Value,
                Roles = token.Claims.Where(it => it.Type == ClaimTypes.Role).Select(it => it.Value).ToList()
            };
        }
    }
}