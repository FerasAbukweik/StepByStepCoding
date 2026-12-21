using Microsoft.Extensions.Options;
using StepByStepCoding.Options;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Tokens;

namespace StepByStepCoding.Services;

public sealed class CookieService : ICookieService
{
    private readonly IHttpContextAccessor accessor;
    private readonly CookieKeys keys;

    public CookieService(IHttpContextAccessor accessor, IOptions<CookieKeys> options)
    {
        this.accessor = accessor;
        keys = options.Value;
    }

    public void RegisterTokens(TokensDTO tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        Context.Response.Cookies.Append(keys.AccessToken, tokens.AccessToken.Value,
            TokenOptions(tokens.AccessToken.ExpiresAt, "/"));

        Context.Response.Cookies.Append(keys.RefreshToken, tokens.RefreshToken.Value,
            TokenOptions(tokens.RefreshToken.ExpiresAt, RefreshTokenPath()));
    }

    public string? GetAccessToken() => Context.Request.Cookies[keys.AccessToken];

    public string? GetRefreshToken() => Context.Request.Cookies[keys.RefreshToken];

    public void RemoveTokens()
    {
        Context.Response.Cookies.Delete(keys.AccessToken, TokenOptions(null, "/"));
        Context.Response.Cookies.Delete(keys.RefreshToken, TokenOptions(null, RefreshTokenPath()));
    }

    private string RefreshTokenPath() => Context.Request.PathBase.Add(keys.RefreshTokenPath).Value ?? keys.RefreshTokenPath;

    private HttpContext Context => accessor.HttpContext
        ?? throw new InvalidOperationException("Cookie operations require an active HTTP request.");

    private static CookieOptions TokenOptions(DateTimeOffset? expiresAt, string path)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            IsEssential = true,
            Expires = expiresAt,
            Path = path
        };
    }
}
