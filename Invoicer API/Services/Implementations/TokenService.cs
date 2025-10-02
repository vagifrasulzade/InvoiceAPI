using Invoicer_API.Auth;
using Invoicer_API.Models;
using Invoicer_API.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace Invoicer_API.Services.Implementations;

public class TokenService : ITokenService
{
    private readonly JwtConfig _jwtConfig;
    private readonly SymmetricSecurityKey _signingKey;

    public TokenService(IOptions<JwtConfig> options)
    {
        _jwtConfig = options.Value;
        if (string.IsNullOrWhiteSpace(_jwtConfig.Secret))
        {
            throw new InvalidOperationException("JWT signing secret is not configured");
        }

        _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Secret));
    }

    public string GenerateToken(User user)
    {
        if(user == null) throw new ArgumentNullException(nameof(user));
        
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.GivenName, user.FirstName ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.FamilyName, user.LastName ?? string.Empty),
        };

        var signingCredentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_jwtConfig.Expiration);

        var accessToken = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            expires: expires,
            signingCredentials: signingCredentials,
            claims: claims);

        return new JwtSecurityTokenHandler().WriteToken(accessToken);
    }
}
