using Million.Api.Infrastructure.Data.Contexts;
using Million.Api.Domain.Entities;
using Million.Api.Domain.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ILogger<RefreshTokenRepository> _logger;
    private readonly IMongoCollection<RefreshToken> _refreshTokens;
    private readonly IMongoCollection<User> _users;

    public RefreshTokenRepository(MongoDbContext context, ILogger<RefreshTokenRepository> logger)
    {
        _refreshTokens = context.RefreshTokens;
        _users = context.Users;
        _logger = logger;
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RefreshToken>.Filter.Eq(rt => rt.Token, token);
        return await _refreshTokens.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<RefreshToken> CreateAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        await _refreshTokens.InsertOneAsync(refreshToken, cancellationToken: cancellationToken);
        return refreshToken;
    }

    public async Task<bool> RevokeTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RefreshToken>.Filter.Eq(rt => rt.Token, token);
        var update = Builders<RefreshToken>.Update
            .Set(rt => rt.IsRevoked, true)
            .Set(rt => rt.RevokedAt, DateTime.UtcNow);
        
        var result = await _refreshTokens.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        
        if (result.ModifiedCount > 0)
        {
            _logger.LogInformation("Refresh token revoked: {Token}", token);
            return true;
        }
        
        return false;
    }

    public async Task<bool> RevokeAllUserTokensAsync(string userId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RefreshToken>.Filter.And(
            Builders<RefreshToken>.Filter.Eq(rt => rt.UserId, userId),
            Builders<RefreshToken>.Filter.Eq(rt => rt.IsRevoked, false)
        );
        
        var update = Builders<RefreshToken>.Update
            .Set(rt => rt.IsRevoked, true)
            .Set(rt => rt.RevokedAt, DateTime.UtcNow);
        
        var result = await _refreshTokens.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);
        
        if (result.ModifiedCount > 0)
        {
            _logger.LogWarning("All refresh tokens revoked for user {UserId}. Count: {Count}", 
                userId, result.ModifiedCount);
            return true;
        }
        
        return false;
    }

    public async Task<bool> RevokeOldTokensAsync(string userId, CancellationToken cancellationToken = default)
    {
        const int maxActiveTokens = 5;
        
        // Obtener los tokens activos del usuario ordenados por fecha de creación
        var filter = Builders<RefreshToken>.Filter.And(
            Builders<RefreshToken>.Filter.Eq(rt => rt.UserId, userId),
            Builders<RefreshToken>.Filter.Eq(rt => rt.IsRevoked, false),
            Builders<RefreshToken>.Filter.Eq(rt => rt.IsUsed, false)
        );
        
        var activeTokens = await _refreshTokens
            .Find(filter)
            .SortByDescending(rt => rt.CreatedAt)
            .ToListAsync(cancellationToken);
        
        if (activeTokens.Count <= maxActiveTokens)
            return false;
        
        // Obtener los IDs de los tokens a revocar (todos excepto los últimos 5)
        var tokensToRevoke = activeTokens
            .Skip(maxActiveTokens)
            .Select(t => ObjectId.Parse(t.Id))
            .ToList();
        
        var revokeFilter = Builders<RefreshToken>.Filter.In("_id", tokensToRevoke);
        var update = Builders<RefreshToken>.Update
            .Set(rt => rt.IsRevoked, true)
            .Set(rt => rt.RevokedAt, DateTime.UtcNow);
        
        var result = await _refreshTokens.UpdateManyAsync(revokeFilter, update, cancellationToken: cancellationToken);
        
        _logger.LogDebug("Old refresh tokens revoked for user {UserId}. Count: {Count}", 
            userId, result.ModifiedCount);
        
        return result.ModifiedCount > 0;
    }

    public async Task<bool> MarkAsUsedAsync(string token, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RefreshToken>.Filter.Eq(rt => rt.Token, token);
        var update = Builders<RefreshToken>.Update.Set(rt => rt.IsUsed, true);
        
        var result = await _refreshTokens.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        
        return result.ModifiedCount > 0;
    }

    public async Task<int> RemoveExpiredTokensAsync(CancellationToken cancellationToken = default)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-30);
        
        var filter = Builders<RefreshToken>.Filter.Lt(rt => rt.ExpiresAt, cutoffDate);
        
        var result = await _refreshTokens.DeleteManyAsync(filter, cancellationToken);
        
        _logger.LogInformation("Removed {Count} expired refresh tokens", result.DeletedCount);
        
        return (int)result.DeletedCount;
    }
    
    // Crear índices para mejorar performance
    public async Task CreateIndexesAsync()
    {
        var indexKeys = Builders<RefreshToken>.IndexKeys;
        var indexes = new List<CreateIndexModel<RefreshToken>>
        {
            // Índice único para el token
            new(indexKeys.Ascending(rt => rt.Token), 
                new CreateIndexOptions { Unique = true }),
            
            // Índice para búsquedas por usuario
            new(indexKeys.Ascending(rt => rt.UserId)),
            
            // Índice para limpieza de tokens expirados
            new(indexKeys.Ascending(rt => rt.ExpiresAt)),
            
            // Índice compuesto para queries frecuentes
            new(indexKeys.Combine(
                indexKeys.Ascending(rt => rt.UserId),
                indexKeys.Ascending(rt => rt.IsRevoked),
                indexKeys.Ascending(rt => rt.IsUsed)
            ))
        };
        
        await _refreshTokens.Indexes.CreateManyAsync(indexes);
        _logger.LogInformation("RefreshToken indexes created successfully");
    }
}