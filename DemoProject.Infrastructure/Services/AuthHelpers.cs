using DemoProject.Domain.Dtos;
using DemoProject.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DemoProject.Infrastructure.Services;

public class AuthHelpers : IAuthHelpers
{
    private readonly IConfiguration _configuration;

    public AuthHelpers(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateJWTToken(TokenGenerateDto user)
    {
        var issuer = _configuration["jwt:issuer"] ?? "DemoProject";
        var key = _configuration["jwt:key"] ?? "DemoProjectSuperSecretKey1234567890";

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: issuer,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
