using Million.Api.Application.DTOs;
using Million.Api.Domain.Abstractions;

namespace Million.Api.Application.Interfaces;

public interface IAuthService
{
    Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken cancellationToken = default);
    Task<Result<LogoutResponseDto>> LogoutAsync(CancellationToken cancellationToken = default);
    Task<Result<RefreshResponseDto>> RefreshTokenAsync(CancellationToken cancellationToken = default);
}