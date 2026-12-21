using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StepByStepCoding.Application.Constants;
using StepByStepCoding.Application.Exceptions;
using StepByStepCoding.Application.Features.Files.Commands.EnsureWorkspaceFile;
using StepByStepCoding.Application.Utilities;
using StepByStepCoding.Security.Contracts.Repositories;
using StepByStepCoding.Security.Contracts.Services;
using StepByStepCoding.Security.DTOs.Tokens;
using StepByStepCoding.Security.Entities;
using StepByStepCoding.Security.Options;

namespace StepByStepCoding.Security.Services;

public sealed class TokensService(
    UserManager<ApplicationUser> users,
    IRefreshTokenRepository refreshTokens,
    IOptions<JwtOptions> options,
    IMediator mediator) : ITokensService
{
    public async Task<TokensDTO> GenerateAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await users.FindByIdAsync(userId.ToString())
            ?? throw new InvalidOperationException("User does not exist.");

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<TokensDTO> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        const string error = "Invalid or expired refresh token.";

        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new UnauthenticatedException(error);

        var now = DateTimeOffset.UtcNow;
        var storedToken = await refreshTokens.GetSingleAsync(
            token => token.Token == refreshToken && token.ExpiresAt > now, cancellationToken)
            ?? throw new UnauthenticatedException(error);

        var user = await users.FindByIdAsync(storedToken.UserId.ToString());

        if (user is null || await users.IsLockedOutAsync(user))
            throw new UnauthenticatedException(error);

        refreshTokens.Remove(storedToken);

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task RevokeAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return;

        var storedToken = await refreshTokens.GetSingleAsync(
            token => token.Token == refreshToken, cancellationToken);

        if (storedToken is not null)
            refreshTokens.Remove(storedToken);
    }

    private async Task<TokensDTO> IssueTokensAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var roles = await users.GetRolesAsync(user);
        if (roles.Count != 1)
            throw new UnauthenticatedException("A single account role is required.");

        var role = roles[0];
        var fileId = await mediator.Send(new EnsureWorkspaceFileCommand { UserId = user.Id }, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var now = DateTimeOffset.UtcNow;

        return new TokensDTO
        {
            AccessToken = CreateAccessToken(user, role, fileId, now),
            RefreshToken = CreateRefreshToken(user.Id, now)
        };
    }

    private TokenDTO CreateAccessToken(ApplicationUser user, string role, Guid fileId, DateTimeOffset now)
    {
        var jwtOptions = options.Value;
        var expiresAt = now.AddMinutes(jwtOptions.AccessTokenLifeTime);
        var userId = user.Id.ToString();

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, user.UserName ?? userId),
            new(ClaimTypes.Email, user.Email ?? ""),
            new(AccountClaimTypes.FullName, user.FullName),
            new(AccountClaimTypes.WorkspaceFileId, fileId.ToString()),
            new(ClaimTypes.Role, role)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            jwtOptions.Issuer,
            jwtOptions.Audience,
            claims,
            now.UtcDateTime,
            expiresAt.UtcDateTime,
            credentials);

        return new TokenDTO
        {
            Value = new JwtSecurityTokenHandler().WriteToken(jwt),
            ExpiresAt = expiresAt
        };
    }

    private TokenDTO CreateRefreshToken(Guid userId, DateTimeOffset now)
    {
        var token = new TokenDTO
        {
            Value = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            ExpiresAt = now.AddMinutes(options.Value.RefreshTokenLifeTime)
        };

        refreshTokens.Add(new RefreshToken(userId, token.Value, now, token.ExpiresAt));

        return token;
    }
}
