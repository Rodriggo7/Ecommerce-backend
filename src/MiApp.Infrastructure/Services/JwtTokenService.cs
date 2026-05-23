// Infrastructure/Services/JwtTokenService.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MiApp.Application.Interfaces;
public class JwtTokenService : ITokenService
{
 private readonly IConfiguration _config;
 public JwtTokenService(IConfiguration config)
 {
 _config = config;
 }
 public string GenerateToken(User user)
 {
 var claims = new List<Claim>
 {
 new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
 new Claim(ClaimTypes.Name, user.Name),
 new Claim(ClaimTypes.Email, user.Email),
 new Claim(ClaimTypes.Role, user.Role)
 };
 var key = new SymmetricSecurityKey(
 Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]!));
 var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
 var token = new JwtSecurityToken(
 issuer: _config["JwtSettings:Issuer"],
 audience: _config["JwtSettings:Audience"],
 claims: claims,
 expires: DateTime.UtcNow.AddHours(
 int.Parse(_config["JwtSettings:ExpirationHours"]!)),
 signingCredentials: creds
 );
 return new JwtSecurityTokenHandler().WriteToken(token);
 }
}
