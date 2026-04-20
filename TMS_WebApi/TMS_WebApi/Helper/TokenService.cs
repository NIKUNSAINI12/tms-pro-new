

using Microsoft.IdentityModel.Tokens;
using System;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;

public class TokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateAccessToken(string userId, string roleId, string encryptedDefaultCompanyId, string encryptedLocationId, string companyCode)
    {
        var claims = new[]
        {
        new Claim(JwtRegisteredClaimNames.Sub, userId), // User ID
        new Claim("RoleId", roleId),
        new Claim("DefaultCompanyId", encryptedDefaultCompanyId),
        new Claim("LocationId", encryptedLocationId),
        new Claim("CompanyCode", companyCode), // New claim for dynamic DB routing
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(DateTime.UtcNow).ToString(), ClaimValueTypes.Integer64),
    };

        // Use configured expiration time (fallback to 480 if not set)
        var expireMinutesStr = _configuration["Jwt:ExpireMinutes"] ?? "480";
        var expireMinutes = Convert.ToDouble(expireMinutesStr);
        var expirationTime = DateTime.UtcNow.AddMinutes(expireMinutes);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expirationTime,
            SigningCredentials = creds,
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"]
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }


    /// Generate Refresh Token
    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }

    //Generate reset token during forgot password
    public string GenerateResetTokenForForgotPassword()
    {
        var randomNumber = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber)
                .Replace("+", "-")  // Replace '+' with '-'
                .Replace("/", "_")  // Replace '/' with '_'
                .TrimEnd('=');      // Remove padding '='
        }
    }

}
