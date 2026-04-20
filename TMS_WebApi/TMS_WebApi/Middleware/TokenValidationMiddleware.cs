
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using static System.Net.Mime.MediaTypeNames;

public class TokenValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly JwtSettings _jwtSettings;

    // Define paths to skip token validation
    private readonly string[] _pathsToSkip = new[]
    {
        "/swagger",                // Swagger UI route
        "/swagger/index.html",     // Swagger UI index
        "/swagger/v1/swagger.json",// Swagger JSON file
        "/api/v1/user/login",
        "/api/v1/user/verifyotp",
        "/api/v1/user/refreshtoken",
        "/docket-pdfs",           // Whitelist PDF directory
        "/pod-images"             // Whitelist POD directory
    };

    public TokenValidationMiddleware(RequestDelegate next, IOptions<JwtSettings> jwtSettings)
    {
        _next = next;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        ModelResponse modelResponse = new ModelResponse();

        // Skip token validation for any request under the "/swagger" path
        if (context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/docket-pdfs", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/pod-images", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context); // Proceed to the next middleware
            return;
        }

        Console.WriteLine($"[Middleware] Request: {context.Request.Method} {context.Request.Path}");

        // ✅ Respect [AllowAnonymous]
        var endpoint = context.GetEndpoint();
        bool isAnonymousAttribute = endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null;

        // Normalize request path (lowercase and remove trailing slash)
        string requestPath = context.Request.Path.ToString().ToLowerInvariant().TrimEnd('/');

        // Normalize paths to skip (lowercase and remove trailing slash)
        var normalizedPathsToSkip = _pathsToSkip.Select(p => p.ToLowerInvariant().TrimEnd('/')).ToArray();

        // Check if the request path is in the list of paths to skip
        bool isSkipPath = normalizedPathsToSkip.Any(p => requestPath.StartsWith(p));

        bool shouldEnforceValidation = !(isAnonymousAttribute || isSkipPath);

        // Check if Authorization header is present
        if (context.Request.Headers.TryGetValue("Authorization", out var token))
        {
            if (token.ToString().StartsWith("Bearer "))
            {
                var tokenValue = token.ToString().Substring("Bearer ".Length).Trim();

                // Token validation parameters
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidAudience = _jwtSettings.Audience,
                    ClockSkew = TimeSpan.Zero // Disable clock skew for testing
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                try
                {
                    // Validate the token and set the claims principal
                    var principal = tokenHandler.ValidateToken(tokenValue, tokenValidationParameters, out SecurityToken validatedToken);
                    context.User = principal; // Attach validated principal to HttpContext
                    
                    // (Claims extraction code follows...)

                    
                    // Extract user ID from the token claims
                    var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub)
                                       ?? principal.FindFirst(ClaimTypes.NameIdentifier) // Fallback to NameIdentifier
                                       ?? principal.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
                    var roleIdClaim = principal.FindFirst("RoleId")?.Value; // Retrieve RoleId claim
                    var companyIdClaim = principal.FindFirst("DefaultCompanyId")?.Value;
                    var locationIdClaim = principal.FindFirst("LocationId")?.Value;



                    var jwtToken = (JwtSecurityToken)validatedToken;
                    var expClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value;
                    var expTime = DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim ?? "0")).UtcDateTime;
                    //Console.WriteLine($"Token expiration time (UTC): {expTime}, Current server time (UTC): {DateTime.UtcNow}");


             

                    if (userIdClaim != null)
                    {
                        string encryptedUserId = userIdClaim.Value; // Retrieve the user ID from token

                        // Decrypt the User ID
                        var (isValid, decryptedUserId, message) = IdHelper.ValidateAndDecryptId(encryptedUserId, "UserId");
                        if (!isValid || decryptedUserId == null)
                        {
                            await WriteResponse(context, StatusCodes.Status401Unauthorized, "Invalid user. Please login and provide correct credentials.", false);
                            return;
                        }

                        // Add the decrypted user ID to HttpContext for later use
                        context.Items["DecryptedUserId"] = decryptedUserId.Value;
                        context.Items["EncryptedUserId"] = userIdClaim.Value;
                    }
                    else
                    {
                        // If userId is null, respond with error
                        await WriteResponse(context, StatusCodes.Status401Unauthorized, "Invalid user. Please login and provide correct credentials.", false);
                        return;
                    }

                    if (roleIdClaim != null)
                    {
                        string encryptedRoleId = roleIdClaim; // Retrieve the roleId


                        // Decrypt the RoleId
                        var (isValid, decryptedRoleId, message) = IdHelper.ValidateAndDecryptId(encryptedRoleId, "RoleId");
                        if (!isValid || decryptedRoleId == null)
                        {
                            await WriteResponse(context, StatusCodes.Status401Unauthorized, "Invalid userTypedId. Please login and provide correct credentials.", false);
                            return;
                        }

                        // Add the decrypted user ID to HttpContext for later use
                        context.Items["DecryptedRoleId"] = decryptedRoleId.Value;
                        context.Items["EncryptedRoleId"] = roleIdClaim;               
                        
                    }
                    else
                    {
                        // If userTypeId is null, respond with error
                        await WriteResponse(context, StatusCodes.Status401Unauthorized, "Invalid userTypeId. Please login and provide correct credentials.", false);
                        return;
                    }

                    if (companyIdClaim != null)
                    {
                        string encryptedCompanyId = companyIdClaim;
                        var (isValid, decryptedCompanyId, message) = IdHelper.ValidateAndDecryptId(encryptedCompanyId, "DefaultCompanyId");
                        if (!isValid || decryptedCompanyId == null)
                        {
                            await WriteResponse(context, StatusCodes.Status401Unauthorized, "Invalid company. Please login again.", false);
                            return;
                        }

                        context.Items["DecryptedCompanyId"] = decryptedCompanyId.Value;
                        context.Items["EncryptedCompanyId"] = encryptedCompanyId;
                    }
                    else
                    {
                        await WriteResponse(context, StatusCodes.Status401Unauthorized, "Company info missing in token.", false);
                        return;
                    }

                    if (locationIdClaim != null)
                    {
                        string encryptedLocationId = locationIdClaim;
                        var (isValid, decryptedLocationId, message) = IdHelper.ValidateAndDecryptId(encryptedLocationId, "LocationId");
                        if (!isValid || decryptedLocationId == null)
                        {
                            await WriteResponse(context, StatusCodes.Status401Unauthorized, "Invalid location. Please login again.", false);
                            return;
                        }

                        context.Items["DecryptedLocationId"] = decryptedLocationId.Value;
                        context.Items["EncryptedLocationId"] = encryptedLocationId;
                    }
                    else
                    {
                        await WriteResponse(context, StatusCodes.Status401Unauthorized, "Location info missing in token.", false);
                        return;
                    }



                    await _next(context); // Call the next middleware
                    return;
                }
                catch (SecurityTokenExpiredException)
                {
                    if (shouldEnforceValidation) { await WriteResponse(context, StatusCodes.Status401Unauthorized, "Token has expired.", false); return; }
                }
                catch (SecurityTokenException)
                {
                    if (shouldEnforceValidation) { await WriteResponse(context, StatusCodes.Status401Unauthorized, "Invalid token.", false); return; }
                }
            }
            else
            {
                if (shouldEnforceValidation) { await WriteResponse(context, StatusCodes.Status401Unauthorized, "Authorization header must be Bearer.", false); return; }
            }
        }
        else
        {
            if (shouldEnforceValidation) { await WriteResponse(context, StatusCodes.Status401Unauthorized, "Authorization header missing.", false); return; }
        }

        await _next(context);
    }

    private Task WriteResponse(HttpContext context, int statusCode, string message, bool isSuccess)
    {
        Console.WriteLine($"[Middleware] Unauthorized: {message} (Path: {context.Request.Path})");
        var modelResponse = new ModelResponse
        {
            IsSuccess = isSuccess,
            Message = message,
            StatusCode = statusCode
        };

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(modelResponse);
    }
}








