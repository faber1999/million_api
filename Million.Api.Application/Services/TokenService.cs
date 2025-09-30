

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Million.Api.Application.Interfaces;
using Million.Api.Application.Model;
using Million.Api.Domain.Entities;
using Million.Api.Domain.Repositories;
using Million.Api.Infrastructure.Configuration;
using MongoDB.Bson;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Million.Api.Application.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<TokenService> _logger;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    public TokenService(
        IOptions<JwtSettings> jwtSettings,
        ILogger<TokenService> logger,
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository
        )
    {
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _tokenHandler = new JwtSecurityTokenHandler();
    }

    public Task<string> GenerateAccessTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        try
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name ?? user.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),
            new Claim("email_verified", user.Email.ToString().ToLower()),
            new Claim("object_id", user.Id)
        };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = _tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = _tokenHandler.WriteToken(token);

            return Task.FromResult(tokenString);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Message} {Details}", ex.Message, ex.InnerException?.Message);
            throw;
        }
    }


    public async Task<string> GenerateRefreshTokenAsync(User user, CancellationToken cancellationToken = default)
    {
        try
        {
            // Generar token criptográficamente seguro
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            var refreshTokenString = Convert.ToBase64String(randomBytes);


            var refreshToken = new RefreshToken
            {
                Id = ObjectId.GenerateNewId().ToString(),
                Token = refreshTokenString,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                IsRevoked = false,
                IsUsed = false
            };

            await _refreshTokenRepository.CreateAsync(refreshToken, cancellationToken);

            await _refreshTokenRepository.RevokeOldTokensAsync(user.Id, cancellationToken);

            return refreshTokenString;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Message} {Details}", ex.Message, ex.InnerException?.Message);
            throw;
        }
    }

    public Task<ClaimsPrincipal?> ValidateTokenAsync(string token, bool validateLifetime = true)
    {
        try
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = validateLifetime,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
                ClockSkew = TimeSpan.Zero
            };

            var principal = _tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

            if (validatedToken is not JwtSecurityToken jwtToken)
            {
                return Task.FromResult<ClaimsPrincipal?>(null);
            }

            if (!jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return Task.FromResult<ClaimsPrincipal?>(null);
            }

            return Task.FromResult<ClaimsPrincipal?>(principal);
        }
        catch (SecurityTokenExpiredException ex)
        {
            return Task.FromResult<ClaimsPrincipal?>(null);
        }
        catch (SecurityTokenException ex)
        {
            return Task.FromResult<ClaimsPrincipal?>(null);
        }
        catch (Exception ex)
        {
            return Task.FromResult<ClaimsPrincipal?>(null);
        }
    }

    public async Task<TokenValidationModelResult> ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        try
        {
            var storedToken = await _refreshTokenRepository.GetByTokenAsync(refreshToken, cancellationToken);

            if (storedToken == null)
            {
                return TokenValidationModelResult.Failure("Refresh token not found");
            }

            if (storedToken.IsRevoked)
            {
                return TokenValidationModelResult.Failure("Refresh token has been revoked");
            }

            if (storedToken.ExpiresAt < DateTime.UtcNow)
            {
                return TokenValidationModelResult.Failure("Refresh token has expired");
            }

            if (storedToken.IsUsed)
            {
                await _refreshTokenRepository.RevokeAllUserTokensAsync(storedToken.UserId, cancellationToken);

                return TokenValidationModelResult.Failure("Refresh token has already been used");
            }

            await _refreshTokenRepository.MarkAsUsedAsync(refreshToken, cancellationToken);

            var user = await _userRepository.GetByIdAsync(storedToken.UserId, cancellationToken);
            if (user == null)
            {
                return TokenValidationModelResult.Failure("User not found");
            }

            return TokenValidationModelResult.Success(user.Id, user.Email);
        }
        catch (Exception ex)
        {
            return TokenValidationModelResult.Failure("An error occurred during validation");
        }
    }

    public string? GetUserIdFromToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var jwt = tokenHandler.ReadJwtToken(token);

            // El UserId ahora es string (ObjectId)
            var userIdClaim = jwt.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            return userIdClaim?.Value;  // Ya es string, no necesita conversión
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting user ID from token");
            return null;
        }
    }

    public async Task<bool> RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _refreshTokenRepository.RevokeTokenAsync(refreshToken, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking refresh token");
            return false;
        }
    }
}