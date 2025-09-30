using Microsoft.IdentityModel.Tokens;
using Million.Api.Application.Model;
using Million.Api.Domain.Entities;
using System.Security.Claims;

namespace Million.Api.Application.Interfaces;

public interface ITokenService
{
    Task<string> GenerateAccessTokenAsync(User user, CancellationToken cancellationToken = default);
    Task<string> GenerateRefreshTokenAsync(User user, CancellationToken cancellationToken = default);
    Task<ClaimsPrincipal?> ValidateTokenAsync(string token, bool validateLifetime = true);
    Task<TokenValidationModelResult> ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
    string? GetUserIdFromToken(string token);
    Task<bool> RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);
}