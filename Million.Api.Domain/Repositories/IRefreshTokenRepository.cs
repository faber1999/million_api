using Million.Api.Domain.Entities;

namespace Million.Api.Domain.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<RefreshToken> CreateAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task<bool> RevokeTokenAsync(string token, CancellationToken cancellationToken = default);
    Task<bool> RevokeAllUserTokensAsync(string userId, CancellationToken cancellationToken = default);  // string en lugar de Guid
    Task<bool> RevokeOldTokensAsync(string userId, CancellationToken cancellationToken = default);      // string en lugar de Guid
    Task<bool> MarkAsUsedAsync(string token, CancellationToken cancellationToken = default);
    Task<int> RemoveExpiredTokensAsync(CancellationToken cancellationToken = default);
    Task CreateIndexesAsync();  // Método adicional para MongoDB
}