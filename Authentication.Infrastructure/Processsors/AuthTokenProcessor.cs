using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Authentication.Dominn.Entities;
using Authentication.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace Authentication.Infrastructure.Processsors;

public class AuthTokenProcessor
{
    private readonly IConfiguration _configuration;
    private readonly JwtOptions _jwtOptions;
    private readonly IHttpContextAccessor _httpContextAccessor;
    
    
    public AuthTokenProcessor(IOptions<JwtOptions> options, IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
     _jwtOptions = options.Value;   
     _httpContextAccessor = httpContextAccessor;
     _configuration = configuration;
    }

    public (string jwtToken, DateTime expirationTime) GenerateToken(User user)
    {
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Secret));

        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.ToString())
        };

        var expires  = DateTime.UtcNow.AddMinutes(15);
        var token = new JwtSecurityToken(
            issuer : _jwtOptions.Issuer,
            audience : _jwtOptions.Audience,
            claims : claims,
            expires : expires,
            signingCredentials : credentials
        );
        var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);
        return (jwtToken, expires);
    }
    
    public string GenerateRefreshToken()
    {
        var randomnumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomnumber);
        return Convert.ToBase64String(randomnumber);
    }

    public void WriteHttpTokenAsHttpOnlyCookie(string cookieName, string token,DateTime expirationTime)  // setting the cookie in the browser instead of returning in the response 
    {
        _httpContextAccessor.HttpContext.Response.Cookies.Append(cookieName, token, new CookieOptions
            {
                HttpOnly = true,
                Expires = expirationTime,
                IsEssential = true,
                SameSite = SameSiteMode.Strict,
                Secure = true
            }
        );
    }

}

