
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
        "/pod-images",             // Whitelist POD directory
        "/signatures",
        "/cbu-photos",
        "/uploads"
    };

    public TokenValidationMiddleware(RequestDelegate next, IOptions<JwtSettings> jwtSettings)
    {
        _next = next;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip token validation for any request under the whitelisted paths
        if (context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/docket-pdfs", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/pod-images", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/signatures", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/cbu-photos", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.StartsWithSegments("/uploads", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        Console.WriteLine($"[Middleware] Request: {context.Request.Method} {context.Request.Path}");

        // ✅ Check for [AllowAnonymous] attribute on the controller/action
        var endpoint = context.GetEndpoint();
        bool isAnonymousAttribute = endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null;

        string requestPath = context.Request.Path.ToString().ToLowerInvariant().TrimEnd('/');
        var normalizedPathsToSkip = _pathsToSkip.Select(p => p.ToLowerInvariant().TrimEnd('/')).ToArray();
        bool isSkipPath = normalizedPathsToSkip.Any(p => requestPath.StartsWith(p));

        bool shouldEnforceValidation = !(isAnonymousAttribute || isSkipPath);
        
        Console.WriteLine($"[Middleware] isAnonymousAttribute: {isAnonymousAttribute}, isSkipPath: {isSkipPath}, shouldEnforceValidation: {shouldEnforceValidation}");

        // Check for Authorization header
        if (context.Request.Headers.TryGetValue("Authorization", out var token))
        {
            Console.WriteLine($"[Middleware] Token Found. StartsWith Bearer: {token.ToString().StartsWith("Bearer ")}");
            if (token.ToString().StartsWith("Bearer "))
            {
                var tokenValue = token.ToString().Substring("Bearer ".Length).Trim();
                var tokenHandler = new JwtSecurityTokenHandler();
                
                try
                {
                    var tokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key)),
                        ValidIssuer = _jwtSettings.Issuer,
                        ValidAudience = _jwtSettings.Audience,
                        ClockSkew = TimeSpan.Zero
                    };

                    var principal = tokenHandler.ValidateToken(tokenValue, tokenValidationParameters, out SecurityToken validatedToken);
                    context.User = principal;
                    Console.WriteLine("[Middleware] Token Validated Successfully.");

                    // Extract essential claims
                    var userIdClaim = principal.FindFirst(JwtRegisteredClaimNames.Sub) ?? principal.FindFirst(ClaimTypes.NameIdentifier);
                    var companyIdClaim = principal.FindFirst("DefaultCompanyId")?.Value;
                    var locationIdClaim = principal.FindFirst("LocationId")?.Value;
                    var companyCodeClaim = principal.FindFirst("CompanyCode")?.Value;
                    Console.WriteLine($"[Middleware] Claims: CompanyCode={companyCodeClaim}, UserIdExists={userIdClaim!=null}");

                    if (userIdClaim != null)
                    {
                        var (isValid, decryptedUserId, _) = IdHelper.ValidateAndDecryptId(userIdClaim.Value, "UserId");
                        if (isValid && decryptedUserId.HasValue) context.Items["DecryptedUserId"] = decryptedUserId.Value;
                    }

                    if (companyIdClaim != null)
                    {
                        var (isValid, decryptedCompId, _) = IdHelper.ValidateAndDecryptId(companyIdClaim, "DefaultCompanyId");
                        if (isValid && decryptedCompId.HasValue) context.Items["DecryptedCompanyId"] = decryptedCompId.Value;
                    }

                    if (locationIdClaim != null)
                    {
                        var (isValid, decryptedLocId, _) = IdHelper.ValidateAndDecryptId(locationIdClaim, "LocationId");
                        if (isValid && decryptedLocId.HasValue) context.Items["DecryptedLocationId"] = decryptedLocId.Value;
                    }

                    // Resolve dynamic tenant connection string
                    if (!string.IsNullOrEmpty(companyCodeClaim))
                    {
                        var tenantService = context.RequestServices.GetRequiredService<TenantResolutionService>();
                        var tenantInfo = await tenantService.GetTenantInfoAsync(companyCodeClaim);
                        if (tenantInfo != null)
                        {
                            context.Items["Request_TenantConnStr"] = tenantInfo.ConnectionString;
                            context.Items["Request_CompanyCode"] = companyCodeClaim;
                            Console.WriteLine($"[Middleware] Resolved Tenant: {companyCodeClaim}");
                        }
                    }

                    await _next(context);
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Middleware] Token Validation FAILED: {ex.Message}");
                    // If validation failed but it's an AllowAnonymous path, try to resolve the tenant anyway (best-effort)
                    if (!shouldEnforceValidation)
                    {
                        if (tokenHandler.CanReadToken(tokenValue))
                        {
                            var jwtToken = tokenHandler.ReadJwtToken(tokenValue);
                            var companyCode = jwtToken.Claims.FirstOrDefault(c => c.Type == "CompanyCode")?.Value;
                            if (!string.IsNullOrEmpty(companyCode))
                            {
                                var tenantService = context.RequestServices.GetRequiredService<TenantResolutionService>();
                                var tenantInfo = await tenantService.GetTenantInfoAsync(companyCode);
                                if (tenantInfo != null)
                                {
                                    context.Items["Request_TenantConnStr"] = tenantInfo.ConnectionString;
                                    context.Items["Request_CompanyCode"] = companyCode;
                                    Console.WriteLine($"[Middleware] Best-effort resolution for {companyCode} (Anonymous Path)");
                                }
                            }
                        }
                        await _next(context);
                        return;
                    }

                    await WriteResponse(context, StatusCodes.Status401Unauthorized, $"Authentication failed: {ex.Message}", false);
                    return;
                }
            }
        }
        else
        {
            Console.WriteLine("[Middleware] NO Authorization Header found.");
        }

        // Final check: If validation was required and we have no valid context, reject
        if (shouldEnforceValidation)
        {
            Console.WriteLine("[Middleware] Validation required but failed (No Token). Blocking.");
            await WriteResponse(context, StatusCodes.Status401Unauthorized, "Authorization token is missing or invalid.", false);
            return;
        }

        Console.WriteLine("[Middleware] Anonymous Path, No Token. Proceeding (Warning: Tenant context might be missing).");
        await _next(context);
    }

    private Task WriteResponse(HttpContext context, int statusCode, string message, bool isSuccess)
    {
        Console.WriteLine($"[Middleware] Unauthorized: {message} (Path: {context.Request.Path})");
        return context.Response.WriteAsJsonAsync(new ModelResponse
        {
            IsSuccess = isSuccess,
            Message = message,
            StatusCode = statusCode
        });
    }
}
